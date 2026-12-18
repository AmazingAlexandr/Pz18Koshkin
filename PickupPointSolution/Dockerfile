# syntax=docker/dockerfile:1

# ---------- сборка ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY PickupPointSolution.sln ./
COPY PickupPointApp.Core/*.csproj  PickupPointApp.Core/
COPY PickupPointApp/*.csproj       PickupPointApp/
COPY PickupPointApp.Tests/*.csproj PickupPointApp.Tests/
RUN dotnet restore
COPY . .
RUN dotnet publish PickupPointApp/PickupPointApp.csproj -c Release -o /out --no-restore

# ---------- юнит-тесты + покрытие ----------
FROM build AS tests
ENTRYPOINT ["dotnet", "test", "PickupPointApp.Tests/PickupPointApp.Tests.csproj", \
            "--collect:XPlat Code Coverage", "--results-directory", "/results"]

# ---------- приложение Avalonia в виртуальном экране (доступ через браузер) ----------
FROM mcr.microsoft.com/dotnet/runtime:8.0 AS app
RUN apt-get update && apt-get install -y --no-install-recommends \
      xvfb x11vnc openbox novnc websockify procps \
      fonts-dejavu-core libfontconfig1 libice6 libsm6 libx11-6 libxext6 \
      libxrandr2 libxi6 libxcursor1 libgl1 \
    && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /out .
COPY docker/start.sh /start.sh
RUN sed -i 's/\r$//' /start.sh && chmod +x /start.sh
EXPOSE 6080
ENTRYPOINT ["/start.sh"]
