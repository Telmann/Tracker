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

namespace Tracker.Tests
{
    public class TrackerPostgresFixture : IAsyncLifetime
    {
        private readonly WebApplicationFactory<Program> _factory;

        public WebApplicationFactory<Program> App { get; }

        public TrackerPostgresFixture()
        {
            using var configuration = new ConfigurationManager();
            configuration.AddUserSecrets<TrackerPostgresFixture>(optional: true);
            configuration.AddEnvironmentVariables();

            var connectionString = configuration.GetConnectionString("TrackerTests")
                ?? throw new InvalidOperationException("Configure ConnectionStrings:TrackerTests.");

            if (new NpgsqlConnectionStringBuilder(connectionString).Database != "tracker_tests")
            {
                throw new InvalidOperationException("This test requires the tracker_tests database.");
            }

            _factory = new WebApplicationFactory<Program>();
            App = _factory.WithWebHostBuilder(host =>
            {
                host.UseEnvironment("Testing");
                host.UseSetting("ConnectionStrings:Tracker", connectionString);
            });
        }

        public async Task InitializeAsync()
        {
            await using var scope = App.Services.CreateAsyncScope();
            var db = scope.ServiceProvider.GetRequiredService<BooksDbContext>();
            await db.Database.MigrateAsync();
        }

        public Task DisposeAsync() => _factory.DisposeAsync().AsTask();
    }
}
