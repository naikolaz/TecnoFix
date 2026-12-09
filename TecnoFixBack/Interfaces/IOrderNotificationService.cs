using TecnoFixBack.Models;

namespace TecnoFixBack.Interfaces;

public interface IOrderNotificationService
{
    Task SendReadyForPickupAsync(Order order, string comment);
}
