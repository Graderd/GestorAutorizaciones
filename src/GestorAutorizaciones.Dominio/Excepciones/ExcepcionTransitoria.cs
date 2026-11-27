namespace GestorAutorizaciones.Dominio.Excepciones;

public class ExcepcionTransitoria(string mensaje, Exception? excepcionInterna = null) : Exception(mensaje, excepcionInterna);
