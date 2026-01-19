namespace DTO.models;

public class Receipt
{
    public int ReceiptId { get; set; }
    public int OrderId { get; set; }
    public DateTime IssuedDate { get; set; }
    public decimal Total { get; set; }
    public OrderHeader? OrderHeader { get; set; }
}