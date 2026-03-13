public static class DataSeeder
{
    public static void Seed(WarehouseRepository repository)
    {
        repository.AddProduct(new Product
        {
            Id = 1,
            Name = "Laptop",
            Price = 1200,
            QuantityInStock = 10
        });

        repository.AddProduct(new Product
        {
            Id = 2,
            Name = "Mouse",
            Price = 25,
            QuantityInStock = 100
        });
    }
}