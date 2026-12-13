using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using ShokuPlan.Web.Components;
using ShokuPlan.Web.Data;
using ShokuPlan.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// ---- Services (dependency injection): things the app can ask for later ----
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices(); // MudBlazor's dialogs, snackbars, popovers, etc.

// Postgres via EF Core. The connection string comes from User Secrets in dev, so the password stays out of git.
builder.Services.AddDbContext<ShokuPlanDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("ShokuPlan")));

var app = builder.Build();

// ---- Middleware pipeline: what happens to every HTTP request, in order ----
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

// ---- API: everything under /api/v1 ----
var api = app.MapGroup("/api/v1");
api.MapHealthEndpoints();

// ---- Blazor UI ----
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
