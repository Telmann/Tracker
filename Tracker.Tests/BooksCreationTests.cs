using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Tracker.Data;
using Tracker.Models;
using Xunit;

namespace Tracker.Tests;

public class BooksCreationTests : IClassFixture<TrackerPostgresFixture>
{
    private readonly TrackerPostgresFixture _postgres;

    public BooksCreationTests(TrackerPostgresFixture postgres)
    {
        _postgres = postgres;
    } 

    [Fact]
    public async Task PostBook_WhenLoggedIn_Returns201AndBookUrl()
    {
        var app = _postgres.App;

        using var client = app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var credentials = new
        {
            email = $"reader-{Guid.NewGuid():N}@example.test",
            password = "TrackerTest123!"
        };

        using var registration = await client.PostAsJsonAsync("/register", credentials);
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);

        using var login = await client.PostAsJsonAsync("/login", credentials);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var loginBody = await login.Content.ReadFromJsonAsync<JsonElement>();
        var token = loginBody.GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var request = new BookRequest { Title = "Дюна", Author = "Фрэнк Герберт" };
        using var created = await client.PostAsJsonAsync("/books", request);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var location = created.Headers.Location;
        Assert.NotNull(location);

        var createdBook = await created.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(createdBook);

        using var read = await client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);

        var savedBook = await read.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(savedBook);
        Assert.Equal(createdBook.Id, savedBook.Id);
        Assert.Equal(request.Title, savedBook.Title);
        Assert.Equal(request.Author, savedBook.Author);
    }


    [Fact]
    public async Task GetBooks_ReturnsOnly_CurrentUsersBooks()
    {
        var app = _postgres.App;

        using var firstClient = await CreateAuthenticatedClientAsync(app);
        using var secondClient = await CreateAuthenticatedClientAsync(app);

        using var firstPost = await firstClient.PostAsJsonAsync("/books", new BookRequest
        {
            Title = "Дюна",
            Author = "Фрэнк Герберт"
        });
        Assert.Equal(HttpStatusCode.Created, firstPost.StatusCode);

        using var secondPost = await secondClient.PostAsJsonAsync("/books", new BookRequest
        {
            Title = "Хоббит",
            Author = "Дж. Р. Р. Толкин"
        });
        Assert.Equal(HttpStatusCode.Created, secondPost.StatusCode);

        var secondBook = await secondPost.Content.ReadFromJsonAsync<BookResponse>();
        Assert.NotNull(secondBook);

        using var response = await secondClient.GetAsync("/books");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var books = await response.Content.ReadFromJsonAsync<List<BookResponse>>();
        Assert.NotNull(books);

        var onlyBook = Assert.Single(books);
        Assert.Equal(secondBook.Id, onlyBook.Id);
    }

    private static async Task<HttpClient> CreateAuthenticatedClientAsync(
    WebApplicationFactory<Program> app)
    {
        var client = app.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false
        });

        var credentials = new
        {
            email = $"reader-{Guid.NewGuid():N}@example.test",
            password = "TrackerTest123!"
        };

        using var registration = await client.PostAsJsonAsync("/register", credentials);
        Assert.Equal(HttpStatusCode.OK, registration.StatusCode);

        using var login = await client.PostAsJsonAsync("/login", credentials);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("accessToken").GetString();
        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return client;
    }
}