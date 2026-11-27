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
    public const string AFILIADO_REQUERIDO = "El afiliado es requerido.";
    public const string PRESTADOR_REQUERIDO = "El prestador es requerido.";
    public const string INTERMEDIARIO_REQUERIDO = "El intermediario es requerido.";
    public const string SERVICIO_REQUERIDO = "El servicio es requerido.";
    public const string DETALLES_EXCEDEN_MAXIMO = "La autorizacion no puede tener mas de 50 detalles.";
    public const string SERVICIO_REPETIDO = "No se puede repetir un servicio en la misma autorizacion.";
    public const string MONTO_FUERA_DE_RANGO = "El monto reclamado debe estar entre 0.01 y 99,999,999.99.";
    public const string MONTO_MAXIMO_DOS_DECIMALES = "El monto reclamado admite como maximo 2 decimales.";
    public const string CLAVE_IDEMPOTENCIA_REQUERIDA = "La clave de idempotencia es requerida y debe ser un GUID valido.";
    public const string AFILIADO_NO_EXISTE = "El afiliado no existe o esta inactivo.";
    public const string PRESTADOR_NO_EXISTE = "El prestador no existe o esta inactivo.";
    public const string INTERMEDIARIO_NO_EXISTE = "El intermediario no existe o esta inactivo.";
    public const string SERVICIO_NO_EXISTE = "El servicio no existe o esta inactivo.";
    public const string CONTRATANTE_INACTIVO = "El contratante del afiliado esta inactivo.";
    public const string SERVICIO_NO_COMPATIBLE_CON_PRESTADOR = "El servicio no es compatible con el tipo de prestador.";
    public const string CLAVE_IDEMPOTENCIA_REUTILIZADA = "La clave de idempotencia ya se uso con una solicitud distinta.";
    public const string SIN_REGLA_DISTRIBUCION = "No existe una regla de distribucion vigente para el servicio.";
    public const string AUTORIZACION_NO_EXISTE = "La autorizacion no existe.";
    public const string AUTORIZACION_REQUERIDA = "La autorizacion es requerida.";
    public const string VERSION_REQUERIDA = "La version de la autorizacion es requerida.";
    public const string DETALLE_NULO = "Los detalles no pueden contener elementos nulos.";
    public const string MOTIVO_EXCEDE_MAXIMO = "El motivo de inactivacion admite como maximo 500 caracteres.";
    public const string CURSOR_INVALIDO = "El cursor de paginacion no es valido.";
    public const string DOCUMENTO_AFILIADO_INVALIDO = "El numero de documento del afiliado debe tener 11 digitos.";
    public const string RANGO_FECHAS_INVALIDO = "La fecha desde no puede ser mayor que la fecha hasta.";
    public const string TAMANIO_PAGINA_INVALIDO = "El tamanio de pagina debe estar entre 1 y 200.";
    public const string INDICE_PAGINA_INVALIDO = "El indice de pagina debe estar entre 1 y 100000.";
    public const string TEXTO_CATALOGO_EXCEDE_MAXIMO = "El texto de busqueda admite como maximo 100 caracteres.";
    public const string NUMERO_AUTORIZACION_EXCEDE_MAXIMO = "El numero de autorizacion admite como maximo 20 caracteres.";
    public const string NUMERO_AFILIADO_EXCEDE_MAXIMO = "El numero de afiliado admite como maximo 20 caracteres.";
    public const string IF_MATCH_INVALIDO = "El encabezado If-Match es requerido con el formato \"<version>\" o W/\"<version>\".";
    public const string SOLICITUD_MAL_FORMADA = "La solicitud contiene datos con formato invalido.";
    public const string NO_AUTENTICADO = "Debe autenticarse para acceder a este recurso.";
    public const string ACCESO_DENEGADO = "No tiene permiso para realizar esta accion.";
    public const string RECURSO_NO_ENCONTRADO = "El recurso solicitado no existe.";
}
