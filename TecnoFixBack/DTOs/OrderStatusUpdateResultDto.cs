namespace TecnoFixBack.DTOs;

public class OrderStatusUpdateResultDto
{
    public OrderResponseDto Order { get; set; } = new();
    public bool EmailSent { get; set; }
}
