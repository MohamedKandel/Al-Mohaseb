using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Models;
using Al_Mohaseb_API.Services;
using Encryptor;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using Al_Mohaseb_API.Models.DTO;

var builder = WebApplication.CreateBuilder(args);
Security _security = Security.GetSecurity();

const string ConnectionString = "ConnectionStrings:DefaultConnection";

var encrypted = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");

var connectionString = _security.Decrypt(encrypted, ConnectionString);

//Console.WriteLine(OtpHasher.GenerateSecret());

void registerDbContext<T>() where T : DbContext
{
    builder.Services.AddDbContext<T>(options =>
        options.UseSqlServer(connectionString)
            );
}

// Add services to the container.
builder.Services.AddControllers();

//register DBContexts
registerDbContext<AppDBContext>();

var relativePath = builder.Configuration["Firebase:CredentialPath"]!;
var fullPath = Path.Combine(builder.Environment.ContentRootPath, relativePath);

var credential = CredentialFactory
    .FromFile<ServiceAccountCredential>(fullPath)
    .ToGoogleCredential();

FirebaseApp.Create(new AppOptions { Credential = credential });



// Configure CORS.
// NOTE: the web front end calls the API through the Vercel proxy (same-origin),
// so CORS is only needed for the Android app and for local development.
// Keep it open while you need mobile access; restrict it later if you want.
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials()
              .SetIsOriginAllowed(_ => true);
    });
});

// Swagger services (registered once)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1",
        new OpenApiInfo
        {
            Title = "Al Mohaseb API",
            Version = "v1"
        });

    options.EnableAnnotations();

    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "Enter JWT token only"
        });

    options.AddSecurityRequirement(document =>
    {
        return new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecuritySchemeReference(
                    "Bearer",
                    document
                ),
                new List<string>()
            }
        };
    });
});

// auth
builder.Services.AddAuthentication("Bearer")
.AddJwtBearer("Bearer", options =>
{
    var jwtKey = builder.Configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("JWT Key is not configured.");

    var jwtSigningKey = new SymmetricSecurityKey(
        Convert.FromBase64String(jwtKey)
    );

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = jwtSigningKey
    };

    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            var jti = ctx.Principal?.FindFirstValue(JwtRegisteredClaimNames.Jti);
            if (jti is null)
                return;

            var db = ctx.HttpContext.RequestServices.GetRequiredService<AppDBContext>();
            var revoked = await db.RevokedTokens.AsNoTracking().AnyAsync(x => x.Jti == jti);
            if (revoked)
                ctx.Fail("Token has been revoked");
        }
    };
});

builder.Services.AddAuthorization();

//////////////////////////////////
// register services
builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<IPasswordHasher>(new PasswordHasher(12));

builder.Services.AddSingleton<IOtpHasher>(
    OtpHasher.FromBase64Secret(builder.Configuration["Security:OtpSecret"]!));

builder.Services.AddSingleton<FileStorage>();

builder.Services.AddControllers(o => o.Filters.Add<ValidityFilter>());

builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CatalogNodeService>();
/*builder.Services.AddSingleton<NotificationQueue>();
builder.Services.AddHostedService<NotificationWorker>();*/
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<HeaderContentService>();
/*builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ServiceHandler>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<RequestService>();*/
builder.Services.AddScoped<ContactUsService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ClientsService>();
builder.Services.AddScoped<ValidityService>();
builder.Services.AddHostedService<RevokedTokensCleanupService>();

/*builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();*/
//////////////////////////////////

var app = builder.Build();

// Swagger available in every environment (single registration)
app.UseSwagger();
app.UseSwaggerUI();

// NOTE: app.UseHttpsRedirection() was removed on purpose.
// The host serves the API over HTTP only, and redirecting to HTTPS breaks
// requests forwarded by the Vercel proxy.

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
