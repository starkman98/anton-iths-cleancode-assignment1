using CrmApp;
using CrmApp.Components;
using CrmApp.Pricing.Pricings;
using CrmApp.Pricings;
using CrmApp.Repositories;
using CrmApp.Services;
using System.Security.Principal;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<Store>();
builder.Services.AddSingleton<InMemoryCrmRepository>();
builder.Services.AddSingleton<ICustomerRepository>(
    sp => sp.GetRequiredService<InMemoryCrmRepository>());
builder.Services.AddSingleton<INoteRepository>(
    sp => sp.GetRequiredService<InMemoryCrmRepository>());

builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<INoteService, NoteService>();

builder.Services.AddSingleton<IPricingRule, StandardPricingRule>();
builder.Services.AddSingleton<IPricingRule, PremiumPricingRule>();
builder.Services.AddSingleton<IPricingRule, VipPricingRule>();
builder.Services.AddSingleton<Pricing>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
