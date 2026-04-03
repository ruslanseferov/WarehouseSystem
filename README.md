# Warehouse Management System

A console-based warehouse management application built with **C# / .NET 8**. The system manages product inventory and order fulfillment through a full order lifecycle — from creation to reservation to shipping — with analytics for inventory and order tracking.

---

## Features

- **Inventory management** — create products, add/reduce stock, and check availability
- **Stock reservation** — reserve stock when an order is confirmed, with automatic rollback if any item fails to reserve
- **Order lifecycle** — orders progress through four statuses: `Pending → Reserved → Shipped → Cancelled`
- **Order cancellation** — cancelling a reserved order automatically releases stock back to inventory
- **Analytics** — calculate total inventory value, find the most ordered product, identify low-stock products, and count shipped orders
- **Seed data** — repository is pre-populated with sample products on startup

---

## Tech Stack

| Technology | Purpose |
|---|---|
| C# / .NET 8 | Application logic |
| In-memory repository | Data storage via `Dictionary<int, T>` |
| Service layer | Business logic separation (Inventory, Order, Analytics) |
| Enum (`OrderStatus`) | Type-safe order state management |

> **Note:** This project uses in-memory storage — data is not persisted between runs. It was built to focus on business logic and service architecture rather than database integration.

---

## Project Structure

```
WarehouseSystem/
├── Models/
│   ├── Product.cs              # Product entity (Id, Name, Price, QuantityInStock)
│   ├── Order.cs                # Order entity with list of OrderItems
│   ├── OrderItem.cs            # Line item with quantity and price snapshot
│   └── OrderStatus.cs          # Enum: Pending, Reserved, Shipped, Cancelled
├── Repository/
│   └── WarehouseRepository.cs  # In-memory data store with Dictionary-based lookup
├── Services/
│   ├── InventoryService.cs     # Stock add/reduce/reserve/release/ship logic
│   ├── OrderService.cs         # Order creation, reservation, shipping, cancellation
│   └── AnalyticsService.cs     # Inventory value, top products, low stock, shipped count
├── DataSeeder.cs               # Populates repository with initial sample data
└── Program.cs                  # Entry point and demonstration of the system
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)

No database setup required — the system runs entirely in memory.

---

## Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/ruslanseferov/WarehouseSystem.git
   cd WarehouseSystem/WarehouseSystem
   ```

2. **Run the application**
   ```bash
   dotnet run
   ```

The program seeds sample data, creates two orders, reserves and ships them, then prints the total inventory value.

---

## Order Lifecycle

```
Pending ──► Reserved ──► Shipped
   │
   └────────────────────► Cancelled
```

- **Pending** — order created, items added but stock not yet reserved
- **Reserved** — stock deducted from inventory; rollback occurs if any item fails
- **Shipped** — order fulfilled and timestamped
- **Cancelled** — if reserved, stock is automatically released back to inventory; shipped orders cannot be cancelled

---

## What I Learned

- Designing a service layer with clear separation of concerns (inventory logic vs. order logic vs. analytics)
- Implementing a **rollback mechanism** — if stock reservation fails for any item in an order, all previously reserved items are released
- Using an **enum** to enforce valid state transitions rather than raw strings or integers
- Storing a **price snapshot** (`UnitPrice`) on `OrderItem` so order history remains accurate even if product prices change later
- Building an in-memory repository using `Dictionary<int, T>` as a lightweight alternative to a database
