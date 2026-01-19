namespace DTO.models;

public class AWB
{
    public int AwbId { get; set; }
    public int OrderId { get; set; }
    public string? AwbValue { get; set; }
    public string? ShippingProvider { get; set; }
    public DateTime GeneratedDate { get; set; }
    public OrderHeader? OrderHeader { get; set; }
}