using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Web.Constants;
using StudentManagement.Web.Models;

namespace StudentManagement.Tests;

public class SecurityIntegrationTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public SecurityIntegrationTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient NewClient() => _factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false
    });

    private static string ExtractToken(string html)
    {
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"");
        Assert.True(match.Success, "Anti-forgery token not found in the page.");
        return match.Groups[1].Value;
    }

    private static async Task<HttpResponseMessage> LoginAsync(HttpClient client, string email, string password)
    {
        var page = await client.GetAsync("/Account/Login");
        var token = ExtractToken(await page.Content.ReadAsStringAsync());

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = password,
            ["RememberMe"] = "false",
            ["__RequestVerificationToken"] = token
        });

        return await client.PostAsync("/Account/Login", form);
    }

    private async Task<string> CreateStaffUserAsync()
    {
        string email = $"staff-{Guid.NewGuid():N}@test.local";
        const string password = "Staff@12345";

        using var scope = _factory.Services.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var user = new ApplicationUser { UserName = email, Email = email, FullName = "Staff Tester", EmailConfirmed = true };
        Assert.True((await userManager.CreateAsync(user, password)).Succeeded);
        Assert.True((await userManager.AddToRoleAsync(user, AppRoles.Staff)).Succeeded);

        return email;
    }

    [Fact]
    public async Task Anonymous_Dashboard_RedirectsToLogin()
    {
        var response = await NewClient().GetAsync("/");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Anonymous_StudentList_RedirectsToLogin()
    {
        var response = await NewClient().GetAsync("/Student/List");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/Login", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Anonymous_PrivacyPage_IsAccessible_AndHasSecurityHeaders()
    {
        var response = await NewClient().GetAsync("/Home/Privacy");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
    }

    [Fact]
    public async Task Login_WrongPassword_ShowsError()
    {
        var response = await LoginAsync(NewClient(), CustomWebApplicationFactory.AdminEmail, "Wrong@Password1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Invalid email or password", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Login_Admin_CanOpenProtectedPages()
    {
        var client = NewClient();

        var login = await LoginAsync(client, CustomWebApplicationFactory.AdminEmail, CustomWebApplicationFactory.AdminPassword);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Student/List")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Course")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/Fee")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
    }

    [Fact]
    public async Task Admin_MissingStudent_Returns404()
    {
        var client = NewClient();
        await LoginAsync(client, CustomWebApplicationFactory.AdminEmail, CustomWebApplicationFactory.AdminPassword);

        var response = await client.GetAsync("/Student/Details/9999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Staff_CannotOpenDeletePage()
    {
        string email = await CreateStaffUserAsync();
        var client = NewClient();
        await LoginAsync(client, email, "Staff@12345");

        var response = await client.GetAsync("/Student/Delete/1");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/AccessDenied", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Staff_CannotOpenCreateUserPage()
    {
        string email = await CreateStaffUserAsync();
        var client = NewClient();
        await LoginAsync(client, email, "Staff@12345");

        var response = await client.GetAsync("/Account/Register");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Account/AccessDenied", response.Headers.Location!.ToString());
    }

    [Fact]
    public async Task Post_WithoutAntiForgeryToken_IsRejected()
    {
        var client = NewClient();
        await LoginAsync(client, CustomWebApplicationFactory.AdminEmail, CustomWebApplicationFactory.AdminPassword);

        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Name"] = "No Token",
            ["Age"] = "20",
            ["Email"] = "notoken@example.com",
            ["CourseId"] = "1"
        });

        var response = await client.PostAsync("/Student/Create", form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}