using System.Globalization;
using Microsoft.EntityFrameworkCore;
using TecnoFixBack.Data;
using TecnoFixBack.DTOs;
using TecnoFixBack.Exceptions;
using TecnoFixBack.Interfaces;
using TecnoFixBack.Models;

namespace TecnoFixBack.Services;

public class OrderService : IOrderService
{
    private const string OrderNotFoundMessage = "No se encontró la orden solicitada";
    private const string CommentRequiredMessage = "Debe ingresar un comentario del avance";
    private const string DeliveredOrderMessage = "Una orden en estado «Entregada» no puede modificarse";
    private const string InvalidTransitionMessage = "Solo se permiten transiciones válidas: no se puede retroceder ni saltarse estados";
    private const string NotReadyForPickupMessage = "El equipo aún no está listo para retiro";
    private const string PickedUpByRequiredMessage = "Debe completar el campo Nombre de quien retira";

    // ORD-006: estados desde los que se puede entregar un equipo
    private static readonly HashSet<string> DeliverableStatuses = new()
    {
        OrderStatus.ReadyForPickup,
        OrderStatus.Rejected
    };

    private static readonly HashSet<string> ReservedCatalogValues = new(StringComparer.OrdinalIgnoreCase)
    {
        "otra",
        "otro",
        "otra marca",
        "otro modelo"
    };

    private readonly IOrderRepository _orderRepository;
    private readonly IUserRepository _userRepository;
    private readonly TecnoFixContext _context;
    private readonly IOrderNotificationService _orderNotificationService;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepository, 
        IUserRepository userRepository, 
        TecnoFixContext context,
        IOrderNotificationService orderNotificationService,
        ILogger<OrderService> logger)
    {
        _orderRepository = orderRepository;
        _userRepository = userRepository;
        _context = context;
        _orderNotificationService = orderNotificationService;
        _logger = logger;
    }

    public async Task<OrderResponseDto> CreateOrderAsync(CreateOrderDto dto, int createdByUserId)
    {
        if (IsReservedCatalogValue(dto.Brand))
        {
            throw new ArgumentException("La marca ingresada no es válida. Seleccione una marca del listado o ingrese un nombre de marca real.");
        }

        if (IsReservedCatalogValue(dto.Model))
        {
            throw new ArgumentException("El modelo ingresado no es válido. Seleccione un modelo del listado o ingrese un nombre de modelo real.");
        }

        var client = await _context.Users.FindAsync(dto.ClientId);
        
        // idRole 2 corresponds to Client
        if (client == null || client.idRole != 2)
        {
            throw new ArgumentException("El cliente especificado no existe o no tiene rol de cliente.");
        }

        string brandAndModelFormatted = await ProcessAndNormalizeBrandAndModelAsync(dto.Brand, dto.Model);

        // ORD-001 requirement: Assign status «Recibida» and record receipt timestamp
        var order = new Order
        {
            clientId = dto.ClientId,
            deviceType = dto.DeviceType,
            brandAndModel = brandAndModelFormatted,
            serialNumber = dto.SerialNumber,
            issueDescription = dto.IssueDescription,
            accessories = dto.Accessories,
            status = "Recibida",
            createdAt = DateTime.UtcNow
        };

        // ORD-001 requirement: Record first event in the audit log (bitácora)
        var initialLog = new OrderLog
        {
            action = "Recepción de equipo - Estado: Recibida",
            newStatus = "Recibida",
            userId = createdByUserId,
            date = DateTime.UtcNow
        };

        var createdOrder = await _orderRepository.CreateOrderAsync(order, initialLog);

        // Re-read so the response includes the initial log with its responsible user.
        var createdWithHistory = await _orderRepository.GetByIdAsync(createdOrder.id) ?? createdOrder;
        return MapToDto(createdWithHistory, createdWithHistory.client ?? client);
    }

    public async Task<IEnumerable<OrderResponseDto>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        return orders.Select(o => MapToDto(o, o.client));
    }

    public async Task<OrderResponseDto?> GetOrderByIdAsync(int id)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        if (order == null) return null;
        return MapToDto(order, order.client);
    }

    public async Task<IEnumerable<OrderResponseDto>> GetOrdersByClientIdAsync(int clientId)
    {
        var orders = await _orderRepository.GetByClientIdAsync(clientId);
        return orders.Select(o => MapToDto(o, o.client));
    }

    private async Task<string> ProcessAndNormalizeBrandAndModelAsync(string rawBrand, string? rawModel)
    {
        if (string.IsNullOrWhiteSpace(rawBrand)) return string.Empty;

        string cleanBrandName = rawBrand.Trim();
        string cleanModelName = rawModel?.Trim() ?? string.Empty;

        // 1. Search or register Brand case-insensitively
        var brand = await _context.Brands
            .FirstOrDefaultAsync(b => b.Name.Trim().ToLower() == cleanBrandName.ToLower());

        if (brand == null)
        {
            string formattedBrand = System.Globalization.CultureInfo.CurrentCulture.TextInfo
                .ToTitleCase(cleanBrandName.ToLower());

            brand = new Brand { Name = formattedBrand };
            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();
        }

        // 2. If a model was specified, search or register it linked to that brand
        if (!string.IsNullOrWhiteSpace(cleanModelName))
        {
            var model = await _context.Models
                .FirstOrDefaultAsync(m => m.BrandId == brand.Id && m.Name.Trim().ToLower() == cleanModelName.ToLower());

            if (model == null)
            {
                _context.Models.Add(new DeviceModel
                {
                    Name = cleanModelName,
                    BrandId = brand.Id
                });
                await _context.SaveChangesAsync();
            }
        }

        return string.IsNullOrWhiteSpace(cleanModelName) 
            ? brand.Name 
            : $"{brand.Name} {cleanModelName}";
    }

    private static bool IsReservedCatalogValue(string? value)
    {
        return !string.IsNullOrWhiteSpace(value) && ReservedCatalogValues.Contains(value.Trim());
    }

    private static OrderResponseDto MapToDto(Order order, User? client)
    {
        return new OrderResponseDto
        {
            Id = order.id,
            ClientId = order.clientId,
            ClientName = client?.name ?? "Desconocido",
            ClientEmail = client?.email ?? string.Empty,
            DeviceType = order.deviceType,
            BrandAndModel = order.brandAndModel,
            SerialNumber = order.serialNumber,
            IssueDescription = order.issueDescription,
            Accessories = order.accessories,
            Status = order.status,
            CreatedAt = order.createdAt,
            Budget = MapBudget(order),
            NextStatuses = OrderStatusTransitions.GetTechnicianNextStatuses(order.status).ToList(),
            History = MapHistory(order)
        };
    }

    private static List<OrderLogDto> MapHistory(Order order)
    {
        return order.history
            .OrderByDescending(l => l.date)
            .ThenByDescending(l => l.id)
            .Select(l => new OrderLogDto
            {
                Id = l.id,
                Action = l.action,
                Date = l.date,
                NewStatus = l.newStatus,
                Comment = l.comment,
                UserId = l.userId,
                UserName = l.user?.name,
                UserRole = l.user?.role?.name
            })
            .ToList();
    }

    private static BudgetDto? MapBudget(Order order)
    {
        if (order.laborCost is null || order.partsCost is null)
            return null;

        return new BudgetDto
        {
            Diagnosis = order.diagnosis ?? string.Empty,
            LaborCost = order.laborCost.Value,
            PartsCost = order.partsCost.Value,
            TotalCost = order.laborCost.Value + order.partsCost.Value
        };
    }

    public async Task<bool> StartDiagnosisAsync(int orderId, int technicianId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        
        if (order == null || order.status != "Recibida")
        {
            return false; // Solo puede pasar a En diagnóstico si está Recibida
        }

        order.status = "En diagnóstico";

        var log = new OrderLog
        {
            orderId = order.id,
            action = "Inicio de diagnóstico técnico",
            newStatus = "En diagnóstico",
            userId = technicianId,
            date = DateTime.UtcNow
        };

        _context.Loggers.Add(log);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<OrderResponseDto?> SaveDiagnosisAndBudgetAsync(int orderId, UpdateDiagnosisDto dto, int technicianId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        
        if (order == null || (order.status != "Recibida" && order.status != "En diagnóstico"))
        {
            throw new ArgumentException("La orden debe estar 'Recibida' o 'En diagnóstico' para registrar presupuesto.");
        }

        // Registrar datos del diagnóstico
        order.diagnosis = dto.TechnicalDiagnosis;
        order.laborCost = dto.LaborCost;
        order.partsCost = dto.PartsCost;
        order.totalCost = dto.LaborCost!.Value + dto.PartsCost!.Value; // Costo total = mano de obra + repuestos (ERS ORD-002)
        order.status = "Presupuestada";

        // Registrar en bitácora
        var log = new OrderLog
        {
            orderId = order.id,
            action = $"Presupuesto generado. Total: {order.totalCost.Value.ToString("0.##", CultureInfo.InvariantCulture)}",
            newStatus = "Presupuestada",
            userId = technicianId,
            date = DateTime.UtcNow
        };

        _context.Loggers.Add(log);
        order.history.Add(log);
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();

        // Re-read so the response includes the new log with its responsible user.
        var updatedOrder = await _orderRepository.GetByIdAsync(order.id) ?? order;
        return MapToDto(updatedOrder, updatedOrder.client ?? order.client);
    }

    public async Task<OrderStatusUpdateResultDto> UpdateStatusAsync(int orderId, UpdateOrderStatusDto dto, int technicianId)
    {
        var comment = dto.Comment?.Trim();
        if (string.IsNullOrEmpty(comment))
            throw new BusinessRuleException(CommentRequiredMessage);

        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException(OrderNotFoundMessage);

        if (order.status == OrderStatus.Delivered)
            throw new BusinessRuleException(DeliveredOrderMessage);

        var newStatus = dto.NewStatus?.Trim() ?? string.Empty;
        if (!OrderStatusTransitions.GetTechnicianNextStatuses(order.status).Contains(newStatus))
            throw new BusinessRuleException(InvalidTransitionMessage);

        var statusLog = new OrderLog
        {
            action = $"Cambio de estado de «{order.status}» a «{newStatus}»",
            newStatus = newStatus,
            comment = comment,
            userId = technicianId,
            date = DateTime.UtcNow
        };

        var statusChanged = await _orderRepository.ChangeStatusAsync(order, newStatus, statusLog);
        if (!statusChanged)
            throw new BusinessRuleException(InvalidTransitionMessage);

        var updatedOrder = await _orderRepository.GetByIdAsync(order.id) ?? order;
        var emailSent = newStatus == OrderStatus.ReadyForPickup && await TrySendReadyForPickupEmailAsync(updatedOrder, comment);

        return new OrderStatusUpdateResultDto
        {
            Order = MapToDto(updatedOrder, updatedOrder.client),
            EmailSent = emailSent
        };
    }

    // ORD-006: registra la entrega del equipo al cliente.
    // Lo llama OrderController.RegisterDelivery (PUT api/Order/{id}/delivery).
    public async Task<OrderResponseDto> RegisterDeliveryAsync(int orderId, RegisterDeliveryDto dto, int userId)
    {
        // Se vuelve a validar en caso que el nombre llegue solo con espacios
        var pickedUpBy = dto.PickedUpBy?.Trim();
        if (string.IsNullOrEmpty(pickedUpBy))
            throw new BusinessRuleException(PickedUpByRequiredMessage);

        var order = await _orderRepository.GetByIdAsync(orderId)
            ?? throw new KeyNotFoundException(OrderNotFoundMessage);

        // Solo se entregan equipos "Lista para retiro" o "Rechazada"
        if (!DeliverableStatuses.Contains(order.status))
            throw new BusinessRuleException(NotReadyForPickupMessage);

        // Si vienen vacias se guardan como Null
        var observations = string.IsNullOrWhiteSpace(dto.Observations) ? null : dto.Observations.Trim();

        // La entrega queda en la bitácora como todo cambio de estado: fecha y hora, responsable, nombre de quien retira y observaciones
        var deliveryLog = new OrderLog
        {
            action = $"Entrega del equipo a «{pickedUpBy}»",
            newStatus = OrderStatus.Delivered,
            comment = observations,
            userId = userId,
            date = DateTime.UtcNow
        };

        // ChangeStatusAsync solo cambia el estado si nadie lo cambió antes, así dos usuarios no pueden registrar la misma entrega dos veces
        var statusChanged = await _orderRepository.ChangeStatusAsync(order, OrderStatus.Delivered, deliveryLog);
        if (!statusChanged)
            throw new BusinessRuleException(NotReadyForPickupMessage);

        // Se vuelve a leer la orden para que la respuesta traiga la nueva entrada de la bitácora con su responsable
        var updatedOrder = await _orderRepository.GetByIdAsync(order.id) ?? order;
        return MapToDto(updatedOrder, updatedOrder.client);
    }

    private async Task<bool> TrySendReadyForPickupEmailAsync(Order order, string comment)
    {
        try
        {
            await _orderNotificationService.SendReadyForPickupAsync(order, comment);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "No se pudo enviar el correo de la orden {OrderId} lista para retiro", order.id);
            return false;
        }
    }

    

    
}
