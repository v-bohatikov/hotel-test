FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src
COPY ["src/HotelTest.Host/HotelTest.Host.csproj", "src/HotelTest.Host/"]
COPY ["src/HotelTest.Application/HotelTest.Application.csproj", "src/HotelTest.Application/"]
COPY ["src/HotelTest.Domain/HotelTest.Domain.csproj", "src/HotelTest.Domain/"]
COPY ["src/HotelTest.Persistence/HotelTest.Persistence.csproj", "src/HotelTest.Persistence/"]
RUN dotnet restore "src/HotelTest.Host/HotelTest.Host.csproj"
COPY . .
WORKDIR "/src/src/HotelTest.Host"
RUN dotnet build "HotelTest.Host.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HotelTest.Host.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Development
ENTRYPOINT ["dotnet", "HotelTest.Host.dll"]
