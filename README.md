# notes-service

Сервис заметок — учебный проект по Git.

## О проекте
Backend-сервис для создания, редактирования и хранения
пользовательских заметок с тегами и поиском.

## Содержимое репозитория
- `README.md` — описание проекта
- `project-notes.md` — рабочие заметки и roadmap
- `api-plan.md` — план API сервиса

## Запуск (план)
1. Установить зависимости
2. Поднять PostgreSQL
3. Запустить сервер

## Конфликт слияния

Конфликт возник в файле `project-notes.md` при слиянии ветки
`feature/tags` в `main`.

Обе ветки изменяли одну и ту же строку заголовка:
- в `main`: `## Roadmap проекта`
- в `feature/tags`: `## Roadmap заметок`

Конфликт был разрешён вручную: заголовок заменён на
`## Roadmap сервиса заметок`. Исправление зафиксировано
отдельным коммитом `fix: разрешить конфликт слияния в project-notes.md`.

Граф веток: `git-network.png`

## Запуск проекта в Docker

Для запуска API-приложения в контейнере выполните следующие команды:

1. Сборка Docker-образа:
   `docker build -t notes-api .`

2. Запуск контейнера с пробросом порта:
   `docker run -d -p 8080:8080 --name my-notes-container notes-api`

3. Проверка работающего контейнера:
   `docker ps`

4. Просмотр логов:
   `docker logs my-notes-container`

5. Проверка API в браузере:
   Откройте `http://localhost:8080/notes`

### Результаты проверки
- **docker ps:** Контейнер `my-notes-container` работает (статус Up), порт 8080 проброшен.
- **docker logs:** Приложение успешно запущено, ошибок нет.
- **Запрос к API:** Эндпоинт `/notes` возвращает JSON-список заметок.

## Запуск через Docker Compose (API + PostgreSQL)

В проекте настроена связка API и базы данных PostgreSQL с использованием Docker Compose.

1. Запуск всех сервисов (сборка и запуск в фоне):
   `docker compose up -d --build`

2. Проверка статуса контейнеров:
   `docker compose ps`

3. Создание заметки (POST):
   `curl.exe -X POST http://localhost:8080/notes -H "Content-Type: application/json" -d "{\"title\":\"Купить хлеб\",\"content\":\"Сходить в магазин\"}"`

4. Получить все заметки (GET):
   Открыть в браузере: `http://localhost:8080/notes`

5. Обновить заметку (PUT):
   `curl.exe -X PUT http://localhost:8080/notes/1 -H "Content-Type: application/json" -d "{\"title\":\"Обновлено\",\"content\":\"Новый текст\"}"`

6. Удалить заметку (DELETE):
   `curl.exe -X DELETE http://localhost:8080/notes/1`

7. Остановка сервисов (данные сохраняются в volume `db_data`):
   `docker compose down`