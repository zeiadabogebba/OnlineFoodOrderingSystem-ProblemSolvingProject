using System.Globalization;
using System.Text;

namespace FoodOrderingWinForms;

// The data model and rules, ported one-to-one from OnlineFoodOrderingSystemCode.cpp.
// It reads and writes the same customers.txt / orders.txt format, so the console
// version and this frontend can share the same data files.

public enum OrderStatus { Preparing = 0, OnTheWay = 1, Delivered = 2 }

public sealed class MenuItem
{
    public required int Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }
    public required double Price { get; init; }
    public required string Icon { get; init; }
}

public sealed class OrderLine
{
    public int ItemId { get; set; }
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public double Price { get; set; }
    public double LineTotal => Price * Quantity;
}

public sealed class FinalOrder
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public OrderStatus Status { get; set; }
    public double TotalAmount { get; set; }
    public string DeliveryAddress { get; set; } = "";
    public List<OrderLine> Items { get; } = new();
}

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public List<FinalOrder> OrderHistory { get; } = new();
}

public sealed class FoodStore
{
    public const int MaxCustomers = 50;
    public const int MaxOrders = 100;
    public const int MaxItemsPerOrder = 20;
    public const double TaxRate = 1.12;
    public const double DeliveryCharge = 50.0;

    public static readonly string[] Categories = { "Appetizers", "Main Courses", "Desserts", "Drinks" };

    public IReadOnlyList<MenuItem> Menu { get; } = new List<MenuItem>
    {
        new() { Id = 1, Name = "Garlic Bread", Category = "Appetizers", Price = 60, Icon = "🥖" },
        new() { Id = 2, Name = "Potato wedges", Category = "Appetizers", Price = 45, Icon = "🥔" },
        new() { Id = 3, Name = "Mozzarella Sticks", Category = "Appetizers", Price = 90, Icon = "🧀" },
        new() { Id = 4, Name = "Onion Rings", Category = "Appetizers", Price = 50, Icon = "🧅" },

        new() { Id = 5, Name = "Sea Food Pasta", Category = "Main Courses", Price = 240, Icon = "🍝" },
        new() { Id = 6, Name = "Steak", Category = "Main Courses", Price = 770, Icon = "🥩" },
        new() { Id = 7, Name = "Lasagna", Category = "Main Courses", Price = 360, Icon = "🍲" },
        new() { Id = 8, Name = "Pizza", Category = "Main Courses", Price = 210, Icon = "🍕" },

        new() { Id = 9, Name = "Molten Cake", Category = "Desserts", Price = 140, Icon = "🍫" },
        new() { Id = 10, Name = "Cheesecake", Category = "Desserts", Price = 90, Icon = "🍰" },
        new() { Id = 11, Name = "Brownies", Category = "Desserts", Price = 160, Icon = "🍪" },
        new() { Id = 12, Name = "Sundae", Category = "Desserts", Price = 80, Icon = "🍨" },

        new() { Id = 13, Name = "Water", Category = "Drinks", Price = 15, Icon = "💧" },
        new() { Id = 14, Name = "Soda", Category = "Drinks", Price = 25, Icon = "🥤" },
        new() { Id = 15, Name = "Ice tea", Category = "Drinks", Price = 85, Icon = "🍹" },
        new() { Id = 16, Name = "Ice coffee", Category = "Drinks", Price = 120, Icon = "☕" },
    };

    public List<Customer> Customers { get; } = new();
    public List<FinalOrder> Orders { get; } = new();
    public List<OrderLine> Cart { get; } = new();
    public string DataFolder { get; }

    private string CustomersPath => Path.Combine(DataFolder, "customers.txt");
    private string OrdersPath => Path.Combine(DataFolder, "orders.txt");

    public FoodStore(string dataFolder) => DataFolder = dataFolder;

    // Use the project folder (next to the C++ source) so both versions share the
    // same data files; fall back to the folder the app runs from.
    public static string FindDataFolder()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "OnlineFoodOrderingSystemCode.cpp")))
                return dir.FullName;
        }
        return AppContext.BaseDirectory;
    }

    // ---------- Loading and saving (same format as loadCustomers/loadOrders/save*) ----------

    public void Load()
    {
        Customers.Clear();
        Orders.Clear();

        if (File.Exists(CustomersPath))
        {
            foreach (var line in File.ReadAllLines(CustomersPath))
            {
                if (Customers.Count >= MaxCustomers) break;
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(',', 5);
                if (p.Length < 5 || !int.TryParse(p[0], out int id)) continue;
                Customers.Add(new Customer { Id = id, Name = p[1], Email = p[2], Phone = p[3], Address = p[4] });
            }
        }

        if (File.Exists(OrdersPath))
        {
            foreach (var line in File.ReadAllLines(OrdersPath))
            {
                if (Orders.Count >= MaxOrders) break;
                var p = line.Split(',');
                if (p.Length < 6) continue;
                if (!int.TryParse(p[0], out int orderId) || !int.TryParse(p[1], out int customerId) ||
                    !int.TryParse(p[2], out int status) || !TryNumber(p[3], out double total) ||
                    !int.TryParse(p[5], out int itemCount))
                    continue;

                var order = new FinalOrder
                {
                    OrderId = orderId,
                    CustomerId = customerId,
                    Status = (OrderStatus)Math.Clamp(status, 0, 2),
                    TotalAmount = total,
                    DeliveryAddress = p[4],
                };
                for (int i = 0; i < itemCount && i < MaxItemsPerOrder; i++)
                {
                    int b = 6 + i * 4;
                    if (b + 3 >= p.Length) break;
                    int.TryParse(p[b], out int itemId);
                    int.TryParse(p[b + 2], out int qty);
                    TryNumber(p[b + 3], out double price);
                    order.Items.Add(new OrderLine { ItemId = itemId, Name = p[b + 1], Quantity = qty, Price = price });
                }
                Orders.Add(order);
                var owner = Find(customerId);
                if (owner != null && owner.OrderHistory.Count < MaxOrders) owner.OrderHistory.Add(order);
            }
        }
    }

    public void Save()
    {
        var inv = CultureInfo.InvariantCulture;
        var sb = new StringBuilder();
        foreach (var o in Orders)
        {
            sb.Append(inv, $"{o.OrderId},{o.CustomerId},{(int)o.Status},{o.TotalAmount:F2},{o.DeliveryAddress},{o.Items.Count}");
            foreach (var it in o.Items)
                sb.Append(inv, $",{it.ItemId},{it.Name},{it.Quantity},{it.Price:F2}");
            sb.Append('\n');
        }
        File.WriteAllText(OrdersPath, sb.ToString());

        sb.Clear();
        foreach (var c in Customers)
            sb.Append(inv, $"{c.Id},{c.Name},{c.Email},{c.Phone},{c.Address}\n");
        File.WriteAllText(CustomersPath, sb.ToString());
    }

    // "Save all & exit" in the console version marks every open order as delivered first.
    public void SaveAndExit()
    {
        foreach (var o in Orders)
            if (o.Status != OrderStatus.Delivered) o.Status = OrderStatus.Delivered;
        Save();
    }

    // ---------- Customers ----------

    public Customer? Find(int id) => Customers.FirstOrDefault(c => c.Id == id);

    public Customer Register(string name, string email, string phone, string address)
    {
        if (Customers.Count >= MaxCustomers)
            throw new InvalidOperationException("Cannot register more customers. System limit reached.");
        var c = new Customer
        {
            Id = Customers.Count + 1,
            Name = Clean(name),
            Email = Clean(email),
            Phone = Clean(phone),
            Address = Clean(address),
        };
        Customers.Add(c);
        Save();
        return c;
    }

    // Empty values keep the current one, like the console's "press Enter to keep".
    public void UpdateCustomer(Customer c, string name, string email, string phone, string address)
    {
        if (name.Length > 0) c.Name = Clean(name);
        if (email.Length > 0) c.Email = Clean(email);
        if (phone.Length > 0) c.Phone = Clean(phone);
        if (address.Length > 0) c.Address = Clean(address);
        Save();
    }

    public static bool IsValidName(string name) =>
        name.Length > 0 && name.All(ch => char.IsAsciiLetter(ch) || char.IsWhiteSpace(ch));

    public static bool IsValidEmail(string email) =>
        email.Contains('@') && email.Any(char.IsAsciiLetter) && email.Any(char.IsAsciiDigit);

    public static bool IsValidPhone(string phone) =>
        phone.Length > 0 && phone.All(char.IsAsciiDigit);

    // ---------- Cart and checkout ----------

    public string? AddToCart(MenuItem item, int quantity)
    {
        if (quantity <= 0) return "Invalid quantity.";
        var existing = Cart.FirstOrDefault(l => l.ItemId == item.Id);
        if (existing != null)
        {
            existing.Quantity += quantity;
            return null;
        }
        if (Cart.Count >= MaxItemsPerOrder) return "Cart full! Cannot add more items.";
        Cart.Add(new OrderLine { ItemId = item.Id, Name = item.Name, Quantity = quantity, Price = item.Price });
        return null;
    }

    public double Subtotal => Cart.Sum(l => l.LineTotal);
    public double Tax => Subtotal * TaxRate - Subtotal;
    public double Total => Subtotal * TaxRate + DeliveryCharge;

    public FinalOrder Checkout(int customerId, string deliveryAddress)
    {
        if (Cart.Count == 0) throw new InvalidOperationException("Cannot checkout. Your cart is empty.");
        if (Orders.Count >= MaxOrders) throw new InvalidOperationException("The system can't take more orders.");

        var order = new FinalOrder
        {
            OrderId = Orders.Count + 1,
            CustomerId = customerId,
            Status = OrderStatus.Preparing,
            DeliveryAddress = Clean(deliveryAddress),
        };
        foreach (var l in Cart)
            order.Items.Add(new OrderLine { ItemId = l.ItemId, Name = l.Name, Quantity = l.Quantity, Price = l.Price });
        order.TotalAmount = order.Items.Sum(l => l.LineTotal) * TaxRate + DeliveryCharge;

        // Same rule as checkout() in C++: the customer's previous order is marked delivered.
        var last = Orders.LastOrDefault(o => o.CustomerId == customerId);
        if (last != null) last.Status = OrderStatus.Delivered;

        Orders.Add(order);
        var owner = Find(customerId);
        if (owner != null && owner.OrderHistory.Count < MaxOrders) owner.OrderHistory.Add(order);

        Cart.Clear();
        Save();
        return order;
    }

    // Commas and line breaks would break the comma-separated data files.
    private static string Clean(string s) =>
        s.Replace(',', ' ').Replace('\r', ' ').Replace('\n', ' ').Trim();

    private static bool TryNumber(string s, out double v) =>
        double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
}
