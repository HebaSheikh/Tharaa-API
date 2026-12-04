# Tharaa-API

An e-commerce Web API written in C# with a Clean Architecture layout (ASP.NET Core, EF Core with SQL Server, Swagger, JWT mentioned in the auth service).

## Status: source files only, not runnable as published

This repository holds the source files of the API. It has **not been built or run**, and as published it cannot be built: it has no `.csproj` or `.sln` file, and the database context classes the code refers to (`TharaaDbContext`, `ApplicationDbContext`) are not included. No migrations, tests or configuration files are included either. Treat it as a code sample, not a working project.

For a complete, tested, running example, see [ecommerce-api](https://github.com/HebaSheikh/ecommerce-api) (.NET 8, EF Core migrations, JWT with refresh tokens, 25 passing tests, CI, React storefront and admin dashboard).

## What is in the code

| Layer | Folder | Contents |
| --- | --- | --- |
| API | `Controllers/` | Auth, Cart, Categories, Order, Payment, Products, Profile controllers |
| Application | `Tharaa.application/` | DTOs and service interfaces |
| Domain | `Tharaa.domain/` | Category, Order, Products, User entities |
| Infrastructure | `Tharaa.Infrastructure/Services/` | Service implementations (auth, cart, category, order, payment, product, profile) |

A static frontend written for this API is in [Tharaa-Commerce-Frontend](https://github.com/HebaSheikh/Tharaa-Commerce-Frontend).

## License

See [LICENSE](LICENSE).
