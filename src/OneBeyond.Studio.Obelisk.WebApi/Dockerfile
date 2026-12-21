FROM mcr.microsoft.com/dotnet/aspnet:11.0
EXPOSE 80
EXPOSE 443
WORKDIR /app
COPY publish .
ENTRYPOINT ["dotnet", "OneBeyond.Studio.Obelisk.WebApi.dll"]
