# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Запуск приложения
dotnet run

# Сборка
dotnet build

# Применение миграций EF Core (выполняется автоматически при старте)
dotnet ef database update

# Создание новой миграции
dotnet ef migrations add <MigrationName>
```

## Database Setup

PostgreSQL. Строка подключения в `appsettings.json` (порт 5433, пользователь `postgres`). Для разработки — `appsettings.Development.json` (порт 5432).

Альтернатива EF-миграциям — ручной скрипт `create_db.sql`:
```bash
psql -U postgres -f create_db.sql
```

Миграции применяются автоматически при каждом запуске (`db.Database.Migrate()` в `Program.cs`).

## Architecture

ASP.NET Core 8 MVC + EF Core + PostgreSQL.

**Слой данных:**
- `Data/AppDbContext.cs` — DbContext с маппингом на snake_case колонки (`books`, `cart_items`). Содержит seed-данные из 24 книг прямо в `OnModelCreating`.
- `Models/BookRepository.cs` — `IBookRepository` / `EfBookRepository`: CRUD + фильтрация с пагинацией и сортировкой, обновление лайков/дизлайков.
- `Models/CartRepository.cs` — `ICartRepository` / `EfCartRepository`: корзина идентифицируется по `session_key` (GUID), уникальный индекс `(session_key, book_id)` предотвращает дубли.

**Корзина:** Сессионный ключ (`CartSessionKey`) хранится в cookie сессии; сами позиции корзины — в БД в таблице `cart_items`. Свойство `CartKey` дублируется в `CatalogController` и `CartController`.

**Контроллеры:**
- `HomeController` — главная страница (топ-4 книги по лайкам) + контакты.
- `CatalogController` — каталог с фильтрацией через AJAX (`GET /Catalog/Filter`), страница деталей, добавление книги (`POST /Catalog/AddBook` — JSON body), оценка книги (`POST /Catalog/Rate`).
- `CartController` — просмотр корзины, добавление/удаление/очистка через AJAX-эндпоинты.

**Frontend:** Статические файлы в `wwwroot/`. JS-логика каталога в `wwwroot/js/catalog.js`, добавления книги — `wwwroot/js/addBook.js`. Обложки книг хранятся либо как имя файла (`ImageFile`), либо как base64 (`CoverBase64`).