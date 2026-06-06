# =============================================================================
# ETAPA 1: COMPILACIÓN (BUILD)
# =============================================================================
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS build
WORKDIR /src

# Copiamos los archivos de definición de proyectos (.csproj) para restaurar dependencias.
# Esto optimiza la caché de capas de Docker: si el código cambia pero las dependencias no, 
# Docker se salta este paso en la próxima compilación.
COPY ["src/Shortify.API/Shortify.API.csproj", "Shortify.API/"]
RUN dotnet restore "Shortify.API/Shortify.API.csproj"

# Copiamos todo el resto del código fuente
COPY src/ .

# Compilamos y publicamos el artefacto optimizado para producción.
# --no-restore evita que vuelva a buscar paquetes en internet.
WORKDIR "/src/Shortify.API"
RUN dotnet publish "Shortify.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# =============================================================================
# ETAPA 2: ENTORNO DE PRODUCCIÓN (RUNTIME)
# =============================================================================
# Usamos la imagen alpine de producción de .NET para máxima ligereza y seguridad
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS final
WORKDIR /app

# Exponemos el puerto estándar donde escuchará nuestra app dentro del contenedor
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000

# Buenas prácticas SRE/DevOps: Forzar la ejecución bajo un usuario no-root 
# nativo ($APP_UID) en las imágenes alpine de .NET para evitar escalada de privilegios.
USER $APP_UID

# Copiamos únicamente los binarios compilados limpios de la etapa anterior
COPY --from=build /app/publish .

# Punto de entrada para ejecutar el microservicio
ENTRYPOINT ["dotnet", "Shortify.API.dll"]