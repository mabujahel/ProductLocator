# ──────────────────────────────────────────────────────────────
# Stage 1: Build
# ──────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy project files for layer-cached restore
COPY src/ProductLocator.Domain/ProductLocator.Domain.csproj           src/ProductLocator.Domain/
COPY src/ProductLocator.Application/ProductLocator.Application.csproj src/ProductLocator.Application/
COPY src/ProductLocator.Infrastructure/ProductLocator.Infrastructure.csproj src/ProductLocator.Infrastructure/
COPY src/ProductLocator.Web/ProductLocator.Web.csproj                 src/ProductLocator.Web/

# Restore (reference only Web — transitive projects resolved automatically)
RUN dotnet restore src/ProductLocator.Web/ProductLocator.Web.csproj

# Copy remaining source
COPY src/ src/

# Publish Release build
RUN dotnet publish src/ProductLocator.Web/ProductLocator.Web.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

# ──────────────────────────────────────────────────────────────
# Stage 2: Runtime
# ──────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS runtime
WORKDIR /app

# Persistent volume mount point for SQLite DB
RUN mkdir -p /data && chmod 777 /data

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "ProductLocator.Web.dll"]
