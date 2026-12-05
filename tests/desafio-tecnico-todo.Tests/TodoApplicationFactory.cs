using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace desafio_tecnico_todo.Tests;

public class TodoApplicationFactory : WebApplicationFactory<Program>
{
    private SqliteConnection? _connection;
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
      builder.ConfigureServices(services =>
      {
          services.RemoveAll<AppDbContext>();
          services.RemoveAll<DbContextOptions<AppDbContext>>();

          _connection = new SqliteConnection("Data Source=:memory:");
          _connection.Open();

          services.AddDbContext<AppDbContext>(options =>
          {
              options.UseSqlite(_connection);
          });
      });
      builder.ConfigureLogging(logging =>
      {
      logging.AddFilter(
          "Microsoft.EntityFrameworkCore.Database.Command",
          LogLevel.Warning
      );
      });
    }

  protected override IHost CreateHost(IHostBuilder builder)
  {
    var host = base.CreateHost(builder);

    using var scope = host.Services.CreateScope();

    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.Migrate();

    return host;
  }

   protected override void Dispose(bool disposing)
    {
      base.Dispose(disposing);

      if (disposing)
          _connection?.Dispose();
    }
}