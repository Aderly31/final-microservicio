# ---------- ETAPA 1: BUILD (SDK de .NET 8) ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["EcoRAEEUAC.csproj", "./"]
RUN dotnet restore "EcoRAEEUAC.csproj"
COPY . .
RUN dotnet publish "EcoRAEEUAC.csproj" -c Release -o /app/publish /p:UseAppHost=false

# ---------- ETAPA 2: RUNTIME (solo ASP.NET) ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Carpeta de archivos subidos por el módulo de Material Educativo (persistida por volumen).
# Se deja con el dueño "app" para que el proceso (sin privilegios de root) pueda escribir en ella.
RUN mkdir -p /app/wwwroot/uploads/material && chown -R app:app /app/wwwroot/uploads

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
# Ejecutar sin privilegios de root.
USER app
ENTRYPOINT ["dotnet", "EcoRAEEUAC.dll"]
