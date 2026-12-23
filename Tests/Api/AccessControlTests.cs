using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AutoTallerManager.Tests.Helpers;

namespace AutoTallerManager.Tests.Api;

public sealed class AccessControlTests(TestWebAppFactory factory) : IClassFixture<TestWebAppFactory>
{
    public static TheoryData<string> Protected => new()
    {
        "invoicedetails", "measurementunits", "partcategories", "partsuppliers", "paymentmethods",
        "payments", "purchaseorderdetails", "purchaseorders", "purchaseorderstatuses", "quotationdetails",
        "quotations", "quotationstatuses", "serviceorderparts", "servicetypes", "suppliers",
    };

    [Theory, MemberData(nameof(Protected))]
    public async Task Strangers_cannot_read(string route) =>
        Assert.Equal(HttpStatusCode.Unauthorized,
            (await factory.CreateAnonymousClient().GetAsync($"/api/{route}")).StatusCode);

    [Theory, MemberData(nameof(Protected))]
    public async Task Staff_can_read(string route) =>
        Assert.Equal(HttpStatusCode.OK,
            (await factory.CreateMechanicClient().GetAsync($"/api/{route}")).StatusCode);

    [Theory, MemberData(nameof(Protected))]
    public async Task Only_the_admin_deletes(string route) =>
        Assert.Equal(HttpStatusCode.Forbidden,
            (await factory.CreateReceptionistClient().DeleteAsync($"/api/{route}/1")).StatusCode);

    [Fact]
    public async Task Mechanics_cannot_register_payments() =>
        Assert.Equal(HttpStatusCode.Forbidden,
            (await factory.CreateMechanicClient().PostAsJsonAsync("/api/payments", new { })).StatusCode);

    [Theory]
    [InlineData("Admin")]
    [InlineData("Receptionist")]
    [InlineData(null)]
    public async Task A_stranger_who_registers_gets_no_role(string? role)
    {
        Assert.Empty(await RegisterAsync(factory.CreateAnonymousClient(), role));
    }

    [Fact]
    public async Task A_receptionist_cannot_create_admins() =>
        Assert.Empty(await RegisterAsync(factory.CreateReceptionistClient(), "Admin"));

    [Fact]
    public async Task The_admin_assigns_roles() =>
        Assert.Equal(["Mechanic"], await RegisterAsync(factory.CreateAdminClient(), "Mechanic"));

    private static async Task<string[]> RegisterAsync(HttpClient client, string? role)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new
        {
            firstName = "Ana", lastName = "Prueba", password = "Prueba123!", role,
            email = $"{Guid.NewGuid():N}@prueba.local",
        });
        Assert.True(response.IsSuccessStatusCode, await response.Content.ReadAsStringAsync());
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        return body.GetProperty("data").GetProperty("roles").EnumerateArray().Select(r => r.GetString()!).ToArray();
    }
}
