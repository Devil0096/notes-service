# 1. Берем официальный образ .NET SDK версии 10.0 для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 2. Копируем файл проекта и восстанавливаем зависимости
COPY ["NotesApi.csproj", "./"]
RUN dotnet restore "NotesApi.csproj"

# 3. Копируем весь остальной код и собираем релиз
COPY . .
RUN dotnet publish "NotesApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 4. Берем легкий образ ASP.NET для запуска (без лишних инструментов)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# 5. Настраиваем порт и запускаем приложение
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "NotesApi.dll"]