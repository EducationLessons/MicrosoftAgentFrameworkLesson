# Foundry yalnızca linux/amd64 image'ları çalıştırır. Derleme, bilgisayarın kendi mimarisinde yapılır.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -r linux-musl-x64 --self-contained false -o /app

FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/aspnet:11.0-alpine
WORKDIR /app
COPY --from=build /app .
EXPOSE 8088
ENTRYPOINT ["dotnet", "L3_11_FoundryHostedAgents.HostedAgent.dll"]
