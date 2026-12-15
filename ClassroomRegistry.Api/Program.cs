using ClassroomRegistry.Front;
using ClassroomRegistry.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var address = builder.Configuration["Registry:Url"] ?? "http://127.0.0.1:5187";
var database = builder.Configuration["Registry:Database"] ?? "registry.db";
builder.WebHost.UseUrls(address);
builder.WebHost.UseStaticWebAssets();

builder.Services.AddControllers(options => options.Filters.Add<RegistryErrorFilter>());
builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddHttpClient("Registry", options => options.BaseAddress = new Uri(address));
builder.Services.AddDbContext<RegistryContext>(options =>
{
    var connection = new SqliteConnection(new SqliteConnectionStringBuilder
    {
        DataSource = Path.GetFullPath(database, builder.Environment.ContentRootPath),
        ForeignKeys = true,
        DefaultTimeout = 15
    }.ToString());
    connection.CreateCollation("ORDINAL_CI", StringComparer.OrdinalIgnoreCase.Compare);
    options.UseSqlite(connection, contextOwnsConnection: true);
});
builder.Services.AddScoped<RegistryRepository>();

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RegistryContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
await app.RunAsync();


