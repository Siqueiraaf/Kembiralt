FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY Kembiralt.Api/Kembiralt.Api.csproj Kembiralt.Api/
COPY Kembiralt.Application/Kembiralt.Application.csproj Kembiralt.Application/
COPY Kembiralt.Domain/Kembiralt.Domain.csproj Kembiralt.Domain/
COPY Kembiralt.Infrastructure/Kembiralt.Infrastructure.csproj Kembiralt.Infrastructure/
RUN dotnet restore Kembiralt.Api/Kembiralt.Api.csproj

COPY . .
RUN dotnet publish Kembiralt.Api/Kembiralt.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
RUN mkdir -p /app/data && chown app:app /app/data
USER app
ENV ASPNETCORE_URLS=http://+:5080
EXPOSE 5080
ENTRYPOINT ["dotnet", "Kembiralt.Api.dll"]
