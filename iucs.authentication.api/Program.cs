using iucs.authentication.application;
using iucs.authentication.application.Settings;
using iucs.authentication.domain;
using iucs.authentication.domain.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.Extensions.Caching.StackExchangeRedis;

var builder = WebApplication.CreateBuilder(args);

#region ApplicationUrl
// -------------------- URL & Kestrel --------------------
var Url = builder.Configuration.GetValue<string>("ApplicationUrl");

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.ConfigureEndpointDefaults(lo => lo.Protocols = HttpProtocols.Http1AndHttp2);
});
#endregion

#region Database
// -------------------- Database --------------------

var dbConnectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING");

// if (!string.IsNullOrEmpty(dbConnectionString))
// {
//     builder.Services.AddDbContext<AuthDbContext>(options =>
//         options.UseNpgsql(dbConnectionString));
// }
// else
// {
//     builder.Services.AddDbContext<AuthDbContext>(options =>
//         options.UseNpgsql(builder.Configuration.GetConnectionString("Connection")));
// }

if (!string.IsNullOrEmpty(dbConnectionString))
{
    builder.Services.AddDbContext<AuthDbContext>(options =>
        options.UseNpgsql(dbConnectionString, sqlOptions =>
            sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
}
else
{
    builder.Services.AddDbContext<AuthDbContext>(options =>
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"), sqlOptions =>
            sqlOptions.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
}

#endregion


#region Registration
// -------------------- Application & Infrastructure --------------------
builder.Services.AddDomainServices();
builder.Services.AddApplicationServices();

#endregion


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

#region JWT Token

builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT Authorization header using the Bearer scheme."
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var key = builder.Configuration.GetSection("JwtSettings:Key").Get<string>();

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(o =>
{
    o.RequireHttpsMetadata = false;
    o.SaveToken = true;
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(key)),
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero 
    };
});

#endregion

#region Cors

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader());
});

var isRedisEnabled = builder.Configuration.GetValue<bool>("IsRedis");

if (isRedisEnabled)
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = builder.Configuration.GetConnectionString("RedisConnection");
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

#endregion

builder.Services.AddHttpsRedirection(options =>
{
    options.HttpsPort = 7097;
});

var app = builder.Build();

#region Migration
// -------------------- Migration --------------------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AuthDbContext>();
    try
    {
        Console.WriteLine("Starting database migration...");
        dbContext.Database.Migrate();
        Console.WriteLine("Database migration completed.");

        Console.WriteLine("Seeding permissions...");
        await Seeder.SeedPermissionsAsync(services);
        Console.WriteLine("Permissions seeded.");

        Console.WriteLine("Seeding menus...");
        var menuSeeder = new MenuSeeder(dbContext);
        await menuSeeder.SeedAsync();
        Console.WriteLine("Menus seeded successfully.");

        // Optional: log current count in DB
        var count = await dbContext.Menus.CountAsync();
        Console.WriteLine($"Menus table now has {count} records.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Exception during migration or seeding: {ex}");
    }
}

#endregion

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

var appUrl = "http://0.0.0.0:80"; 
app.Run(appUrl);
