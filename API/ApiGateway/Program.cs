using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ✅ Load Ocelot config FIRST
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// ✅ JWT Authentication (REGISTER SERVICES)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
        };
    });

// ✅ Add Authorization (important)
builder.Services.AddAuthorization();

// ✅ Add Ocelot (REGISTER HERE ONLY)
builder.Services.AddOcelot(builder.Configuration);

// 🔥 BUILD APP (AFTER ALL SERVICES)
var app = builder.Build();

// ✅ Middleware order matters
app.UseAuthentication();
app.UseAuthorization();

// ✅ Ocelot Middleware (PIPELINE)
await app.UseOcelot();

app.Run();
