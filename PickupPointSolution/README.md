# Практическая работа №6 — «ПВЗ»: Avalonia UI + MariaDB (Docker)

Стек: .NET 8, Avalonia 11.2, MariaDB 11.4, драйвер MySqlConnector, xUnit.

```
db/init.sql, db/init_test.sql   схема + данные (PickupPointDB) и схема для тестов (PickupPointDB_Test)
docker/                         start.sh (виртуальный экран + noVNC), 00-grants.sql
Dockerfile, docker-compose.yml  MariaDB + приложение + тесты
PickupPointApp.Core/            модели, DbConnectionFactory, репозитории, валидаторы, OrderService
PickupPointApp/                 Avalonia UI
PickupPointApp.Tests/           xUnit
```

## Вариант 1. Всё в Docker (нужен только Docker)
```
docker compose up --build
```
Когда в логе появится ссылка, откройте **http://localhost:6080/vnc.html?autoconnect=true&resize=scale** —
приложение откроется в браузере. Остановить: `Ctrl+C`, затем `docker compose down`.

Юнит-тесты и покрытие:
```
docker compose --profile tests run --rm tests
```
Отчёт `coverage.cobertura.xml` появится в `TestResults/`. HTML-отчёт:
```
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"TestResults/**/coverage.cobertura.xml" -targetdir:coverage -reporttypes:Html
```

## Вариант 2. БД в Docker, приложение запускается нативно (нормальное окно, а не браузер)
```
docker compose up -d db
dotnet run --project PickupPointApp
dotnet test
```
Нужен .NET 8 SDK. Строка подключения — `PickupPointApp/appsettings.json`
(`pvz` / `pvz_pass`, порт 3306; другой порт — `DB_PORT=3307 docker compose up -d db` и поправьте строку).

## Подключение к БД клиентом (DBeaver, HeidiSQL, VS Code)
Host `127.0.0.1`, port `3306`, user `pvz`, password `pvz_pass`, базы `PickupPointDB` и `PickupPointDB_Test`
(root: `root_pass`). Скрипт `db/init.sql` можно выполнять и без Docker на любом MariaDB 10.5+.

## Сброс БД к исходному состоянию
Скрипты инициализации выполняются только при первом создании тома:
```
docker compose down -v && docker compose up --build
```

## Что изменилось по сравнению с MS SQL Server
| MS SQL Server | MariaDB |
|---|---|
| `IDENTITY(1,1)` | `AUTO_INCREMENT` |
| `NVARCHAR` | `VARCHAR` + `utf8mb4` |
| `DATETIME2` | `DATETIME(6)` |
| `SCOPE_IDENTITY()` | `MySqlCommand.LastInsertedId` |
| `ISNULL(x,0)` | `IFNULL(x,0)` |
| `SqlConnection/SqlCommand/SqlException` | `MySqlConnection/MySqlCommand/MySqlException` |
| `GO`, `USE` по батчам | не нужны; `USE` один раз |
| столбец `Position` | в обратных кавычках (`` `Position` ``) |

ER-диаграмма и соответствие заданиям — как раньше: таблицы PickupPoints, Employees, Customers, Products, Orders, OrderItems.
