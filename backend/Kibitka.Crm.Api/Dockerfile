FROM bitnami/dotnet-sdk:latest AS build
WORKDIR /src

COPY backend/Kibitka.Crm.Domain/Kibitka.Crm.Domain.csproj Kibitka.Crm.Domain/
COPY backend/Kibitka.Crm.Application/Kibitka.Crm.Application.csproj Kibitka.Crm.Application/
COPY backend/Kibitka.Crm.Infrastructure/Kibitka.Crm.Infrastructure.csproj Kibitka.Crm.Infrastructure/
COPY backend/Kibitka.Crm.Api/Kibitka.Crm.Api.csproj Kibitka.Crm.Api/

RUN dotnet restore Kibitka.Crm.Api/Kibitka.Crm.Api.csproj

COPY backend/ ./
RUN dotnet publish Kibitka.Crm.Api/Kibitka.Crm.Api.csproj -c Release -o /app/publish

FROM bitnami/dotnet-sdk:latest AS runtime
WORKDIR /app

COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Kibitka.Crm.Api.dll"]
