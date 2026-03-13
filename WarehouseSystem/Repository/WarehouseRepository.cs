public class WarehouseRepository
{
    private readonly Dictionary<int, Product> _products = new();
    private readonly Dictionary<int, Order> _orders = new();

    private int _nextProductId = 1;
    private int _nextOrderId = 1;

    public IReadOnlyCollection<Product> Products => _products.Values;
    public IReadOnlyCollection<Order> Orders => _orders.Values;

    public int NextProductId()
    {
        return _nextProductId++;
    }

    public int NextOrderId()
    {
        return _nextOrderId++;
    }

    public void AddProduct(Product product)
    {
        _products[product.Id] = product;
    }

    public void AddOrder(Order order)
    {
        _orders[order.Id] = order;
    }

    public Product? GetProductById(int id)
    {
        _products.TryGetValue(id, out var product);
        return product;
    }

    public Order? GetOrderById(int id)
    {
        _orders.TryGetValue(id, out var order);
        return order;
    }

    public void UpdateProduct(Product product)
    {
        _products[product.Id] = product;
    }

    public IEnumerable<Product> GetAllProducts()
    {
        return _products.Values;
    }

    public int GetOrderCountForProduct(int id)
    {
        int count = 0;
        foreach (var order in _orders.Values)
        {
            foreach (var item in order.Items)
            {
                if (item.ProductId == id)
                {
                    count += item.Quantity;
                }
            }
        }
        return count;
    }
}