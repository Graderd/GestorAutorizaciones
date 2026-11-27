FROM mcr.microsoft.com/dotnet/sdk:10.0 AS construccion
WORKDIR /fuente
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/GestorAutorizaciones.Dominio/*.csproj src/GestorAutorizaciones.Dominio/
COPY src/GestorAutorizaciones.Aplicacion/*.csproj src/GestorAutorizaciones.Aplicacion/
COPY src/GestorAutorizaciones.Infraestructura/*.csproj src/GestorAutorizaciones.Infraestructura/
COPY src/GestorAutorizaciones.Seeders/*.csproj src/GestorAutorizaciones.Seeders/
RUN dotnet restore src/GestorAutorizaciones.Seeders/GestorAutorizaciones.Seeders.csproj
COPY src/ src/
RUN dotnet publish src/GestorAutorizaciones.Seeders/GestorAutorizaciones.Seeders.csproj -c Release --no-restore -o /publicacion

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=construccion /publicacion .
USER app
ENTRYPOINT ["dotnet", "GestorAutorizaciones.Seeders.dll"]
CMD ["ejecutar"]
