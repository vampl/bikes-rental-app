using System.Text;
using BikesRental.API.Features.Auth.Data;
using BikesRental.API.Features.Auth.Endpoints;
using BikesRental.API.Features.Auth.Options;
using BikesRental.API.Features.Auth.Services;
using BikesRental.API.Features.Bikes.Data;
using BikesRental.API.Features.Bikes.Endpoints;
using BikesRental.API.Features.Bikes.Services;
using BikesRental.API.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString: builder.Configuration.GetConnectionString("Default")!));
builder.Services.AddScoped<IBikesRepository, BikesRepository>();
builder.Services.AddScoped<IUsersRepository,  UsersRepository>();

builder.Services.AddScoped<IBikesService, BikesService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddTransient<IPasswordHasher, PasswordHasher>();
builder.Services.AddTransient<IJwtProvider, JwtProvider>();

builder.Services.AddAuthentication()
    .AddJwtBearer(
        options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                IssuerSigningKey =
                    new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]!)),
                ValidateIssuer = false,
                ValidateAudience = false,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero
            };
        });
builder.Services.AddAuthorization();

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("JWT"));

builder.Services.AddOpenApi();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapBikesEndpoint();

app.MapAuthEndpoints();

app.Run();