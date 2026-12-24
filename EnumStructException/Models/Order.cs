using EnumStructException.Enums;
using EnumStructException.Exceptions;

namespace EnumStructException.Models;

public class Order
{
    // İcazə verilən status keçidləri: hər status üçün keçid edə biləcəyi statuslar.
    private static readonly IReadOnlyDictionary<OrderStatus, OrderStatus[]> AllowedTransitions =
        new Dictionary<OrderStatus, OrderStatus[]>
        {
            [OrderStatus.Pending] = [OrderStatus.Processing, OrderStatus.Cancelled],
            [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
            [OrderStatus.Shipped] = [OrderStatus.Delivered],
            [OrderStatus.Delivered] = [],
            [OrderStatus.Cancelled] = []
        };

    public int Id { get; }
    public string ProductName { get; }
    public int Quantity { get; }
    public decimal Price { get; }
    public OrderStatus Status { get; private set; }
    public PaymentMethod PaymentMethod { get; }

    public Order(int id, string productName, int quantity, decimal price, PaymentMethod paymentMethod)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new InvalidOrderException("Məhsulun adı boş ola bilməz.");

        if (quantity <= 0)
            throw new InvalidOrderException($"Miqdar 0-dan böyük olmalıdır (verilən: {quantity}).");

        if (price <= 0)
            throw new InvalidOrderException($"Qiymət 0-dan böyük olmalıdır (verilən: {price}).");

        if (!Enum.IsDefined(paymentMethod))
            throw new InvalidOrderException($"Yanlış ödəniş növü: '{(int)paymentMethod}'.");

        Id = id;
        ProductName = productName.Trim();
        Quantity = quantity;
        Price = price;
        PaymentMethod = paymentMethod;
        Status = OrderStatus.Pending; // Yeni sifariş həmişə Pending statusu ilə başlayır.
    }

    /// <summary>Sifarişin statusunu yalnız icazə verilən keçidlər üzrə dəyişir.</summary>
    public void ChangeStatus(OrderStatus newStatus)
    {
        if (!Enum.IsDefined(newStatus))
            throw new InvalidOrderException($"Yanlış status dəyəri: '{(int)newStatus}'.");

        if (Status == OrderStatus.Cancelled)
            throw new InvalidOrderException(
                $"Sifariş #{Id} artıq ləğv edilib, statusu dəyişdirilə bilməz.");

        if (Status == OrderStatus.Delivered && newStatus == OrderStatus.Cancelled)
            throw new InvalidOrderException(
                $"Sifariş #{Id} artıq çatdırılıb, ləğv edilə bilməz.");

        if (!AllowedTransitions[Status].Contains(newStatus))
            throw new InvalidOrderException(
                $"Sifariş #{Id} üçün yanlış status keçidi: {Status} → {newStatus}.");

        Status = newStatus;
    }

    /// <summary>Statusu mətn şəklində qəbul edir (məs. istifadəçi daxil etdikdə). Yanlış dəyər InvalidOrderException atır.</summary>
    public void ChangeStatus(string newStatus)
    {
        // Enum.TryParse "99" kimi rəqəmləri də qəbul edir, ona görə IsDefined də yoxlanılır.
        if (string.IsNullOrWhiteSpace(newStatus)
            || !Enum.TryParse(newStatus.Trim(), ignoreCase: true, out OrderStatus parsed)
            || !Enum.IsDefined(parsed))
        {
            throw new InvalidOrderException($"Yanlış status dəyəri: '{newStatus}'.");
        }

        ChangeStatus(parsed);
    }

    /// <summary>Sifarişin ümumi qiymətini (Quantity * Price) hesablayır.</summary>
    public decimal CalculateTotalPrice() => Quantity * Price;

    /// <summary>Sifariş haqqında bütün məlumatları ekrana çıxarır (enum-lar adları ilə).</summary>
    public void PrintInfo()
    {
        Console.WriteLine($"  Sifariş ID   : {Id}");
        Console.WriteLine($"  Məhsul       : {ProductName}");
        Console.WriteLine($"  Miqdar       : {Quantity}");
        Console.WriteLine($"  Qiymət       : {Price:F2} AZN");
        Console.WriteLine($"  Ümumi qiymət : {CalculateTotalPrice():F2} AZN");
        Console.WriteLine($"  Status       : {Status}");
        Console.WriteLine($"  Ödəniş növü  : {PaymentMethod}");
    }
}
