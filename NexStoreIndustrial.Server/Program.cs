using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using NexStoreIndustrial.Core.Services;
using NexStoreIndustrial.Infrastructure.Services;
using NexStoreIndustrial.Infrastructure.Data;
using NexStoreIndustrial.Services;
using NexStoreIndustrial.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();
builder.Services.AddControllers();

// Register HTTP client
builder.Services.AddHttpClient();

// Register custom services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<GeminiService>();
builder.Services.AddScoped<AuthenticationService>();

// Initialize database
AppDbContext.InitDatabase();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.MapRazorPages();
app.MapBlazorHub();
app.MapControllers();
app.MapFallbackToPage("/_Host");

app.Run();
