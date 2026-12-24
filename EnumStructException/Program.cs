using System.Text;
using EnumStructException.Enums;
using EnumStructException.Exceptions;
using EnumStructException.Models;

namespace EnumStructException;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        var orders = CreateOrders();

        Section("2. Status dəyişikliklərinin düzgün ardıcıllığı");
        RunStatusChanges(orders);

        Section("3. Ümumi qiymətlərin hesablanması");
        PrintTotals(orders);

        Section("4. Sifariş məlumatları");
        PrintOrders(orders);

        Section("5. Yanlış məlumatlarla sifariş yaratmaq");
        TryCreateInvalidOrders();

        Section("6. Yanlış status keçidləri");
        TryInvalidTransitions(orders);
    }

    private static List<Order> CreateOrders()
    {
        Section("1. Sifarişlərin yaradılması");
        var orders = new List<Order>();

        try
        {
            orders.Add(new Order(1, "Noutbuk", 1, 2499.90m, PaymentMethod.CreditCard));
            orders.Add(new Order(2, "Qulaqlıq", 3, 89.50m, PaymentMethod.Cash));
            orders.Add(new Order(3, "Klaviatura", 2, 120m, PaymentMethod.BankTransfer));
            orders.Add(new Order(4, "Monitor", 1, 650m, PaymentMethod.CreditCard));
            Console.WriteLine($"{orders.Count} sifariş uğurla yaradıldı (hamısı {OrderStatus.Pending} statusundadır).");
        }
        catch (InvalidOrderException ex)
        {
            Console.WriteLine($"Sifariş yaradılarkən xəta: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Sifariş yaratma əməliyyatı tamamlandı.");
        }

        return orders;
    }

    private static void RunStatusChanges(List<Order> orders)
    {
        try
        {
            // 1-ci sifariş: Pending → Processing → Shipped → Delivered
            orders[0].ChangeStatus(OrderStatus.Processing);
            orders[0].ChangeStatus(OrderStatus.Shipped);
            orders[0].ChangeStatus(OrderStatus.Delivered);

            // 2-ci sifariş: Pending → Processing (mətn ilə)
            orders[1].ChangeStatus("processing");

            // 3-cü sifariş: Pending → Cancelled
            orders[2].ChangeStatus(OrderStatus.Cancelled);

            Console.WriteLine("Status dəyişikliklərinin hamısı uğurla tətbiq olundu.");
        }
        catch (InvalidOrderException ex)
        {
            Console.WriteLine($"Status dəyişdirilərkən xəta: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Status dəyişdirmə əməliyyatı tamamlandı.");
        }
    }

    private static void PrintTotals(List<Order> orders)
    {
        try
        {
            foreach (var order in orders)
                Console.WriteLine($"Sifariş #{order.Id} ({order.ProductName}): {order.CalculateTotalPrice():F2} AZN");

            Console.WriteLine($"Ümumi məbləğ: {orders.Sum(o => o.CalculateTotalPrice()):F2} AZN");
        }
        finally
        {
            Console.WriteLine("Hesablama tamamlandı.");
        }
    }

    private static void PrintOrders(List<Order> orders)
    {
        foreach (var order in orders)
        {
            Console.WriteLine($"--- Sifariş #{order.Id} ---");
            order.PrintInfo();
        }
    }

    private static void TryCreateInvalidOrders()
    {
        // Hər yanlış hal ayrıca try-catch ilə idarə olunur ki, biri digərini dayandırmasın.
        var attempts = new (string Title, Func<Order> Create)[]
        {
            ("Boş məhsul adı", () => new Order(10, "   ", 1, 10m, PaymentMethod.Cash)),
            ("Quantity = 0", () => new Order(11, "Mouse", 0, 10m, PaymentMethod.Cash)),
            ("Quantity < 0", () => new Order(12, "Mouse", -5, 10m, PaymentMethod.Cash)),
            ("Price = 0", () => new Order(13, "Mouse", 1, 0m, PaymentMethod.Cash)),
            ("Price < 0", () => new Order(14, "Mouse", 1, -9.99m, PaymentMethod.Cash)),
            ("Yanlış ödəniş növü", () => new Order(15, "Mouse", 1, 10m, (PaymentMethod)99))
        };

        foreach (var (title, create) in attempts)
        {
            try
            {
                create();
                Console.WriteLine($"[{title}] Xəta gözlənilirdi, amma sifariş yaradıldı!");
            }
            catch (InvalidOrderException ex)
            {
                Console.WriteLine($"[{title}] Tutuldu: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"[{title}] yoxlanıldı.");
            }
        }
    }

    private static void TryInvalidTransitions(List<Order> orders)
    {
        var attempts = new (string Title, Action Action)[]
        {
            ("Pending → Delivered", () => new Order(20, "Test", 1, 1m, PaymentMethod.Cash).ChangeStatus(OrderStatus.Delivered)),
            ("Pending → Shipped", () => new Order(21, "Test", 1, 1m, PaymentMethod.Cash).ChangeStatus(OrderStatus.Shipped)),
            ("Delivered → Cancelled", () => orders[0].ChangeStatus(OrderStatus.Cancelled)),
            ("Cancelled → Processing", () => orders[2].ChangeStatus(OrderStatus.Processing)),
            ("Processing → Pending", () => orders[1].ChangeStatus(OrderStatus.Pending)),
            ("Yanlış status (mətn)", () => orders[1].ChangeStatus("Archived")),
            ("Yanlış status (rəqəm)", () => orders[1].ChangeStatus("99")),
            ("Yanlış status (enum)", () => orders[1].ChangeStatus((OrderStatus)42))
        };

        foreach (var (title, action) in attempts)
        {
            try
            {
                action();
                Console.WriteLine($"[{title}] Xəta gözlənilirdi, amma keçid icra olundu!");
            }
            catch (InvalidOrderException ex)
            {
                Console.WriteLine($"[{title}] Tutuldu: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"[{title}] yoxlanıldı.");
            }
        }
    }

    private static void Section(string title)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 60));
        Console.WriteLine(title);
        Console.WriteLine(new string('=', 60));
    }
}
