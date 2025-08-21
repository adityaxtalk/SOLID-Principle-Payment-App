
---

# **1️⃣ S – Single Responsibility Principle (SRP)**

**Definition:**

> A class should have **only one reason to change**, meaning it should have **one responsibility**.

**Implementation in our project:**

| Class                                                 | Responsibility                                             |
| ----------------------------------------------------- | ---------------------------------------------------------- |
| `Product`                                             | Represents a product data.                                 |
| `User`                                                | Represents user data.                                      |
| `ProductRepository`                                   | Manages products in memory (add, get total, get all).      |
| `ShoppingCartController`                              | Handles cart operations (add product, show cart).          |
| `CheckoutService`                                     | Handles checkout flow (payment + notification + discount). |
| `DiscountService`                                     | Handles discount logic.                                    |
| `CreditCardPayment` / `PayPalPayment`                 | Handles specific payment logic.                            |
| `EmailNotificationService` / `SMSNotificationService` | Handles notification sending.                              |

✅ **Benefit:**

* Each class changes **only if its responsibility changes**.
* Example: If we need a new **payment method**, we modify only `CreditCardPayment` or add a new class, **without touching the cart or checkout logic**.

---

# **2️⃣ O – Open/Closed Principle (OCP)**

**Definition:**

> Software entities (classes, modules) should be **open for extension, but closed for modification**.

**Implementation in our project:**

* `IPaymentMethod` interface allows adding new payment types: CreditCard, PayPal, etc.
* `INotificationService` allows adding new notifications: Email, SMS, WhatsApp, etc.
* `IDiscountService` allows adding new discount strategies.

**Example:** Adding a new payment method:

```csharp
public class BitcoinPayment : IPaymentMethod
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"Paid ${amount} using Bitcoin.");
    }
}
```

* No changes needed in `CheckoutService` or `ShoppingCartController`.
* We just register it in DI:

```csharp
services.AddTransient<IPaymentMethod, BitcoinPayment>();
```

✅ **Benefit:**

* Extensible without breaking existing code.
* Reduces **regression risk** in enterprise projects.

---

# **3️⃣ L – Liskov Substitution Principle (LSP)**

**Definition:**

> Subtypes must be **replaceable** for their base types without affecting correctness.

**Implementation:**

* `CheckoutService` depends on `IPaymentMethod` and `INotificationService`.
* Any concrete implementation can replace another without breaking `CheckoutService`.

**Example:**

```csharp
IPaymentMethod payment = new CreditCardPayment();
payment.Pay(100); // works
payment = new PayPalPayment();
payment.Pay(100); // still works
```

* `CheckoutService` does **not care** which payment method is used, as long as it implements `IPaymentMethod`.

✅ **Benefit:**

* Allows **swapping implementations** easily.
* Useful in real projects for **dynamic service selection**.

---

# **4️⃣ I – Interface Segregation Principle (ISP)**

**Definition:**

> Clients should not be forced to depend on methods they **do not use**.
> Use **small, focused interfaces** instead of one large interface.

**Implementation:**

* We created **focused interfaces**:

  * `IPaymentMethod` → only `Pay(amount)`
  * `INotificationService` → only `Notify(message)`
  * `IDiscountService` → only `ApplyDiscount(user, total)`
  * `IProductRepository` → only product-related methods

**Benefit:**

* `CreditCardPayment` only implements `IPaymentMethod`.
* It **does not implement notification or discount methods**, avoiding unnecessary dependencies.
* Makes code **more maintainable**.

---

# **5️⃣ D – Dependency Inversion Principle (DIP)**

**Definition:**

> High-level modules should **depend on abstractions**, not concrete implementations.

**Implementation in our project:**

* `CheckoutService` is high-level, it **does not create instances** of payment or notification.
* It **depends on interfaces**: `IPaymentMethod`, `INotificationService`, `IDiscountService`.

**DI Container** resolves concrete classes:

```csharp
var serviceProvider = new ServiceCollection()
    .AddTransient<IPaymentMethod, CreditCardPayment>()
    .AddTransient<INotificationService, EmailNotificationService>()
    .AddTransient<IDiscountService, DiscountService>()
    .AddTransient<CheckoutService>()
    .BuildServiceProvider();

var checkoutService = serviceProvider.GetService<CheckoutService>();
```

✅ **Benefit:**

* `CheckoutService` can work with **any implementation** of payment, notification, or discount.
* Makes the code **testable**: we can inject mocks during unit testing.

---

# **✅ How SOLID Principles Work Together**

1. **SRP** → Classes are simple, each has one job.
2. **OCP** → We can extend with new payment, discount, or notification methods.
3. **LSP** → Any subclass or implementation can replace another safely.
4. **ISP** → Interfaces are focused, clients implement only what they need.
5. **DIP** → High-level modules rely on abstractions, not concrete classes.

**Result:**

* The app is **modular, extensible, testable, and maintainable**.
* Close to **real enterprise architecture**.

---

# **Visual Flow in Our Project**

```
[User] --> [ShoppingCartController] --> [ProductRepository]
                               \
                                --> [CheckoutService] --> [IPaymentMethod] --> [CreditCard/PayPal/...]
                                                     \
                                                      --> [INotificationService] --> [Email/SMS/...]
                                                     \
                                                      --> [IDiscountService] --> [DiscountService]
```

* **Controller handles cart operations**
* **CheckoutService handles payment flow**
* **Payment, Notification, Discount** are **injectable and swappable**
