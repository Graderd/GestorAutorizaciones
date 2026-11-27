namespace GestorAutorizaciones.Aplicacion.Interfaces.Servicios.Compartido;

public interface IServicioCifrado
{
    bool Disponible { get; }

    string Cifrar(string texto);

    string Descifrar(string cifrado);
}
