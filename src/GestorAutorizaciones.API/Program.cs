using GestorAutorizaciones.API.Servicios;
using GestorAutorizaciones.Aplicacion;
using GestorAutorizaciones.Infraestructura.Extensiones;

var constructor = WebApplication.CreateBuilder(args);

constructor.Services.AgregarAplicacion();
constructor.Services.AgregarInfraestructura<ServicioAutenticacion>(constructor.Configuration);
constructor.Services.AddControllers();

var aplicacion = constructor.Build();

aplicacion.UsarInfraestructura();
aplicacion.MapControllers();

aplicacion.Run();

public partial class Program;
