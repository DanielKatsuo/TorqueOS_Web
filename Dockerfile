# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files first for better layer caching
COPY ["TorqueOS/TorqueOS.csproj", "TorqueOS/"]
COPY ["TorqueOS_Services/TorqueOS_Services.csproj", "TorqueOS_Services/"]
COPY ["TorqueOS_Domain/TorqueOS_Domain.csproj", "TorqueOS_Domain/"]
COPY ["TorqueOS_Infra/TorqueOS_Infra.csproj", "TorqueOS_Infra/"]

RUN dotnet restore "TorqueOS/TorqueOS.csproj"

# Copy remaining source and publish
COPY . .
WORKDIR "/src/TorqueOS"
RUN dotnet publish "TorqueOS.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
USER $APP_UID

ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
EXPOSE 8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "TorqueOS.dll"]
