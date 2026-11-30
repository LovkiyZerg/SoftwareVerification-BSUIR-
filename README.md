# Coworking Management System

REST API-сервис для автоматизации управления сетью коворкингов, построенный на базе **Clean Architecture (.NET 10)**.

---

## 1. Назначение и целевые пользователи

### Назначение системы
Система решает задачу централизованного учёта коворкинг-пространств и бронирования рабочих мест:
- хранение каталога локаций, зон (рабочие места, переговорные комнаты, офисы) и тарифных планов;
- предварительный расчёт стоимости аренды по выбранному тарифу (почасовой, дневной, месячный);
- оформление и отмена бронирований с автоматической проверкой доступности зоны и защитой от пересечения временных интервалов;
- мониторинг текущей загруженности локаций;
- разграничение прав доступа между клиентами и администраторами.

### Целевые пользователи
1. **Гости (неавторизованные пользователи)** — просмотр доступных локаций, зон и тарифов, расчёт предварительной стоимости аренды, регистрация и вход в систему.
2. **Клиенты коворкинга (роль `User`)** — бронирование зон на выбранный интервал времени, просмотр своих бронирований и их отмена.
3. **Администраторы (роль `Admin`)** — управление локациями, зонами и тарифами (создание, редактирование, удаление), просмотр текущей загруженности локаций, просмотр всех бронирований и отмена любых броней.

---

## 2. Стек технологий

| Категория | Технология / Библиотека |
|---|---|
| **Язык и платформа** | C#, .NET 10 |
| **Веб-фреймворк** | ASP.NET Core Web API |
| **ORM** | Entity Framework Core |
| **СУБД** | SQLite (`Microsoft.EntityFrameworkCore.Sqlite`) |
| **Аутентификация и безопасность** | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`), BCrypt (`BCrypt.Net`) |
| **Документация API** | NSwag (OpenAPI 3.0 / Swagger UI) |
| **Тестирование** | xUnit, Moq, FluentAssertions |

---

## 3. Архитектура системы

Проект реализован с соблюдением принципов **Clean Architecture**: бизнес-логика и доменные модели изолированы от деталей инфраструктуры (БД, HTTP, JWT), а зависимости направлены внутрь — к слою `Domain`.

### Схема компонентов и связей

```mermaid
flowchart TB
    Client["HTTP-клиент / NSwag Swagger UI"]

    subgraph API ["CoworkingManagement.API"]
        MW["ErrorHandlingMiddleware"]
        JWT_Auth["JWT Authentication & Role Authorization"]
        Controllers["Controllers (Auth, Locations, Zones, Tariffs, Bookings)"]
    end

    subgraph App ["CoworkingManagement.Application"]
        Services["Services (AuthService, BookingService, ZoneService, TariffService, LocationService)"]
        Calculators["Strategy: ITariffCalculator (Hourly, Daily, Monthly)"]
        Result["Common: Result / Result&lt;T&gt;, AppErrors, DTOs"]
    end

    subgraph Domain ["CoworkingManagement.Domain"]
        Entities["Entities (User, Location, Zone, Booking, Tariff) & Enums"]
        RepoInterfaces["Repository Interfaces (I*Repository)"]
    end

    subgraph Infra ["CoworkingManagement.Infrastructure"]
        Repos["EF Repositories (*Repository)"]
        DbCtx["AppDbContext & DbSeeder"]
        Sec["JwtTokenService & PasswordHasher (BCrypt)"]
    end

    DB[("SQLite Database (.db)")]
    FS["appsettings.json (JwtSettings, ConnectionStrings)"]

    Client -->|HTTPS / JSON| MW
    MW --> JWT_Auth --> Controllers
    Controllers --> Services
    Services --> Calculators
    Services --> RepoInterfaces
    Services --> Result
    Infra -.->|реализует интерфейсы| Domain
    Infra -.->|реализует IJwtTokenService, IPasswordHasher| App
    Repos --> DbCtx --> DB
    API --> FS
    Sec --> FS
```

### Применённые архитектурные паттерны
- **Clean Architecture & Dependency Injection** — все слои связаны через интерфейсы, зависимости регистрируются в `AddApplication()` и `AddInfrastructure()`.
- **Repository Pattern** — абстракция работы с БД через интерфейсы `IUserRepository`, `ILocationRepository`, `IZoneRepository`, `IBookingRepository`, `ITariffRepository`.
- **Strategy Pattern** — расчёт стоимости через `ITariffCalculator` (`HourlyTariffCalculator`, `DailyTariffCalculator`, `MonthlyTariffCalculator`).
- **Result Pattern** — возврат предсказуемых бизнес-ошибок (`Result` / `Result<T>` и `AppErrors`) без использования исключений для штатного потока управления.
- **DTO Pattern** — разделение доменных сущностей и контрактов HTTP-запросов/ответов (`record`-типы).

### Структура репозитория

```text
CoworkingManagement/
├── src/
│   ├── CoworkingManagement.Domain/          # Сущности, Enum, интерфейсы репозиториев
│   ├── CoworkingManagement.Application/     # Сервисы (Use Cases), калькуляторы, DTO, Result<T>
│   ├── CoworkingManagement.Infrastructure/  # AppDbContext, DbSeeder, репозитории, JWT, BCrypt
│   └── CoworkingManagement.API/             # Контроллеры, ErrorHandlingMiddleware, Program.cs
└── tests/
    └── CoworkingManagement.Tests/           # Модульные и интеграционные тесты
```

---

## 4. Перечень модулей и их ответственность

| Модуль (проект) | Основные компоненты | Ответственность |
|---|---|---|
| **CoworkingManagement.Domain** | `User`, `Location`, `Zone`, `Booking`, `Tariff`, `BookingStatus`, `TariffType`, `UserRole`, `ZoneType`, `I*Repository` | Хранение доменной модели, правил статусов и контрактов доступа к данным. Не зависит ни от каких других модулей. |
| **CoworkingManagement.Application** | `AuthService`, `BookingService`, `LocationService`, `ZoneService`, `TariffService`, `Hourly/Daily/MonthlyTariffCalculator`, `Result<T>`, `AppErrors`, DTOs | Реализация всех сценариев использования (Use Cases): проверка пересечений броней, фильтрация зон, расчёт загруженности локаций, вычисление стоимости, маппинг в DTO. |
| **CoworkingManagement.Infrastructure** | `AppDbContext`, `DbSeeder`, `*Repository`, `JwtTokenService`, `PasswordHasher` | Взаимодействие с SQLite через EF Core, конфигурация схемы БД и индексов, начальное заполнение БД, выпуск JWT-токенов, хеширование паролей через BCrypt. |
| **CoworkingManagement.API** | `Program.cs`, `ErrorHandlingMiddleware`, `AuthController`, `LocationsController`, `ZonesController`, `TariffsController`, `BookingsController` | Приём HTTP-запросов, валидация JWT-токенов и ролей (`Admin`/`User`), преобразование `Result<T>` в HTTP-коды ответа (`200`, `201`, `204`, `400`, `401`, `403`, `404`), глобальный перехват исключений (`500`), публикация OpenAPI/Swagger UI. |
| **CoworkingManagement.Tests** | Набор тестов на `xUnit`, `Moq`, `FluentAssertions` | Автоматизированная проверка бизнес-логики, расчётов тарифов и сценариев работы API. |

---

## 5. Точки интеграции

1. **Реляционная СУБД (SQLite через EF Core):**
   - Подключение настраивается в `DependencyInjection.AddInfrastructure` через `options.UseSqlite(configuration.GetConnectionString("DefaultConnection"))`.
   - При первом запуске приложения `DbSeeder.SeedAsync` вызывает `EnsureCreatedAsync()`, создаёт таблицы (с уникальными индексами на `User.Email` и `Tariff.ZoneType`, каскадными/ограничивающими связями) и загружает стартовые данные (администратор, 3 тарифа, 1 локация, 5 зон).
2. **Файловая система и конфигурация:**
   - Локальное хранение файла базы данных SQLite (`.db`) в соответствии со строкой подключения.
   - Чтение параметров конфигурации из `appsettings.json` (`ConnectionStrings:DefaultConnection`, `JwtSettings:Issuer`, `JwtSettings:Audience`, `JwtSettings:SecretKey`, `JwtSettings:ExpiresInMinutes`).
3. **Инфраструктура безопасности и документации:**
   - **JWT Bearer & BCrypt.Net** — локальная генерация/валидация токенов и проверка хешей паролей без обращения к внешним провайдерам авторизации.
   - **NSwag** — генерация OpenAPI-спецификации и встроенного UI.
4. **Внешние сетевые сервисы / API:**
   - Отсутствуют. Система функционирует автономно как REST API-сервер.

---

## 6. Инструкция по сборке и запуску

### Требования к окружению
- Установленный **.NET 10 SDK** (проверить версию: `dotnet --version`).

### Проверка конфигурации (`appsettings.json`)
Перед запуском убедитесь, что в `src/CoworkingManagement.API/appsettings.json` заданы секции `ConnectionStrings` и `JwtSettings`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=coworking.db"
  },
  "JwtSettings": {
    "Issuer": "CoworkingManagement",
    "Audience": "CoworkingManagementClients",
    "SecretKey": "YOUR_SECRET_KEY_AT_LEAST_32_CHARS_LONG",
    "ExpiresInMinutes": 60
  }
}
```

### Сборка и запуск приложения

```bash
# 1. Восстановить зависимости и собрать решение
dotnet build

# 2. Запустить API-сервер
cd src/CoworkingManagement.API
dotnet run
```

После запуска сервис будет доступен по адресам (номер порта выводится в консоли):
- **Swagger UI (NSwag):** `https://localhost:<PORT>/swagger`
- **OpenAPI JSON:** `https://localhost:<PORT>/swagger/v1/swagger.json`

### Запуск тестов

```bash
# Из корня решения
dotnet test
```

### Данные администратора по умолчанию (создаются `DbSeeder`)

| Поле | Значение |
|---|---|
| **Email** | `admin@coworking.com` |
| **Password** | `Admin123!` |
| **Role** | `Admin` |

### Авторизация в Swagger UI
1. Выполните запрос `POST /api/auth/login` с учётными данными администратора или зарегистрированного пользователя.
2. Скопируйте значение поля `token` из ответа.
3. В правом верхнем углу Swagger UI нажмите **Authorize** и вставьте токен (формат Bearer).

---

## 7. Справочник API-эндпоинтов

| Раздел | Метод и URL | Доступ | Назначение |
|---|---|---|---|
| **Auth** | `POST /api/auth/register` | Публичный | Регистрация нового пользователя (роль `User`) |
| | `POST /api/auth/login` | Публичный | Аутентификация и получение JWT |
| **Locations** | `GET /api/locations` | Публичный | Список всех локаций |
| | `GET /api/locations/{id}` | Публичный | Информация о локации по ID |
| | `GET /api/locations/{id}/load` | `Admin` | Текущая загруженность зон локации |
| | `POST /api/locations` | `Admin` | Создание локации |
| | `DELETE /api/locations/{id}` | `Admin` | Удаление локации |
| **Zones** | `GET /api/zones` | Публичный | Список зон (фильтры: `locationId`, `type`, `isAvailable`) |
| | `GET /api/zones/{id}` | Публичный | Информация о зоне по ID |
| | `POST /api/zones` | `Admin` | Создание зоны в локации |
| | `PUT /api/zones/{id}` | `Admin` | Обновление названия, вместимости и доступности |
| | `DELETE /api/zones/{id}` | `Admin` | Удаление зоны |
| **Tariffs** | `GET /api/tariffs` | Публичный | Список тарифов |
| | `GET /api/tariffs/{id}` | Публичный | Тариф по ID |
| | `POST /api/tariffs` | `Admin` | Создание тарифа для типа зоны |
| | `PUT /api/tariffs/{id}` | `Admin` | Обновление ставок тарифа |
| | `DELETE /api/tariffs/{id}` | `Admin` | Удаление тарифа |
| | `POST /api/tariffs/calculate` | Публичный | Предварительный расчёт стоимости аренды |
| **Bookings** | `GET /api/bookings` | Авторизованный | Список бронирований текущего пользователя |
| | `GET /api/bookings/all` | `Admin` | Список всех бронирований в системе |
| | `GET /api/bookings/{id}` | Авторизованный | Бронирование по ID |
| | `POST /api/bookings` | Авторизованный | Создание нового бронирования |
| | `DELETE /api/bookings/{id}` | Авторизованный | Отмена бронирования (владелец или `Admin`) |

---

## 8. Проектная документация

- Спецификация требований и диаграммы: [`/docs`](./docs)
- Реестр выявленных дефектов и расхождений: [`ISSUES.md`](./docs/Issues.md)

## 9. Выполненные работы
- Лабораторная работа 1: [`Отчёт`](./docs/LR1_report.pdf)
