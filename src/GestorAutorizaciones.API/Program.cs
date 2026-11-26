var constructor = WebApplication.CreateBuilder(args);

constructor.Services.AddControllers();

var aplicacion = constructor.Build();

aplicacion.MapControllers();

aplicacion.Run();

public partial class Program;
