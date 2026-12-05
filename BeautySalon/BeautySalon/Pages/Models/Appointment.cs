namespace BeautySalon.Models;

public class Appointment
{
    public int Id { get; set; }
    public string? ClientName { get; set; } = "";
    public string? MasterName { get; set; } = "";
    public string? ServiceName { get; set; } = "";
    public string? Phone { get; set; } = "";
    public DateTime VisitTime { get; set; }
    public decimal Price { get; set; }
    public bool IsConfirmed { get; set; }
}