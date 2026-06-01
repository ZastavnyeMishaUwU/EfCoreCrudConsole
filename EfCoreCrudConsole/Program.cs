using Microsoft.EntityFrameworkCore;
using var db = new AppDbContext();
db.Database.EnsureCreated();

while (true)
{
    Console.WriteLine("\n=== CRUD меню ===");
    Console.WriteLine("1. Додати товар");
    Console.WriteLine("2. Вивести всі товари");
    Console.WriteLine("3. Редагувати товар");
    Console.WriteLine("4. Видалити товар");
    Console.WriteLine("0. Вийти");
    Console.Write("Ваш вибір: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddProduct();
            break;
        case "2":
            ShowProducts();
            break;
        case "3":
            EditProduct();
            break;
        case "4":
            DeleteProduct();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("Невірний вибір.");
            break;
    }
}

void AddProduct()
{
    Console.Write("Назва товару: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Ціна: ");
    double price = double.Parse(Console.ReadLine() ?? "0");

    Console.Write("Кількість: ");
    int quantity = int.Parse(Console.ReadLine() ?? "0");

    Product product = new Product
    {
        Name = name,
        Price = price,
        Quantity = quantity
    };

    db.Products.Add(product);
    db.SaveChanges();

    Console.WriteLine("Товар додано.");
}

void ShowProducts()
{
    List<Product> products = db.Products.ToList();

    if (products.Count == 0)
    {
        Console.WriteLine("Товарів немає.");
        return;
    }

    Console.WriteLine("\nСписок товарів:");

    foreach (Product product in products)
    {
        Console.WriteLine(
            $"ID: {product.Id} | Назва: {product.Name} | Ціна: {product.Price} | Кількість: {product.Quantity}"
        );
    }
}

void EditProduct()
{
    Console.Write("Введіть ID товару для редагування: ");
    int id = int.Parse(Console.ReadLine() ?? "0");

    Product? product = db.Products.Find(id);

    if (product == null)
    {
        Console.WriteLine("Товар не знайдено.");
        return;
    }

    Console.Write("Нова назва товару: ");
    product.Name = Console.ReadLine() ?? product.Name;

    Console.Write("Нова ціна: ");
    product.Price = double.Parse(Console.ReadLine() ?? product.Price.ToString());

    Console.Write("Нова кількість: ");
    product.Quantity = int.Parse(Console.ReadLine() ?? product.Quantity.ToString());

    db.SaveChanges();

    Console.WriteLine("Товар оновлено.");
}

void DeleteProduct()
{
    Console.Write("Введіть ID товару для видалення: ");
    int id = int.Parse(Console.ReadLine() ?? "0");

    Product? product = db.Products.Find(id);

    if (product == null)
    {
        Console.WriteLine("Товар не знайдено.");
        return;
    }

    db.Products.Remove(product);
    db.SaveChanges();

    Console.WriteLine("Товар видалено.");
}

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public double Price { get; set; }

    public int Quantity { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=shop.db");
    }
}