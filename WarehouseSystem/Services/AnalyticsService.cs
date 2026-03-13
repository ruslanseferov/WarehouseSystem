public class AnalyticsService
{
    private readonly WarehouseRepository _repository;

    public AnalyticsService(WarehouseRepository repository)
    {
        _repository = repository;
    }

    public decimal GetTotalInventoryValue()
    {
        decimal totalValue = 0;
        // Fix: GetAllProducts now returns IEnumerable<Product> — no cast needed
        foreach (var product in _repository.GetAllProducts())
        {
            decimal productValue = product.Price * product.QuantityInStock;
            Console.WriteLine($"Product: {product.Name}, Price: {product.Price}, Quantity: {product.QuantityInStock}, Value: {productValue}");
            totalValue += productValue;
        }
        Console.WriteLine($"Total inventory value: {totalValue}");
        return totalValue;
    }

    public Product? GetMostOrderedProduct()
    {
        Product? mostOrdered = null;
        int maxOrders = 0;
        foreach (var product in _repository.GetAllProducts())
        {
            int orderCount = _repository.GetOrderCountForProduct(product.Id);
            Console.WriteLine($"Product: {product.Name}, Orders: {orderCount}");
            if (orderCount > maxOrders)
            {
                maxOrders = orderCount;
                mostOrdered = product;
            }
        }
        return mostOrdered;
    }

    public List<Product> GetLowStockProducts(int threshold)
    {
        var lowStockProducts = new List<Product>();
        foreach (var product in _repository.GetAllProducts())
        {
            Console.WriteLine($"Product: {product.Name}, Quantity in Stock: {product.QuantityInStock}");
            if (product.QuantityInStock < threshold)
            {
                lowStockProducts.Add(product);
            }
        }
        return lowStockProducts;
    }

    public int GetTotalShippedOrders()
    {
        int shippedCount = 0;
        foreach (var order in _repository.Orders)
        {
            if (order.Status == OrderStatus.Shipped)
            {
                shippedCount++;
            }
        }
        return shippedCount;
    }
}