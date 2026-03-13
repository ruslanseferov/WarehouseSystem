class Program
{
    static void Main()
    {
        var repository = new WarehouseRepository();

        DataSeeder.Seed(repository);

        var inventoryService = new InventoryService(repository);
        var orderService = new OrderService(repository, inventoryService);
        var analyticsService = new AnalyticsService(repository);

        Console.WriteLine("Warehouse System Started");
        Console.WriteLine("Creating orders...");
        var order1 = orderService.CreateOrder("Ruslan");
        var order2 = orderService.CreateOrder("Ramil");
        orderService.AddItemToOrder(order1.Id, 1, 10); // Product 1, quantity 10
        orderService.AddItemToOrder(order2.Id, 2, 5);  // Product 2, quantity 5
        Console.WriteLine("Reserving orders...");
        orderService.ReserveOrder(order1.Id);
        orderService.ReserveOrder(order2.Id);
        Console.WriteLine("Shipping orders...");
        orderService.ShipOrder(order1.Id);
        orderService.ShipOrder(order2.Id);

        Console.WriteLine($"Total inventory value: {analyticsService.GetTotalInventoryValue()}");
    }
}