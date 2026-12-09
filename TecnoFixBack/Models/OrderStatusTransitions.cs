namespace TecnoFixBack.Models;

public static class OrderStatusTransitions
{
    private static readonly Dictionary<string, string[]> TechnicianTransitions = new()
    {
        [OrderStatus.InRepair] = [OrderStatus.ReadyForPickup]
    };

    public static IReadOnlyList<string> GetTechnicianNextStatuses(string currentStatus)
    {
        return TechnicianTransitions.TryGetValue(currentStatus, out var nextStatuses) ? nextStatuses : [];
    }
}
