using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using OfficerApi.Data;
using Scalar.AspNetCore;
using OfficerApi.Clients;
using OfficerApi.IServices;
using OfficerApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddDbContext<OfficerDbContext>(options =>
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
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ForwardAuthHandler>();
builder.Services.AddHttpClient<FarmerApiClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:FarmerApi"]!);

    var internalKey = builder.Configuration["Services:OfficerInternalKey"]
        ?? throw new InvalidOperationException(
            "Officer internal key is missing.");

    client.DefaultRequestHeaders.Add(
        "X-Officer-Service-Key", internalKey);

}).AddHttpMessageHandler<ForwardAuthHandler>();
builder.Services.AddHttpClient<SupplierApiClient>(client =>
        client.BaseAddress = new Uri(builder.Configuration["Services:SupplierApi"]!))
    .AddHttpMessageHandler<ForwardAuthHandler>();
builder.Services.AddScoped<IVerificationService, VerificationService>();
builder.Services.AddScoped<IRecommendationService, RecommendationService>();
builder.Services.AddScoped<IComplianceService, ComplianceService>();

builder.Services.AddCors(options =>
    options.AddPolicy("Client", policy => policy
        .WithOrigins("http://localhost:5100")
        .AllowAnyHeader()
        .AllowAnyMethod()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
app.UseCors("Client");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();