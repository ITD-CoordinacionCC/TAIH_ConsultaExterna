# Solo ejecución: copia la salida de dotnet publish, la misma que publica el CD.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY publish/ConsultaExterna.Web/ ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ConsultaExterna.Web.dll"]
