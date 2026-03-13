public class OrderService
{
    private readonly WarehouseRepository _repository;
    private readonly InventoryService _inventoryService;

    public OrderService(WarehouseRepository repository, InventoryService inventoryService)
    {
        _repository = repository;
        _inventoryService = inventoryService;
    }

    public Order CreateOrder(string customerName)
    {
        Console.WriteLine($"Creating order for customer: {customerName}");
        var order = new Order
        {
            Id = _repository.NextOrderId(),
            CustomerName = customerName,
            Items = new List<OrderItem>(),
            Status = OrderStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        _repository.AddOrder(order);
        Console.WriteLine($"Order created with ID: {order.Id}");
        return order;
    }

    public void AddItemToOrder(int orderId, int productId, int quantity)
    {
        Console.WriteLine($"Adding item to order: OrderId: {orderId}, ProductId: {productId}, Quantity: {quantity}");
        var order = _repository.GetOrderById(orderId);
        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} not found.");
            return;
        }
        if (order.Status != OrderStatus.Pending)
        {
            Console.WriteLine($"Cannot add items to order {orderId} — it is already {order.Status}.");
            return;
        }
        var product = _repository.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {productId} not found.");
            return;
        }
        if (quantity > product.QuantityInStock)
        {
            Console.WriteLine($"Not enough stock for product {product.Name}. Available: {product.QuantityInStock}, Requested: {quantity}");
            return;
        }
        var orderItem = new OrderItem
        {
            ProductId = productId,
            Quantity = quantity,
            UnitPrice = product.Price   // Fix: set UnitPrice, not the removed Price field
        };
        order.Items.Add(orderItem);
    }

    public bool ReserveOrder(int orderId)
    {
        Console.WriteLine($"Reserving order: OrderId: {orderId}");
        var order = _repository.GetOrderById(orderId);
        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} not found.");
            return false;
        }
        if (order.Status != OrderStatus.Pending)
        {
            Console.WriteLine($"Order {orderId} cannot be reserved — current status: {order.Status}");
            return false;
        }

        var reservedItems = new List<OrderItem>();
        foreach (var item in order.Items)
        {
            var success = _inventoryService.ReserveStock(item.ProductId, item.Quantity);
            if (!success)
            {
                Console.WriteLine($"Failed to reserve stock for product ID {item.ProductId}. Rolling back reservations.");
                // Fix: rollback all successfully reserved items, not just up-to the failing one
                foreach (var reserved in reservedItems)
                {
                    _inventoryService.ReleaseStock(reserved.ProductId, reserved.Quantity);
                }
                return false;
            }
            reservedItems.Add(item);
        }

        order.Status = OrderStatus.Reserved;
        return true;
    }

    public void ShipOrder(int orderId)
    {
        Console.WriteLine($"Shipping order: OrderId: {orderId}");
        var order = _repository.GetOrderById(orderId);
        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} not found.");
            return;
        }
        if (order.Status != OrderStatus.Reserved)
        {
            Console.WriteLine($"Order with ID {orderId} is not reserved. Current status: {order.Status}");
            return;
        }
        foreach (var item in order.Items)
        {
            _inventoryService.ShipStock(item.ProductId, item.Quantity);
        }
        order.Status = OrderStatus.Shipped;
        order.ShippedAt = DateTime.UtcNow;  // Fix: set ShippedAt timestamp
    }

    public void CancelOrder(int orderId)
    {
        Console.WriteLine($"Cancelling order: OrderId: {orderId}");
        var order = _repository.GetOrderById(orderId);
        if (order == null)
        {
            Console.WriteLine($"Order with ID {orderId} not found.");
            return;
        }
        if (order.Status == OrderStatus.Shipped)
        {
            Console.WriteLine($"Order {orderId} has already shipped and cannot be cancelled.");
            return;
        }
        if (order.Status == OrderStatus.Reserved)
        {
            foreach (var item in order.Items)
            {
                _inventoryService.ReleaseStock(item.ProductId, item.Quantity);
            }
        }
        order.Status = OrderStatus.Cancelled;
    }
}