using Microsoft.EntityFrameworkCore;
using SoloSelfTracking.Components;
using SoloSelfTracking.Data;
using SoloSelfTracking.Interfaces;
using SoloSelfTracking.Repositories;
using SoloSelfTracking.Services;
using SoloSelfTracking.Utilities;
using SoloSelfTracking.Utilities.API;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSignalR(options =>
{
    options.MaximumReceiveMessageSize = 30 * 1024 * 1024;
});

var dataDirectory = Path.Combine(
    Environment.GetFolderPath(
        Environment.SpecialFolder.LocalApplicationData),
    "SoloSelfTracking");

Directory.CreateDirectory(dataDirectory);

var databasePath = Path.Combine(dataDirectory, builder.Configuration.GetValue<string>("Database"));

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite($"Data Source={databasePath}"));

builder.Services.AddScoped<KillRecordRepository>();
builder.Services.AddScoped<SimulacrumRecordRepository>();
builder.Services.AddScoped<IncursionRecordRepository>();
builder.Services.AddScoped<SettingsRepository>();
builder.Services.AddScoped<FateRecordRepository>();
builder.Services.AddScoped<RegexRecordRepository>();
builder.Services.AddScoped<LadderRepository>();
builder.Services.AddScoped<LinkRecordRepository>();
builder.Services.AddScoped<ShippingRecordRepository>();

builder.Services.AddScoped<TriggerService>();
builder.Services.AddSingleton<IInventoryItemRecognitionService, InventoryItemRecognitionService>();
builder.Services.AddScoped<IInventoryScanningService, InventoryScanningService>();

var UserAgent = "SoloSelfTracking/beta-0.7.0";

builder.Services.AddHttpClient<PoELadderApiAdapter>(client =>
{
    client.BaseAddress = new Uri("https://poeladder.com/");

    client.Timeout = TimeSpan.FromSeconds(30);

    client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
});

builder.Services.AddHttpClient<OpenGraphPreviewService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(15);

    client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
});


builder.Services.AddHostedService<PoELadderUpdateService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();


// Database
using var scope = app.Services.CreateScope();

var factory = scope.ServiceProvider
    .GetRequiredService<IDbContextFactory<AppDbContext>>();

await using var db = await factory.CreateDbContextAsync();
await db.Database.MigrateAsync();

if (app.Environment.IsDevelopment())
{
    app.Run();
}
else
{
    app.Run(string.Format("http://localhost:{0}", builder.Configuration.GetValue<string>("ServerPort")));
}