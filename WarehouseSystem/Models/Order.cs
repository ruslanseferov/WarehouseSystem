public class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; }

    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

    public OrderStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ShippedAt { get; set; }
}