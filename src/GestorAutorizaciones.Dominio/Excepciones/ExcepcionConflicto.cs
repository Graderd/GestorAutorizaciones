namespace GestorAutorizaciones.Dominio.Excepciones;

public class ExcepcionConflicto(string mensaje, Exception? excepcionInterna = null) : Exception(mensaje, excepcionInterna);
