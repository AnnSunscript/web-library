<<<<<<< HEAD
# web-library
=======
﻿# Library.Api

## Быстрый старт
- **Шаг 1:** Установи SQL Server локально (или укажи свой connection string в `appsettings.json`).
- **Шаг 2:** Замени `Jwt:Key` на длинный секрет (64+ символов).
- **Шаг 3:** Команды:
  - dotnet restore
  - dotnet ef migrations add Initial
  - dotnet ef database update
  - dotnet run
- **Swagger:** https://localhost:5001/swagger

## Роли и доступ
- admin — управление пользователями, книгами, категориями.
- librarian — управление книгами, категориями.
- reader — просмотр книг, добавление комментариев.

## Эндпоинты (пример)
- POST /api/auth/register
- POST /api/auth/login
- GET /api/books?title=&author=&keywords=
- POST /api/books
- POST /api/comments
>>>>>>> e78c424 (Initial commit)
