namespace GestorAutorizaciones.Dominio.Constantes;

public static class MensajesValidacion
{
    public const string AUTORIZACION_SIN_DETALLES = "La autorizacion debe tener al menos un detalle.";
    public const string AUTORIZACION_YA_INACTIVA = "La autorizacion ya esta inactiva.";
    public const string AUTORIZACION_INACTIVA_NO_EDITABLE = "Una autorizacion inactiva no se puede editar.";
    public const string MOTIVO_INACTIVACION_REQUERIDO = "El motivo de inactivacion es requerido.";
    public const string MONTO_NEGATIVO = "El monto no puede ser negativo.";
    public const string AUTORIZACION_MODIFICADA_POR_OTRO = "La autorizacion fue modificada por otro usuario. Recargue e intente de nuevo.";
    public const string REGISTRO_DUPLICADO = "Ya existe un registro con los mismos datos.";
    public const string ERROR_INESPERADO = "Ocurrio un error inesperado.";
}
