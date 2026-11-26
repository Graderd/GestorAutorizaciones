namespace GestorAutorizaciones.Dominio.Excepciones;

public class ExcepcionSistema(string mensaje, Exception? interna = null) : Exception(mensaje, interna);
