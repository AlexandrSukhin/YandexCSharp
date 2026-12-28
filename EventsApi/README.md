# Events API

API для управления мероприятиями. Данные хранятся в памяти приложения
и теряются после перезапуска (по функциональным требованиям спринта).

## Технологии

- .NET 8, ASP.NET Core Minimal API
- Swagger (Swashbuckle)
- xUnit + WebApplicationFactory (интеграционные тесты)

## Запуск

```bash
dotnet build
dotnet run --project EventApi
```

Swagger UI: http://localhost:5261/swagger

> Порт может отличаться: при запуске `dotnet run` консоль показывает фактический адрес.
> Актуальную ссылку на Swagger UI берите из вывода консоли или поправьте
> `applicationUrl` в `launchSettings.json`.

## Тесты

```bash
dotnet test
```

## Структура решения

```text
EventsApi/
├── EventApi/          # само API (Minimal API, сервис, DTO)
│   ├── Dtos           # DTO запросов и ответов
│   ├── Endpoints/     # эндпоинты
│   ├── Exceptions/    # исключения валидации
│   ├── Models/        # модель Event
│   ├── Services/      # бизнес-логика и хранение в памяти (DI)
│   └── Program.cs
└── EventApi.Tests/    # xUnit: интеграционные и юнит-тесты
```

## API

| Метод | Путь             | Описание                                             |
|-------|------------------|------------------------------------------------------|
| GET   | /events          | Список мероприятий, 200 OK                           |
| GET   | /events/{id}     | Мероприятие по id, 200 OK / 404 Not Found            |
| POST  | /events          | Создание, 201 Created + Location / 400 Bad Request   |
| PUT   | /events/{id}     | Полное обновление, 200 OK / 400 / 404                |
| DELETE| /events/{id}     | Удаление, 204 No Content / 404 Not Found             |

## Пример запроса

POST /events

```json
{
  "title": "Новый год",
  "description": "Скоро уже",
  "startAt": "2026-12-31T23:59:00Z",
  "endAt": "2027-01-01T00:01:00Z"
}
```

Ответ: 201 Created, тело — созданное мероприятие, в заголовке Location — ссылка вида /events/{id}.

## Валидация

- Title, StartAt, EndAt — обязательные поля.
- EndAt должен быть позже StartAt.
- Ошибки валидации возвращаются в формате Problem Details (400 Bad Request).

Пример ответа с ошибкой:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "endAt": ["EndAt must be later than StartAt."]
  }
}
```

## Хранение данных

Данные хранятся в памяти приложения (ConcurrentDictionary, DI: singleton).
После перезапуска приложения все мероприятия теряются.

## Дополнительно

В Интеренете гуляют слухи, что Microsoft с .NET 9 убрала Swashbuckle из шаблонов Web API и заменила его встроенной генерацией OpenAPI через пакет Microsoft.AspNetCore.OpenApi.
И вроде как для новых проектов на .NET 9+ рекомендуемая схема: Microsoft.AspNetCore.OpenApi для документа + Scalar для интерфейса.
Я в program.cs подготовил такую связку. Можно пробовать - надо изменить 
```charp
    useSwagger = false; 
```

url при этом  http://localhost:5261/scalar
Что думаете?
Спасибо, что дочитали, а то для кого я это пишу...
