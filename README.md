# Order Management (C# / .NET 10)

Kiçik onlayn alış-veriş sisteminin sifariş idarəetmə hissəsi: enum-lar, öz exception class-ı və status keçid qaydaları.

## Struktur

```
EnumStructException/
├── Enums/        OrderStatus, PaymentMethod
├── Exceptions/   InvalidOrderException
├── Models/       Order
└── Program.cs    Demo (try / catch / finally)
```

## Status keçidləri

| Haradan    | Hara                    |
|------------|-------------------------|
| Pending    | Processing, Cancelled   |
| Processing | Shipped, Cancelled      |
| Shipped    | Delivered               |
| Delivered  | — (ləğv edilə bilməz)   |
| Cancelled  | — (dəyişdirilə bilməz)  |

## Biznes qaydaları

Aşağıdakı hallarda `InvalidOrderException` atılır:

- məhsul adı boşdur;
- `Quantity` və ya `Price` 0 və ya mənfidir;
- yanlış status / ödəniş dəyəri verilib (enum və ya mətn);
- yanlış status keçidi, ləğv edilmiş sifarişin dəyişdirilməsi, çatdırılmış sifarişin ləğvi.

## İşə salmaq

```bash
dotnet run --project EnumStructException
```
