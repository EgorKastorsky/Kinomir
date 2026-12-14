# КиноМир — бронирование билетов в кинотеатр.Веб-приложение на C#, ASP.NET Core Web API, Blazor и SQLite.
## Запуск
1. Установите [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Дважды щёлкните `Start.bat`
3. После запуска API и интерфейса браузер откроет http://localhost:5081. Оставьте два окна терминала открытыми.
4. Для остановки закройте оба окна консоли
## Ручной запуск
В PowerShell, открытом в папке решения:
```powershell
dotnet restore Kinomir.sln
dotnet build Kinomir.sln
dotnet run --project Kinomir.API --no-launch-profile
```
Во втором терминале в той же папке:
```powershell
dotnet run --project Kinomir.Front --no-launch-profile
```
Откройте http://localhost:5081. API: http://localhost:5080/api/movies.
