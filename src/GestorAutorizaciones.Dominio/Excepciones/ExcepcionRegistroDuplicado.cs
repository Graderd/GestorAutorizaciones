using GestorAutorizaciones.Dominio.Constantes;

namespace GestorAutorizaciones.Dominio.Excepciones;

public class ExcepcionRegistroDuplicado(Exception? excepcionInterna = null)
    : ExcepcionConflicto(MensajesValidacion.REGISTRO_DUPLICADO, excepcionInterna);
