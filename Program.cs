using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Uttt.Micro.Service.Extenciones;

var builder = WebApplication.CreateBuilder(args);

// Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

//  para firmar y validar JWT
var claveJwt = "tu_clave_secreta_aquifhfhfhfffhf";

//  Crea la clave simétrica y le asigna un KeyId
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(claveJwt))
{
    KeyId = "default" //  Esto evita el error del 'kid'
};

// ...

//  JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey, // Aquí la clave con KeyId
            ClockSkew = TimeSpan.Zero
        };
    });

// ...



builder.Services.AddAuthorization();

//  Swagger + JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Microservicio Libro API",
        Version = "v1"
    });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Introduce tu token JWT como: *Bearer {token}*"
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
            Array.Empty<string>()
        }
    });
});

// Add services to the container.

// Obtener el secreto del archivo de configuracion
//var secretKey = builder.Configuration["ApiSettings:JwtOptions:Secret"];
//var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));

//builder.Services.AddAuthentication(JwtBarerDefaults.AuthenticationScheme)
//    .AddJwtBarer(options =>
//    {
//        options.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuer = true,
//            ValidateAudience = true,
//            ValidateLifetime = true,
//            ValidateIssuerSigningKey = true,
//            ValidIssuer = builder.Configuration["ApiSettings:JwtOptions:Issuer"],
//            ValidAudience = builder.Configuration["ApiSettings:JwtOptions:Audience"],
//            IssuerSigningKey = key
//        };
//    });

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddCustomServices(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//// Configurar AutoMapper
//builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

//// Configurar MediatR
//builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly));

// Configurar FluentValidation

// builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
// builder.Services.AddFluentValidationAutoValidation();

app.UseSwagger();
app.UseSwaggerUI();

// Habilitar CORS antes de MapControllers
app.UseCors("AllowAll");

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
