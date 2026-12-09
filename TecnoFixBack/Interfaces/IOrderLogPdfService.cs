using TecnoFixBack.Models;

namespace TecnoFixBack.Interfaces;

public interface IOrderLogPdfService
{
    byte[] CreateOrderLogPdf(Order order);
}
