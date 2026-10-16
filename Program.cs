using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Services;
using Al_Mohaseb_API.Utils;
using Encryptor;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);
Utils _utils = Utils.Instance;


const string ConnectionString = "ConnectionStrings:DefaultConnection";


/*const string EmailEncryptionPurpose = "EmailService:EmailEncryptionKey";

// Encrypt a string
var key = Environment.GetEnvironmentVariable("APP_ENC_KEY")
          ?? throw new InvalidOperationException("APP_ENC_KEY is not set.");

using var cipher = Encryption.FromBase64Key(key);

Console.Write("Password: ");
var plain = "mohameddev453@gmail.com";

Console.WriteLine();
Console.WriteLine(cipher.Encrypt(plain, EmailEncryptionPurpose));*/

var encrypted = builder.Configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string is missing.");

var connectionString = _utils.Decrypt(encrypted, ConnectionString);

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

// Configure CORS for Android / mobile clients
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

// Swagger services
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


    options.AddSecurityDefinition(
        "Bearer",
        new OpenApiSecurityScheme
        {
            Name = "Authorization",

            Type = SecuritySchemeType.Http,

            Scheme = "bearer",

            BearerFormat = "JWT",

            In = ParameterLocation.Header,

            Description =
            "Enter JWT token only"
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
    ?? throw new InvalidOperationException(
        "JWT Key is not configured."
    );

    var jwtSigningKey = new SymmetricSecurityKey(
        Convert.FromBase64String(jwtKey)
    );

    options.TokenValidationParameters =
        new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer =
                builder.Configuration["Jwt:Issuer"],
            ValidAudience =
                builder.Configuration["Jwt:Audience"],

            IssuerSigningKey = jwtSigningKey
            /*IssuerSigningKey =
                new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(
                        builder.Configuration["Jwt:Key"]
                    )
                )*/
        };
});

builder.Services.AddAuthorization();
//////////////////////////////////
// register services 
builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<IPasswordHasher>(new PasswordHasher(12));

builder.Services.AddSingleton<IOtpHasher>(
    OtpHasher.FromBase64Secret(builder.Configuration["Security:OtpSecret"]!));

builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<AuthService>();
/*builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<HomeService>();
builder.Services.AddScoped<JWTService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<CourseService>();*/
//////////////////////////////////
var app = builder.Build();

// Use CORS
app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();