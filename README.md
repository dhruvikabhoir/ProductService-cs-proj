# 🛒 ProductService: Custom ADO.NET Data Service

A simple ASP.NET Web API that manages products and orders using **ADO.NET** and **SQL Server**, with **in-memory caching** and a **transaction** demo.

---

## ✨ Features

| Feature | How it is done |
|---|---|
| CRUD on products | `SqlConnection` + `SqlCommand` with parameterized queries |
| Read-heavy data | `SqlDataAdapter` + `DataSet` (disconnected) |
| Place order | `SqlTransaction` with Commit / Rollback |
| Caching | `IMemoryCache`, expiry set in `appsettings.json` |
| Output | All endpoints return JSON |

---

## 🧰 Tech Stack

C# · ASP.NET Web API (.NET) · ADO.NET · SQL Server Express

---

## 📁 Project Structure

```
ProductService/
├── Controllers/ProductsController.cs   -> API endpoints
├── Models/Product.cs, Order.cs         -> data classes
├── Data/ProductRepository.cs           -> all database code
├── appsettings.json                    -> connection string + cache time
├── Program.cs                          -> service setup
└── setup.sql                           -> creates database and tables
```

---

## 🚀 How to Run

**1. Set up the database**
Run `setup.sql` in SQL Server. It creates `ProductDb`, the `Products` and `Orders` tables, and 3 sample products.

**2. Set the connection string**
Open `appsettings.json` and put your own SQL Server instance name:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS01;Database=ProductDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

**3. Set the cache time (optional)**
```json
"Cache": { "ExpiryMinutes": 5 }
```

**4. Install the package and run**
```
dotnet add package Microsoft.Data.SqlClient
dotnet run
```
Note the port printed in the terminal (for example `http://localhost:5145`).

---

## 🔌 API Endpoints

| Method | URL | Description | Body |
|---|---|---|---|
| GET | `/api/products` | All products (cached) | none |
| GET | `/api/products/{id}` | One product (404 if missing) | none |
| POST | `/api/products` | Add a product | `{"name":"Headphones","price":1499,"stock":15}` |
| POST | `/api/products/order` | Place an order (transaction) | `{"productId":1,"qty":5}` |

---

## 🧪 Quick Test (PowerShell)

```powershell
# successful order: stock goes down by 5
Invoke-RestMethod -Method Post -Uri http://localhost:5145/api/products/order -ContentType "application/json" -Body '{"productId":1,"qty":5}'

# failed order: not enough stock -> 400, nothing saved (rollback)
Invoke-RestMethod -Method Post -Uri http://localhost:5145/api/products/order -ContentType "application/json" -Body '{"productId":1,"qty":9999}'
```

---

## 🧠 How It Works

- **Caching:** `GET /api/products` is served from memory until it expires. Adding a product or placing an order clears the cache, so data never looks stale.
- **Transaction:** `PlaceOrder` inserts into `Orders` and reduces `Stock` together. If stock is too low or an error occurs, everything is rolled back.
- **Disconnected data:** the product list is loaded with `DataSet.Fill()`, then the connection is closed.

---

## 🔧 Future Improvements

- Add validation on the models
- Add try/catch with logging
- Add PUT and DELETE endpoints (repository methods already exist)

## 📸 Screenshots

### GET /api/products (cached JSON)
![Get all products](screenshots/get-products.png)

### Successful order (transaction committed)
![Order success](screenshots/order-success.png)

### Failed order (transaction rolled back)
![Order failed](screenshots/order-failed.png)

### Orders table after both requests
![Orders table](screenshots/orders-table.png)