namespace GestorAutorizaciones.Dominio.Excepciones;

public class ExcepcionNoAutorizado(string mensaje, Exception? excepcionInterna = null) : Exception(mensaje, excepcionInterna);
