FROM mcr.microsoft.com/dotnet/sdk:10.0 AS construccion
WORKDIR /fuente
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/GestorAutorizaciones.Dominio/*.csproj src/GestorAutorizaciones.Dominio/
COPY src/GestorAutorizaciones.Aplicacion/*.csproj src/GestorAutorizaciones.Aplicacion/
COPY src/GestorAutorizaciones.Infraestructura/*.csproj src/GestorAutorizaciones.Infraestructura/
COPY src/GestorAutorizaciones.API/*.csproj src/GestorAutorizaciones.API/
RUN dotnet restore src/GestorAutorizaciones.API/GestorAutorizaciones.API.csproj
COPY src/ src/
RUN dotnet publish src/GestorAutorizaciones.API/GestorAutorizaciones.API.csproj -c Release --no-restore -o /publicacion

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=construccion /publicacion .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app
HEALTHCHECK --interval=15s --timeout=5s --start-period=30s --retries=5 \
    CMD curl -fsS http://localhost:8080/salud/vivo || exit 1
ENTRYPOINT ["dotnet", "GestorAutorizaciones.API.dll"]
