public class InventoryService
{
    private readonly WarehouseRepository _repository;

    public InventoryService(WarehouseRepository repository)
    {
        _repository = repository;
    }

    // Fix: assign Id from repository counter
    public Product CreateProduct(string name, decimal price, int quantity)
    {
        Console.WriteLine($"Creating product: {name}, Price: {price}, Quantity: {quantity}");
        var product = new Product
        {
            Id = _repository.NextProductId(),
            Name = name,
            Price = price,
            QuantityInStock = quantity
        };
        _repository.AddProduct(product);
        return product;
    }

    public void AddStock(int productId, int quantity)
    {
        Console.WriteLine($"Adding stock: ProductId: {productId}, Quantity: {quantity}");
        var product = _repository.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {productId} not found.");
            return;
        }
        product.QuantityInStock += quantity;
        _repository.UpdateProduct(product);
    }

    public void ReduceStock(int productId, int quantity)
    {
        Console.WriteLine($"Reducing stock: ProductId: {productId}, Quantity: {quantity}");
        var product = _repository.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {productId} not found.");
            return;
        }
        if (product.QuantityInStock < quantity)
        {
            Console.WriteLine($"Not enough stock for product ID {productId}. Current stock: {product.QuantityInStock}");
            return;
        }
        product.QuantityInStock -= quantity;
        _repository.UpdateProduct(product);
    }

    public bool HasEnoughStock(int productId, int quantity)
    {
        var product = _repository.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {productId} not found.");
            return false;
        }
        return product.QuantityInStock >= quantity;
    }

    // Reserves stock by reducing available quantity
    public bool ReserveStock(int productId, int quantity)
    {
        Console.WriteLine($"Reserving stock: ProductId: {productId}, Quantity: {quantity}");
        var product = _repository.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {productId} not found.");
            return false;
        }
        if (product.QuantityInStock < quantity)
        {
            Console.WriteLine($"Not enough stock to reserve for product ID {productId}. Current stock: {product.QuantityInStock}");
            return false;
        }
        product.QuantityInStock -= quantity;
        _repository.UpdateProduct(product);
        return true;
    }

    // Releases previously reserved stock back to available
    public void ReleaseStock(int productId, int quantity)
    {
        Console.WriteLine($"Releasing stock: ProductId: {productId}, Quantity: {quantity}");
        var product = _repository.GetProductById(productId);
        if (product == null)
        {
            Console.WriteLine($"Product with ID {productId} not found.");
            return;
        }
        product.QuantityInStock += quantity;
        _repository.UpdateProduct(product);
    }

    // Fix: stock was already deducted at reservation — no further deduction needed at ship time
    public void ShipStock(int productId, int quantity)
    {
        Console.WriteLine($"Shipping stock: ProductId: {productId}, Quantity: {quantity}");
        // Stock was already deducted when the order was reserved.
        // Nothing more to do here — this is a no-op kept for logging and future extension.
    }
}