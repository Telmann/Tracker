# Tracker

Пет-проект для учёта прочитанных книг. У каждого пользователя свой список. Книги можно добавлять, редактировать, удалять и фильтровать по статусу.

Стек: ASP.NET Core (.NET 9), EF Core, PostgreSQL, ASP.NET Core Identity и Swagger UI.

## Запуск

1. Установи .NET 9 SDK и PostgreSQL. Создай базу `tracker` и пользователя с правами владельца этой базы.
2. Из корня репозитория задай строку подключения и примени миграции. Подставь своего пользователя и пароль. Если `dotnet ef` уже установлен, пропусти команду установки.

```powershell
dotnet tool install --global dotnet-ef --version 9.0.23
dotnet user-secrets set --project Tracker "ConnectionStrings:Tracker" "Host=localhost;Port=5432;Database=tracker;Username=tracker_app;Password=YOUR_PASSWORD"
dotnet ef database update --project Tracker -- --environment Development
dotnet run --project Tracker --launch-profile https
```

3. Открой [Swagger](https://localhost:7143/swagger). Если браузер предупредит о локальном сертификате, настрой его через `dotnet dev-certs https --trust`.

## Как проверить API

В Swagger вызови `POST /register` с email и паролем, затем `POST /login` с теми же данными и параметром `useCookies=true`. `GET /manage/info` покажет, под каким аккаунтом ты вошёл.

Для `POST /books` отправь такой JSON.

```json
{
  "title": "Дюна",
  "author": "Фрэнк Герберт"
}
```

| Запрос | Что делает |
| --- | --- |
| `GET /books` | Показывает твои книги |
| `GET /books?status=Reading` | Фильтрует список по статусу |
| `GET /books/{id}` | Показывает одну книгу |
| `POST /books` | Добавляет книгу и возвращает её адрес в `Location` |
| `PUT /books/{id}` | Обновляет название и автора из JSON |
| `PATCH /books/{id}/status?status=Finished` | Меняет статус чтения |
| `DELETE /books/{id}` | Удаляет книгу |

Статусы: `ToRead`, `Reading` и `Finished`. Запрос по ID чужой книги вернёт `404`.
