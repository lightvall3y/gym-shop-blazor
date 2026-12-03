# Build context: repository root.

# 1) Tailwind CSS with the standalone CLI (no Node needed)
FROM debian:bookworm-slim AS css
ARG TARGETARCH
RUN apt-get update && apt-get install -y --no-install-recommends curl ca-certificates && rm -rf /var/lib/apt/lists/*
RUN arch=$([ "$TARGETARCH" = "arm64" ] && echo arm64 || echo x64) \
 && curl -sSL -o /usr/local/bin/tailwindcss "https://github.com/tailwindlabs/tailwindcss/releases/download/v4.3.5/tailwindcss-linux-$arch" \
 && chmod +x /usr/local/bin/tailwindcss
WORKDIR /src/web/GymShop.Web
COPY web/GymShop.Web/Styles Styles
COPY web/GymShop.Web/Components Components
RUN tailwindcss -i Styles/app.css -o /out/app.css --minify

# 2) .NET publish
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY web/GymShop.Web/GymShop.Web.csproj web/GymShop.Web/
RUN dotnet restore web/GymShop.Web/GymShop.Web.csproj
COPY web/GymShop.Web web/GymShop.Web
COPY --from=css /out/app.css web/GymShop.Web/wwwroot/app.css
RUN dotnet publish web/GymShop.Web/GymShop.Web.csproj -c Release -o /app

# 3) Runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "GymShop.Web.dll"]
