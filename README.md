# COFFEE SHOP MANAGEMENT SYSTEM
## USING SOFTWARE DESIGN PATTERNS

---

## INTRODUCTION

The Food and Beverage (F&B) industry, particularly the coffee and tea shop segment, has experienced exponential growth in recent years. Modern coffee shops no longer serve just traditional coffee; their menus have heavily diversified to include a wide variety of customizable beverages (milk teas, macchiatos, fruit teas) alongside pastries and side dishes. This diversification introduces significant operational and software-level complexities:

**Complex Product Customization**: Beverages require highly dynamic attributes. A single cup of milk tea can have varying ice levels, sugar percentages, and multiple combinations of toppings. Managing these permutations using basic object-oriented structures often leads to rigid and repetitive code.

**Dynamic Pricing and Promotions**: Shops frequently implement diverse pricing strategies, including membership tier discounts, happy-hour rates, and seasonal combo offers. Hardcoding these rules makes the system fragile and difficult to update.

**Real-time Synchronization**: There is a critical need for seamless communication between the ordering counter, the preparation area (barista/kitchen), and the management dashboard to ensure timely service.

**System Scalability**: As the business scales, the software must accommodate new product lines or external integrations without requiring a complete rewrite of the core architecture.

This project demonstrates how design patterns (Singleton, Decorator, Strategy, Observer) can be systematically applied to build a maintainable, extensible, and robust F&B management system.

---

## SYSTEM ARCHITECTURE

The system follows a layered architecture with four core design patterns:

### Layered Structure

─────────────────────────────────────────────────────────────┐
│ PRESENTATION LAYER │
│ Windows Forms (WinForms) │
└─────────────────────────┬───────────────────────────────────┘
│
▼
┌─────────────────────────────────────────────────────────────┐
│ BUSINESS LOGIC LAYER │
│ Services / Business Rules / Pattern Logic │
└─────────────────────────┬───────────────────────────────────┘
│
▼
┌─────────────────────────────────────────────────────────────┐
│ DATA LAYER │
│ Entity Framework Core / SQL Server Database │
└─────────────────────────────────────────────────────────────┘



---

## DESIGN PATTERNS APPLIED

### Singleton Pattern

**Context**: The system contains shared data that must remain consistent across multiple modules, especially configuration values and user session information.

**Application**:
- **SystemConfigManager**: Stores shared configuration data such as shop information, invoice header, and common system settings.
- **CurrentUserSession**: Stores the currently logged-in user and role information.
- **OrderService**: Manages the observer list and ensures all observers receive notifications from the same instance.

**Benefits**:
- Centralizes shared data management
- Avoids duplicate configuration instances
- Keeps user session information consistent
- Simplifies access to common system-wide data

---

### Decorator Pattern

**Context**: Beverages in the system support multiple paid customization options including toppings, size upgrades, and extra add-ons. Creating a separate subclass for every possible combination leads to class explosion.

**Structure**:
- **Beverage**: Component interface
- **Base beverages** (MilkTea, BlackCoffee, PeachTea): Concrete Components
- **BeverageDecorator**: Decorator base class
- **Concrete decorators**: BobaDecorator, CheeseFoamDecorator, LargeSizeDecorator, ExtraShotDecorator

**Benefits**:
- Supports flexible beverage customization
- Avoids class explosion
- Keeps paid options modular
- Makes new customization options easier to add

---

### Strategy Pattern

**Context**: The billing workflow contains behavior that changes depending on the selected promotion rule and payment method. Implementing all behaviors inside a single class creates tight coupling.

**Promotion Calculation (IDiscountStrategy)**:
- NoDiscountStrategy
- PercentageDiscountStrategy
- FixedAmountDiscountStrategy

**Payment Method Handling (IPaymentStrategy)**:
- CashPaymentStrategy
- BankTransferPaymentStrategy
- EWalletPaymentStrategy

**Benefits**:
- Removes large conditional blocks from payment processing
- Keeps discount logic and payment logic modular
- Improves readability and maintainability
- Allows behavior to change without modifying the main checkout flow

---

### Observer Pattern

**Context**: The coffee shop workflow requires real-time communication between Cashier and Bartender. Directly coupling these modules would make the design rigid and difficult to maintain.

**Structure**:
- **OrderService (Subject)** : Manages observers and sends notifications
- **IOrderObserver (Interface)** : Defines Update(OrderEvent) method
- **BartenderObserver**: Listens for OrderCreated events
- **CashierObserver**: Listens for OrderStatusChanged events
- **OrderEvent**: Contains EventType, OrderId, Status, Timestamp

**Benefits**:
- Real-time synchronization between Cashier and Bartender
- Loose coupling between modules
- Easy to add new observers (ManagerObserver, KitchenObserver)
- No need for constant database polling

---

## FEATURES

### Order Taking
Cashier selects product category, searches for products, and adds items with customization (size, toppings, extra add-ons). Items can be updated or deleted before submission.

### Beverage Customization
Supports dynamic customization including:
- Size selection (S/M/L)
- Sugar level adjustment
- Ice level adjustment
- Paid toppings (Boba, Cheese Foam, Jelly, Pudding)
- Extra add-ons (Extra Shot, Syrup)

### Promotion Management
Three discount types supported:
- No discount
- Percentage discount (up to 100%)
- Fixed amount discount
- Minimum order requirements for promotion eligibility

### Payment Processing
Supports three payment methods:
- Cash
- Bank Transfer
- E-Wallet
Each payment method generates a unique reference code with timestamp.

### Real-time Order Synchronization
- Cashier creates order → Bartender screen updates automatically
- Bartender marks order as Preparing → Cashier receives notification
- Bartender marks order as Completed → Cashier receives notification
- Order disappears from Bartender queue when completed

### Inventory Management
- Ingredient intake tracking with supplier information
- Automatic stock deduction based on recipe consumption
- Minimum stock threshold alerts
- Inventory report generation

### Reporting
- Daily Revenue Report by shift, staff, and time period
- Revenue by Item with category breakdown
- Best/Slow Sellers Report
- Inventory Report with low-stock alerts

### Role-Based Access Control

| Role | Permissions |
|------|-------------|
| **Manager** | Manage products, ingredients, recipes, promotions, reports, user accounts |
| **Cashier** | Create orders, customize beverages, apply promotions, process payments |
| **Bartender** | View orders, update order status (Preparing/Completed) |
| **Warehouse Staff** | Record ingredient intake, manage ingredient data, view stock |

---

## TECHNOLOGY STACK

| Component | Technology |
|-----------|------------|
| **IDE** | Microsoft Visual Studio 2022 |
| **Programming Language** | C# (.NET 8) |
| **UI Framework** | Windows Forms (WinForms) |
| **Database** | Microsoft SQL Server 2019+ |
| **ORM** | Entity Framework Core 8 (Code First) |
| **Version Control** | Git with GitHub |
| **Package Manager** | NuGet |
| **Runtime Target** | .NET 8 (Windows) |

---

## PROJECT STRUCTURE
CoffeeShopManagement/
│
├── CoffeeShopManagement.WinForms/ # Presentation Layer
│ ├── Forms/
│ │ ├── frmLogin.cs
│ │ ├── frmDashboard.cs
│ │ ├── frmCashier.cs
│ │ ├── frmCashier_Product.cs
│ │ ├── frmCashier_DetailProduct.cs
│ │ ├── frmPayment.cs
│ │ ├── frmInvoice.cs
│ │ └── frmBartender.cs
│ └── Program.cs
│
├── CoffeeShopManagement.Business/ # Business Logic Layer
│ ├── Services/
│ │ ├── BSLogin.cs
│ │ ├── BSOrder.cs
│ │ └── BSPayment.cs
│ ├── Patterns/
│ │ ├── Decorator/
│ │ │ ├── IBeverage.cs
│ │ │ ├── BaseBeverage.cs
│ │ │ ├── BeverageDecorator.cs
│ │ │ ├── BobaDecorator.cs
│ │ │ ├── CheeseFoamDecorator.cs
│ │ │ ├── LargeSizeDecorator.cs
│ │ │ └── ExtraShotDecorator.cs
│ │ ├── Strategy/
│ │ │ ├── IDiscountStrategy.cs
│ │ │ ├── PercentageDiscountStrategy.cs
│ │ │ ├── FixedAmountDiscountStrategy.cs
│ │ │ ├── IPaymentStrategy.cs
│ │ │ ├── CashPaymentStrategy.cs
│ │ │ ├── BankTransferStrategy.cs
│ │ │ └── EWalletStrategy.cs
│ │ └── Observer/
│ │ ├── IOrderObserver.cs
│ │ ├── IOrderSubject.cs
│ │ ├── OrderService.cs
│ │ ├── BartenderObserver.cs
│ │ ├── CashierObserver.cs
│ │ └── OrderEvent.cs
│ └── DBMain.cs
│
├── CoffeeShopManagement.Data/ # Data Layer
│ ├── AppDbContext.cs
│ ├── Entities/
│ │ ├── User.cs
│ │ ├── Product.cs
│ │ ├── Category.cs
│ │ ├── Order.cs
│ │ ├── OrderItem.cs
│ │ ├── Payment.cs
│ │ ├── Ingredient.cs
│ │ ├── Recipe.cs
│ │ ├── Promotion.cs
│ │ └── InventoryTransaction.cs
│ └── Migrations/
│
└── CoffeeShopManagement.Shared/ # Shared Utilities
├── DTOs/
├── Enums/
│ ├── RoleEnum.cs
│ ├── OrderStatusEnum.cs
│ ├── PaymentMethodEnum.cs
│ └── DiscountTypeEnum.cs
├── Constants/
├── SystemConfigManager.cs
└── CurrentUserSession.cs



---

## SCREEN FLOW

1. **Login Screen** → User enters credentials, selects role
2. **Role-based Dashboard** → Displays role-specific modules
3. **Cashier Flow**:
   - Select category → Select products → Customize (size/toppings)
   - Review cart → Apply promotion → Select payment method
   - Confirm payment → Generate invoice
4. **Bartender Flow**:
   - View real-time order queue
   - Update status: Ordered → Preparing → Completed
   - Receive notifications for new orders

---

## TESTING RESULTS

### Decorator Pattern Tests
| Test | Input | Result |
|------|-------|--------|
| TC-DEC-01 | Black Coffee + Large Size | Total = 35,000 VND ✅ |
| TC-DEC-02 | Bac Xiu + Boba + Cheese Foam | Total = 39,000 VND ✅ |
| TC-DEC-03 | Black Coffee + Large + Boba + Extra Shot | Total = 55,000 VND ✅ |
| TC-DEC-05 | Black Coffee only (no customization) | Total = 25,000 VND ✅ |

### Strategy Pattern Tests
| Test | Input | Result |
|------|-------|--------|
| TC-STR-01 | Subtotal 100,000 + No Promotion | Total = 100,000 VND ✅ |
| TC-STR-02 | Subtotal 100,000 + 10% Off | Total = 90,000 VND ✅ |
| TC-STR-03 | Subtotal 100,000 + 20,000 Off | Total = 80,000 VND ✅ |
| TC-STR-05 | Payment: Cash | Reference: CASH-20260418203345 ✅ |

### Observer Pattern Tests
| Test | Input | Result |
|------|-------|--------|
| TC-OBS-01 | Cashier confirms order | Bartender screen auto-refreshes ✅ |
| TC-OBS-02 | Bartender marks Preparing | Cashier receives notification ✅ |
| TC-OBS-03 | Bartender marks Completed | Order disappears from queue ✅ |

---

## TEAM MEMBERS

| No. | Student ID | Name |
|-----|------------|------|
| 1 | 23110004 | Vo Nguyen Ngoc Bich |
| 2 | 23110019 | Huynh Gia Han |
| 3 | 23110051 | Tran Thi To Nhu |
| 4 | 23110065 | Mai Tran Thuy Trang |

---

## ACKNOWLEDGMENT

This project was completed as the final assignment for the Software Design Patterns course at Ho Chi Minh City University of Technology and Engineering. We would like to express our sincere gratitude to our instructor, **M.Sc. Nguyen Tran Thi Van**, for his invaluable guidance and professional direction throughout the development process.

---

*Ho Chi Minh City, April 2026*
