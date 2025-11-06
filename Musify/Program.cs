using Application.Contracts;
using Application.Interfaces;
using Application.UseCases;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Musify.Helpers;
using Musify.Options;
using Musify.Validations;
using System.Text;
using Microsoft.AspNetCore.Diagnostics;
using Azure.Storage.Blobs;
using Azure.Identity;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile($"appsettings-development.json", optional: true);

var keyVaultUrl = builder.Configuration["AzureKeyVaultUrl"];
if (!string.IsNullOrEmpty(keyVaultUrl))
{
    if (builder.Environment.IsDevelopment())
    {
        try
        {
            var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
            {
                ExcludeEnvironmentCredential = true,
                ExcludeManagedIdentityCredential = true,
                ExcludeAzureCliCredential = false,
                ExcludeVisualStudioCredential = false,
                ExcludeVisualStudioCodeCredential = true,
                ExcludeAzurePowerShellCredential = true,
                ExcludeAzureDeveloperCliCredential = true
            });

            builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUrl), credential);
            Console.WriteLine("Successfully connected to Azure Key Vault (Development)");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Warning: Could not connect to Key Vault: {ex.Message}");
            Console.WriteLine("Falling back to local configuration (appsettings.Development.json)");
        }
    }
    else
    {
        var credential = new DefaultAzureCredential();
        builder.Configuration.AddAzureKeyVault(new Uri(keyVaultUrl), credential);
        Console.WriteLine("Connected to Azure Key Vault using Managed Identity");
    }
}

builder.Services.Configure<DbSettings>(builder.Configuration.GetSection(ConfigurationKeys.ConnectionString));
builder.Services.Configure<GoogleAuthOptions>(builder.Configuration.GetSection("GoogleAuth"));
builder.Services.Configure<CorsSettings>(builder.Configuration.GetSection(ConfigurationKeys.Cors));
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(ConfigurationKeys.Jwt));

var connectionString = builder.Configuration["ConnectionStrings--DefaultConnection"]
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("Database connection string not found in configuration");
}

builder.Services.AddDbContext<MusifyDbContext>(options =>
    options.UseSqlServer(
        connectionString,
        sqlOptions => {
            sqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: new int[] { 2, 20, 64, 233, 10053, 10054, 10060, 40197, 40501, 40613 }
            );
            sqlOptions.CommandTimeout(60);
        }
    )
);

builder.Services.AddControllers();

var corsSettings = builder.Configuration
    .GetSection(ConfigurationKeys.Cors)
    .Get<CorsSettings>() ?? new CorsSettings { AllowedOrigins = Array.Empty<string>() };

builder.Services.AddCors(options =>
{
    options.AddPolicy(ConfigurationKeys.Frontend, policy =>
    {
        policy
            .SetIsOriginAllowed(origin =>
            {
                if (origin.StartsWith("http://localhost"))
                    return true;

                if (origin.EndsWith(".azurewebsites.net"))
                    return true;

                return corsSettings.AllowedOrigins?.Contains(origin) ?? false;
            })
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Musify API", Version = "v1" });

    c.AddSecurityDefinition(ConfigurationKeys.SwaggerBearerSchemeId, new OpenApiSecurityScheme
    {
        Name = ConfigurationKeys.BearerName,
        Type = SecuritySchemeType.ApiKey,
        Scheme = ConfigurationKeys.SwaggerBearerSchemeId,
        BearerFormat = ConfigurationKeys.BearerFormat,
        In = ParameterLocation.Header,
        Description = ConfigurationKeys.BearerDescription
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = ConfigurationKeys.SwaggerBearerSchemeId
                }
            },
            Array.Empty<string>()
        }
    });
});

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IArtistRepository, ArtistRepository>();
builder.Services.AddScoped<IArtistService, ArtistService>();

builder.Services.AddScoped<IPlaylistRepository, PlaylistRepository>();
builder.Services.AddScoped<IPlaylistService, PlaylistService>();

builder.Services.AddScoped<IAlbumRepository, AlbumRepository>();
builder.Services.AddScoped<IAlbumService, AlbumService>();

builder.Services.AddScoped<ISongRepository, SongRepository>();
builder.Services.AddScoped<ISongService, SongService>();

builder.Services.AddScoped<IAccessibilityRepository, AccessibilityRepository>();
builder.Services.AddScoped<IAccessibilityService, AccessibilityService>();

builder.Services.AddScoped<AlbumControllerValidator>();

builder.Services.AddSingleton(x =>
{
    var blobSasUrl = builder.Configuration["Blob-SAS-token"]
        ?? builder.Configuration["Blob_SAS_token"];

    if (string.IsNullOrEmpty(blobSasUrl))
    {
        throw new InvalidOperationException(
            "Blob SAS token not found in configuration. " +
            "Ensure 'Blob-SAS-token' (Key Vault) or 'Blob_SAS_token' (local) is configured."
        );
    }

    return new BlobServiceClient(new Uri(blobSasUrl));
});

// JWT Token Generator
builder.Services.AddScoped<JwtTokenGenerator>();

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    var jwtOptions = builder.Configuration.GetSection(ConfigurationKeys.Jwt).Get<JwtOptions>();

    if (jwtOptions == null || string.IsNullOrEmpty(jwtOptions.Key))
    {
        throw new InvalidOperationException(
            "JWT configuration is missing or invalid. " +
            "Ensure 'Jwt--Key' is configured in Key Vault or appsettings."
        );
    }

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtOptions.Issuer,
        ValidAudience = jwtOptions.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtOptions.Key)),
        ClockSkew = TimeSpan.Zero
    };
});

// Exception Handling
builder.Services.AddSingleton<IExceptionHandler, GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure HTTP Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(ConfigurationKeys.Frontend);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();