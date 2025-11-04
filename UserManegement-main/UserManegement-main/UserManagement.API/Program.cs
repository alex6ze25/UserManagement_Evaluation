using Microsoft.EntityFrameworkCore;
using UserManagement.Business.Services;
using UserManagement.Core.Interfaces;
using UserManagement.Core.Interfaces.Repositories;
using UserManagement.Core.Interfaces.Services;
using UserManagement.Core.Mappings;
using UserManagement.Data.Context;
using UserManagement.Data.Repositories;
using UserManagement.Data.UnitOfWork;

var builder = WebApplication.CreateBuilder(args);

// Configuration de la base de données
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("UserManagement.API")));

// Injection des dépendances - Repositories
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IAuditLogRepository, AuditLogRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICategorieRepository, CategorieRepository>();

// Injection des dépendances - Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategorieService, CategorieService>();


// Configuration AutoMapper
builder.Services.AddAutoMapper(
    typeof(Program).Assembly,
    typeof(UserMappingProfile).Assembly,
    typeof(RoleMappingProfile).Assembly,
    typeof(CategorieMappingProfile).Assembly  // ← ajouter ici
);


// Configuration des Controllers
builder.Services.AddControllers();

// Configuration Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "UserManagement API",
        Version = "v1",
        Description = "API pour la gestion des utilisateurs"
    });
});

// CORS (permettre toutes les origines en développement)
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy
            .WithOrigins("http://localhost:3000") // port de ton app React
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// Health Checks simple (sans dépendance EntityFrameworkCore)
builder.Services.AddHealthChecks();

var app = builder.Build();

// Configuration du pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    
}
app.UseCors("DevelopmentPolicy");
//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// Health check simple
app.MapHealthChecks("/health");

app.Run();