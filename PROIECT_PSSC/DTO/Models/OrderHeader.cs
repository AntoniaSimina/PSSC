namespace DTO.models;

public class OrderHeader
{
    public int OrderId { get; set; }
    public string? Address { get; set; }
    public decimal Total { get; set; }
    public DateTime OrderingTime { get; set; }
    public List<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}