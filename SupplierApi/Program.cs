using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using SupplierApi.Data;
using SupplierApi.IServices;
using SupplierApi.Services;
using SupplierApi.Clients;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<SupplierDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


var jwt = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwt["SecretKey"]
    ?? throw new InvalidOperationException("JwtSettings:SecretKey is missing. Set it with dotnet user-secrets.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddScoped<IInventoryService, InventoryService>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ForwardAuthHandler>();
builder.Services.AddHttpClient<FarmerApiClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["Services:FarmerApi"]!))
    .AddHttpMessageHandler<ForwardAuthHandler>();
builder.Services.AddHttpClient<AdminApiClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["Services:AdminApi"]!))
    .AddHttpMessageHandler<ForwardAuthHandler>();
builder.Services.AddScoped<IQuotationService, QuotationService>();
builder.Services.AddScoped<IDeliveryService, DeliveryService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

builder.Services.AddCors(options =>
    options.AddPolicy("Client", policy => policy
        .WithOrigins("http://localhost:5100")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SupplierDbContext>();
    await db.Database.MigrateAsync();

    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseCors("Client");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();