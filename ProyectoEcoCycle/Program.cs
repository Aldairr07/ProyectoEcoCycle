using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ProyectoEcoCycle.Components;
using ProyectoEcoCycle.Components.Data;
using ProyectoEcoCycle.Contracts.Repositories;
using ProyectoEcoCycle.Contracts.Services;
using ProyectoEcoCycle.Models;
using ProyectoEcoCycle.Repositories;
using ProyectoEcoCycle.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

builder.Services.AddDbContextFactory<EcocycleDBContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
        .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
});



// Servicios de usuario, registro, login y sesión simple para Blazor Server.
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IUsuarioDataService, UsuarioDataService>();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<AuthSessionService>();

// Servicios funcionales de EcoCycle.
builder.Services.AddScoped<IEmpresaRecolectoraRepository, EmpresaRecolectoraRepository>();
builder.Services.AddScoped<IEmpresaRecolectoraDataService, EmpresaRecolectoraDataService>();
builder.Services.AddScoped<IPuntoRecoleccionRepository, PuntoRecoleccionRepository>();
builder.Services.AddScoped<IPuntoRecoleccionDataService, PuntoRecoleccionDataService>();
builder.Services.AddScoped<IRecompensaRepository, RecompensaRepository>();
builder.Services.AddScoped<IRecompensaDataService, RecompensaDataService>();
builder.Services.AddScoped<IUsuarioRecompensaRepository, UsuarioRecompensaRepository>();
builder.Services.AddScoped<IUsuarioRecompensaDataService, UsuarioRecompensaDataService>();
builder.Services.AddScoped<IMaterialReciclableRepository, MaterialReciclableRepository>();
builder.Services.AddScoped<IMaterialReciclableDataService, MaterialReciclableDataService>();
builder.Services.AddScoped<IEntregaRepository, EntregaRepository>();
builder.Services.AddScoped<IEntregaDataService, EntregaDataService>();
builder.Services.AddScoped<ISolicitudRecogidaRepository, SolicitudRecogidaRepository>();
builder.Services.AddScoped<ISolicitudRecogidaDataService, SolicitudRecogidaDataService>();
builder.Services.AddScoped<INotificacionRepository, NotificacionRepository>();
builder.Services.AddScoped<INotificacionDataService, NotificacionDataService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ITarifaMaterialRepository, TarifaMaterialRepository>();
builder.Services.AddScoped<ITarifaMaterialDataService, TarifaMaterialDataService>();


var app = builder.Build();

await AdminSeedService.CrearAdministradorInicialAsync(app.Services);

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();
