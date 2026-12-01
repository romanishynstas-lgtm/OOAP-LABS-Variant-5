using System;



// ===== ПРОДУКТ: замовлення =====
class Order
{
    public string Model;
    public string Country;
    public double Price;
    public int DeliveryDays;

    public void Print()
    {
        Console.WriteLine(Model + " | країна: " + Country + " | ціна: " + Price + " $ | доставка: " + DeliveryDays + " днів");
    }
}

// ===== АБСТРАКТНИЙ БУДІВЕЛЬНИК =====
abstract class OrderBuilder
{
    protected Order order;

    public void CreateOrder() { order = new Order(); }
    public void SetModel(string model) { order.Model = model; }
    public abstract void SetCountry();
    public abstract void SetPrice(double basePrice);
    public abstract void SetDelivery();
    public Order GetOrder() { return order; }
}

// ===== КОНКРЕТНІ БУДІВЕЛЬНИКИ =====
class UsaOrderBuilder : OrderBuilder
{
    public override void SetCountry() { order.Country = "США"; }
    public override void SetPrice(double basePrice) { order.Price = basePrice; }
    public override void SetDelivery() { order.DeliveryDays = 14; }
}

class ChinaOrderBuilder : OrderBuilder
{
    public override void SetCountry() { order.Country = "Китай"; }
    public override void SetPrice(double basePrice) { order.Price = basePrice * 0.7; } // на 30% дешевше
    public override void SetDelivery() { order.DeliveryDays = 30; }
}

// ===== РОЗПОРЯДНИК (Director): інтернет-магазин =====
class OnlineShop
{
    public Order MakeOrder(OrderBuilder builder, string model, double basePrice)
    {
        builder.CreateOrder();
        builder.SetModel(model);
        builder.SetCountry();
        builder.SetPrice(basePrice);
        builder.SetDelivery();
        return builder.GetOrder();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // каталог моделей і базова ціна (у США)
        string[] models = { "Phone 15", "Phone 15 Pro", "Phone Mini" };
        double[] prices = { 800, 1100, 600 };

        Console.WriteLine("Оберіть модель:");
        for (int i = 0; i < models.Length; i++)
            Console.WriteLine((i + 1) + ". " + models[i]);
        int m;
        while (!int.TryParse(Console.ReadLine(), out m) || m < 1 || m > models.Length)
            Console.WriteLine("Введіть номер від 1 до " + models.Length);
        m = m - 1;

        Console.WriteLine("Оберіть країну виробника: 1 - США, 2 - Китай");
        string c = Console.ReadLine() ?? "";

        // вибір країни = вибір будівельника
        OrderBuilder builder;
        if (c == "2")
            builder = new ChinaOrderBuilder();
        else
            builder = new UsaOrderBuilder();

        OnlineShop shop = new OnlineShop();
        Order order = shop.MakeOrder(builder, models[m], prices[m]);

        Console.WriteLine("\n--- Ваше замовлення ---");
        order.Print();

        Console.ReadKey();
    }
}