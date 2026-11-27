namespace GestorAutorizaciones.Dominio.Constantes;

public static class LimitesNegocio
{
    public const decimal MONTO_MINIMO = 0.01m;
    public const decimal MONTO_MAXIMO = 99_999_999.99m;
    public const int TAMANIO_PAGINA_POR_DEFECTO = 50;
    public const int TAMANIO_PAGINA_MAXIMO = 200;
    public const int MAXIMO_DETALLES = 50;
    public const int LONGITUD_MAXIMA_MOTIVO = 500;
    public const int LONGITUD_MAXIMA_CREDENCIAL = 256;
    public const int LONGITUD_MAXIMA_TEXTO_CATALOGO = 100;
    public const int INDICE_PAGINA_MAXIMO = 100_000;
}
