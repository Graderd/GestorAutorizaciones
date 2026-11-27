using GestorAutorizaciones.Aplicacion.DTOS.Seguridad;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.Seguridad.Autenticacion.Comandos;

public record IniciarSesionComando(string NombreUsuario, string Contrasenia) : IRequest<TokenDto>;
