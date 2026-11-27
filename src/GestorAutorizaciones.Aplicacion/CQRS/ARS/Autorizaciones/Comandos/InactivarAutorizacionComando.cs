using GestorAutorizaciones.Aplicacion.Comportamientos;
using GestorAutorizaciones.Aplicacion.DTOS.ARS.Autorizaciones;
using MediatR;

namespace GestorAutorizaciones.Aplicacion.CQRS.ARS.Autorizaciones.Comandos;

public record InactivarAutorizacionComando(Guid Id, string Motivo, byte[] VersionFila) : IRequest<AutorizacionDto>, IComandoTransaccional;
