using LoanManagement.Application.Mappings;
using LoanManagement.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var constructor = WebApplication.CreateBuilder(args);

constructor.Services.AddControllers();
constructor.Services.AddEndpointsApiExplorer();
// Configurar CORS
constructor.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

constructor.Services.AddControllers();
constructor.Services.AddEndpointsApiExplorer();

// Swagger
constructor.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Sistema de Préstamos API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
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

// Infraestructura
constructor.Services.AgregarInfraestructura(constructor.Configuration);

// AutoMapper
constructor.Services.AddAutoMapper(typeof(PrestamoMapeoPerfil).Assembly);

// Casos de Uso
constructor.Services.AddScoped<LoanManagement.Application.UseCases.Loans.CrearPrestamoCasoDeUso>();
constructor.Services.AddScoped<LoanManagement.Application.UseCases.Loans.ObtenerPrestamosUsuarioCasoDeUso>();
constructor.Services.AddScoped<LoanManagement.Application.UseCases.Loans.ActualizarEstadoPrestamoCasoDeUso>();
constructor.Services.AddScoped<LoanManagement.Application.UseCases.Auth.IniciarSesionCasoDeUso>();

// JWT
constructor.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(constructor.Configuration["Jwt:Clave"]!)),
            ValidateIssuer = true,
            ValidIssuer = constructor.Configuration["Jwt:Emisor"],
            ValidateAudience = true,
            ValidAudience = constructor.Configuration["Jwt:Audiencia"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Error de autenticación: {context.Exception.Message}");
                return Task.CompletedTask;
            },
            OnTokenValidated = context =>
            {
                Console.WriteLine("Token validado correctamente");
                return Task.CompletedTask;
            }
        };
    });

constructor.Services.AddAuthorization();

var aplicacion = constructor.Build();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}
aplicacion.UseHttpsRedirection();
aplicacion.UseCors("AllowAll");
aplicacion.UseAuthentication();
aplicacion.UseAuthorization();
aplicacion.MapControllers();

using (var scope = aplicacion.Services.CreateScope())
{
    var contexto = scope.ServiceProvider.GetRequiredService<LoanManagement.Infrastructure.Data.ContextoPrestamos>();
    contexto.Database.Migrate();
    await AgregarDatosInicialesAsync(contexto);
}

aplicacion.Run();

async Task AgregarDatosInicialesAsync(LoanManagement.Infrastructure.Data.ContextoPrestamos contexto)
{
    if (!contexto.Usuarios.Any())
    {
        var hasherContrasena = new LoanManagement.Infrastructure.Services.HasherContrasena();

        var usuario = new LoanManagement.Domain.Entities.Usuario(
            "Usuario Test",           
            "usuario@test.com",       
            hasherContrasena.Hashear("123"), 
            "Usuario");               

        var administrador = new LoanManagement.Domain.Entities.Usuario(
            "Administrador Test",     
            "admin@test.com",       
            hasherContrasena.Hashear("123"), 
            "Administrador");       

        contexto.Usuarios.AddRange(usuario, administrador);
        await contexto.SaveChangesAsync();
    }
}