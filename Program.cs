using Al_Mohaseb_API.Common;
using Al_Mohaseb_API.Data;
using Al_Mohaseb_API.Services;
using Encryptor;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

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

    var jwtKey = builder.Configuration["Jwt_Key"]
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
        };
});

builder.Services.AddAuthorization();
//////////////////////////////////
// register services 
builder.Services.AddHttpContextAccessor();

builder.Services.AddSingleton<IPasswordHasher>(new PasswordHasher(12));

builder.Services.AddSingleton<IOtpHasher>(
    OtpHasher.FromBase64Secret(builder.Configuration["Security_OtpSecret"]!));

builder.Services.AddSwaggerGen(o => o.EnableAnnotations());

builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ServiceHandler>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<RequestService>();
builder.Services.AddScoped<ContactUsService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<CustomerService>();
/*builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();*/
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