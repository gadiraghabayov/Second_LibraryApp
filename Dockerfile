# Этап 1 — сборка
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем файлы проектов и восстанавливаем зависимости
COPY ["LibraryApp /LibraryApp.Api.csproj", "LibraryApp/"]
COPY ["LibraryApp.Application/LibraryApp.Application.csproj", "LibraryApp.Application/"]
COPY ["LibraryApp.Domain/LibraryApp.Domain.csproj", "LibraryApp.Domain/"]
COPY ["LibraryApp.Infrastructure/LibraryApp.Infrastructure.csproj", "LibraryApp.Infrastructure/"]

RUN dotnet restore "LibraryApp/LibraryApp.Api.csproj"

# Копируем весь исходный код
COPY . .

# Собираем и публикуем
WORKDIR "/src/LibraryApp"
RUN dotnet publish "LibraryApp.Api.csproj" -c Release -o /app/publish

# Этап 2 — запуск
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "LibraryApp.Api.dll"]