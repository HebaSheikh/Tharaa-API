using Tharaa.Application.DTOs;
using Tharaa.Domain.Entities;
using Xunit;

public class ServiceTests
{
    [Fact]
    public async Task Register_then_login_returns_a_jwt()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var auth = new AuthService(db, TestDb.JwtConfig());

        var token = await auth.RegisterAsync(new RegisterDto { Username = "sara", Email = "sara@test.dev", Password = "Passw0rd!" });
        Assert.False(string.IsNullOrWhiteSpace(token));

        var login = await auth.LoginAsync(new LoginDto { Email = "sara@test.dev", Password = "Passw0rd!" });
        Assert.False(string.IsNullOrWhiteSpace(login));
    }

    [Fact]
    public async Task Register_twice_with_the_same_email_fails()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var auth = new AuthService(db, TestDb.JwtConfig());
        await auth.RegisterAsync(new RegisterDto { Username = "sara", Email = "sara@test.dev", Password = "Passw0rd!" });
        await Assert.ThrowsAsync<Exception>(() => auth.RegisterAsync(new RegisterDto { Username = "sara2", Email = "sara@test.dev", Password = "Passw0rd!" }));
    }

    [Fact]
    public async Task Login_with_a_wrong_password_fails()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var auth = new AuthService(db, TestDb.JwtConfig());
        await auth.RegisterAsync(new RegisterDto { Username = "sara", Email = "sara@test.dev", Password = "Passw0rd!" });
        await Assert.ThrowsAsync<Exception>(() => auth.LoginAsync(new LoginDto { Email = "sara@test.dev", Password = "wrong" }));
    }

    [Fact]
    public async Task Products_and_categories_crud()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var categories = new CategoryService(db);
        var products = new ProductService(db);

        var dto = new CategoryDto { Name = "Electronics", Description = "Devices" };
        await categories.CreateAsync(dto);
        var category = Assert.Single(await categories.GetAllAsync());

        await products.CreateAsync(new ProductDto { Name = "Mouse", Description = "Optical", Price = 9.99m, Stock = 5, CategoryId = category.Id });
        var product = Assert.Single(await products.GetAllAsync());
        Assert.Equal("Mouse", product.Name);
        Assert.Equal(9.99m, product.Price);

        product.Price = 7.5m;
        await products.UpdateAsync(product);
        Assert.Equal(7.5m, (await products.GetByIdAsync(product.Id)).Price);

        await products.DeleteAsync(product.Id);
        Assert.Empty(await products.GetAllAsync());
    }

    [Fact]
    public async Task Cart_add_update_remove_uses_the_user_id()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var cart = new CartService(db);
        var userId = Guid.NewGuid();
        var otherUser = Guid.NewGuid();
        var productId = Guid.NewGuid();

        await cart.AddItemAsync(new CartItemDto { UserId = userId, ProductId = productId, Quantity = 2 });
        var mine = await cart.GetCartAsync(userId);
        Assert.Single(mine.Items);
        Assert.Equal(2, mine.Items[0].Quantity);

        // The item must belong to its user, not leak into another user's cart.
        Assert.Empty((await cart.GetCartAsync(otherUser)).Items);

        await cart.UpdateItemAsync(new CartItemDto { UserId = userId, ProductId = productId, Quantity = 5 });
        Assert.Equal(5, (await cart.GetCartAsync(userId)).Items[0].Quantity);

        await cart.RemoveItemAsync(productId, userId);
        Assert.Empty((await cart.GetCartAsync(userId)).Items);
    }

    [Fact]
    public async Task Orders_are_created_and_listed_per_user()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var orders = new OrderService(db);
        var userId = Guid.NewGuid();

        await orders.CreateOrderAsync(new OrderDto
        {
            CustomerId = userId,
            TotalAmount = 20m,
            Items = new List<OrderItemDto> { new() { ProductId = Guid.NewGuid(), Quantity = 1, UnitPrice = 20m } }
        });

        var list = Assert.Single(await orders.GetUserOrdersAsync(userId));
        Assert.Equal(20m, list.TotalAmount);
        Assert.Single(list.Items);

        var details = await orders.GetOrderDetailsAsync(list.Id);
        Assert.Equal(20m, details.Items[0].UnitPrice);

        Assert.Empty(await orders.GetUserOrdersAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task Profile_round_trips_and_stores_no_plain_text()
    {
        var (db, keepAlive) = TestDb.Create();
        using var _1 = db; using var _2 = keepAlive;
        var profiles = new ProfileService(db);
        var userId = Guid.NewGuid();

        await profiles.UpdateProfileAsync(new CustomerProfileDto { UserId = userId, FullName = "Sara Ali", PhoneNumber = "0100", Address = "Cairo" });
        var loaded = await profiles.GetProfileAsync(userId);
        Assert.Equal("Sara Ali", loaded.FullName);
        Assert.Equal("Cairo", loaded.Address);

        var stored = db.CustomerProfiles.Single();
        Assert.DoesNotContain("Cairo", stored.AddressEncrypted);
        Assert.DoesNotContain("0100", stored.PhoneNumberEncrypted);
    }

    [Fact]
    public async Task Simulated_payment_token_can_be_confirmed_once_created()
    {
        var payments = new PaymentService();
        var token = await payments.InitiatePaymentAsync(Guid.NewGuid(), 10m);
        Assert.True(await payments.ConfirmPaymentAsync(token));
        Assert.False(await payments.ConfirmPaymentAsync("no-such-token"));
    }
}
