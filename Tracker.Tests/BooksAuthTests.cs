using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Tracker.Tests

{
    public class BooksAuthTests
    {
        [Fact]
        public async Task GetBooks_WithoutLogin_Returns401()
        {
            using var factory = new WebApplicationFactory<Program>();
            using var app = factory.WithWebHostBuilder(host =>
            {
                host.UseEnvironment("Testing");
                host.UseSetting("ConnectionStrings:Tracker",
                "Host=127.0.0.1;Port=1;Database=tracker_test;Username=test");
            });

            using var client = app.CreateClient(new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });


            using var response = await client.GetAsync("/books");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
