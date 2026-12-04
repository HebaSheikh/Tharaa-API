# Tharaa-API

An e-commerce Web API in C# with a Clean Architecture layout: ASP.NET Core controllers, an application layer (DTOs and service interfaces), a domain layer (entities), and an infrastructure layer (EF Core, service implementations). It builds, runs and is tested.

## Status: builds, runs and tested on SQLite

The repository originally held source files only. It now also has the project and solution files, the database context, configuration, EF Core migrations, a demo seed and a test suite, so it is a real, runnable project:

- `dotnet build Tharaa.sln` - 0 warnings, 0 errors.
- `dotnet test Tharaa.sln` - 10 passing tests (xUnit): auth register/login/duplicate/wrong-password, product and category CRUD, cart add/update/remove with per-user isolation, orders per user, profile storage, simulated payment, and two HTTP smoke tests (seeded products, register then login over `WebApplicationFactory`).
- GitHub Actions (`.github/workflows/ci.yml`) restores, builds and tests on every push.

What was added to the published source to make it runnable: the `.csproj`/`.sln` files, `TharaaDbContext`, the `CartItem` and `CustomerProfile` entities, the `IProfileService` interface, `appsettings.json`, EF Core migrations, the demo seeder, and the test project. Two DTO files were renamed (`Registered to.cs` -> `RegisterDto.cs`, `CustomerProfileDto.vs` -> `CustomerProfileDto.cs`). Three bugs in the published code were fixed: the cart service used the product id as the user id (items leaked between carts), the payment service kept its tokens in a scoped instance (a token could never be confirmed from another request), and `ProductsController` referenced a context class that was not in the repository (it now uses `IProductService` like the other controllers use their services).

## Run it locally

You need the .NET 8 SDK. SQLite is the default database, so nothing else to install:

```bash
dotnet run                 # Development: applies migrations and seeds demo products
```

Then open Swagger at http://localhost:5151/swagger and try `GET /api/products`, `POST /api/auth/register` and `POST /api/auth/login`.

To use SQL Server instead, set `Database:Provider` to `SqlServer` and `Database:ConnectionString` to your connection string (environment variables `Database__Provider` / `Database__ConnectionString` work too). **The SQL Server path is not tested**: migrations here were generated against SQLite, so generate SQL Server migrations with `dotnet ef migrations add InitialCreate -p Tharaa.Infrastructure -s . -o MigrationsSqlServer` before relying on it.

The JWT secret comes from configuration only: `Jwt:Secret`, `Jwt:Issuer`, `Jwt:Audience`. A dev-only value sits in `appsettings.Development.json`; set a real secret with user secrets or environment variables anywhere else.

## What is in here

| Layer | Folder | Contents |
| --- | --- | --- |
| API | `Controllers/`, `Program.cs` (project: `Tharaa.Api.csproj`) | Auth, Cart, Categories, Orders, Payment, Products, Profile controllers |
| Application | `Tharaa.application/` | DTOs and service interfaces |
| Domain | `Tharaa.domain/` | Category, Order, OrderItem, Product, User, CartItem, CustomerProfile entities |
| Infrastructure | `Tharaa.Infrastructure/` | `TharaaDbContext`, service implementations, EF Core migrations, demo seeder |
| Tests | `tests/Tharaa.Tests/` | xUnit service and HTTP smoke tests |

Endpoints: `POST /api/auth/register|login`, `GET|POST /api/products`, `GET|PUT|DELETE /api/products/{id}`, same shape for `categories`, `GET /api/cart/{userId}` + `POST /api/cart/add` + `PUT /api/cart/update` + `DELETE /api/cart/remove/{productId}/{userId}`, `GET /api/orders/user/{userId}` + `GET /api/orders/{orderId}` + `POST /api/orders`, `POST /api/payment/initiate` + `POST /api/payment/confirm/{token}`, `GET|PUT /api/profile/{userId}`.

## Honest limits

- Payments are simulated: the payment service issues and confirms in-memory tokens and never touches money.
- Profile "encryption" is Base64, not encryption. It keeps phone and address out of plain text in the database rows, nothing more. Real protection would use AES with a managed key.
- JWT bearer authentication is wired up, and tokens carry user id, email and role, but the controllers do not require authorization yet; endpoints are anonymous as published. Protecting them (for example `[Authorize]` on cart, orders and profile) is a natural next step.
- The cart and order endpoints take the user id from the request rather than from the token claim.
- SQL Server is supported by configuration but untested (see above).
- Not deployed anywhere; runs locally.

A larger, further-developed example with a storefront, admin dashboard, refresh tokens, rate limiting and stock reservations is [ecommerce-api](https://github.com/HebaSheikh/ecommerce-api). A static frontend written for this API is in [Tharaa-Commerce-Frontend](https://github.com/HebaSheikh/Tharaa-Commerce-Frontend).

## License

See [LICENSE](LICENSE).
