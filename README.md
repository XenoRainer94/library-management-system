# Бібліотечна система

Навчальний проєкт: ASP.NET Core MVC, Entity Framework Core, SQLite, REST API з JWT та клієнт .NET MAUI (MVVM). Адміністратор керує бібліотекарями, книгами та запитами; бібліотекар переглядає книги й створює запит на видачу.

## Структура
- `Server/ServerApp` — сервер, MVC та API.
- `Client/ClientApp` — мобільний клієнт.
- `Database/init.sql` — схема SQLite та приклади книг.
- `Docs/swagger.json` — опис API OpenAPI.

## Запуск
Встановіть Visual Studio 2022 з робочими навантаженнями ASP.NET і .NET MAUI, .NET 8 SDK та Android SDK. Відкрийте `LibrarySystem.sln`. Для сервера в терміналі виконайте:

```sh
dotnet run --project Server/ServerApp --no-launch-profile --urls http://127.0.0.1:5090
```

Відкрийте http://127.0.0.1:5090/Admin/Login; Swagger доступний на http://127.0.0.1:5090/swagger. База `library.db` створюється автоматично з прикладами при першому запуску. Мобільний застосунок запускається на Android-емуляторі; `10.0.2.2` у його налаштуваннях посилається на сервер хоста. На фізичному Android-пристрої увімкніть USB-налагодження та виконайте `adb reverse tcp:5090 tcp:5090`, щоб підключитися до локального сервера через USB.

Тестові дані: адміністратор `admin` / `Admin123!`; бібліотекар `librarian@example.com` / `Library123!`. Це демонстраційні облікові дані. Для реального розгортання змініть їх і задайте JWT-ключ через конфігурацію `Jwt:Key` або змінну середовища `Jwt__Key`.

## API
- `POST /api/auth/login` — JSON `{ "email": "...", "password": "..." }`, повертає JWT.
- `GET /api/books` — список книг, потрібен `Authorization: Bearer <token>`.
- `POST /api/borrowrequests` — JSON `{ "bookId": 1 }`, потрібен токен бібліотекаря.

Скрипт `Database/init.sql` наводить SQL-схему і тестові книги; під час звичайного запуску EF Core застосовує міграції та створює таблиці, а тестового бібліотекаря створює застосунок з хешем пароля. Не запускайте скрипт повторно на існуючій базі з даними, щоб не продублювати книги.



## Перевірка

Результати перевірки та знімок Android-пристрою знаходяться в `Docs/TESTING.md` та `Docs/Screenshots`. Колекцію API можна імпортувати в Postman або виконати командою `newman run Docs/Library.postman_collection.json` після запуску сервера.
