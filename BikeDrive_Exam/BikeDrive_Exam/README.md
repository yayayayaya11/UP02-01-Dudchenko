# Велосипеды

Автор — Дудченко Р.А., группа 4ИСИП-123.

## Запуск

Откройте `App/BikeDrive.exe`. Рядом должны оставаться `.exe.config`, две библиотеки EntityFramework и каталог `Images`.
На этом ПК база `BikeDrivePractice` уже создана в SQL Server `(localdb)\MSSQLLocalDB` через SSMS.
Для просмотра в SQL Server Management Studio используйте проверку подлинности Windows.
Строка подключения задается в `BikeDrive/App.Config` (исходники) и `App/BikeDrive.exe.config` (готовая сборка).

Модель EDMX можно открыть из папки Models в Visual Studio. Именованная строка EntityClient подключает Core.Context и указывает существующую базу. При изменении сервера меняйте внутренний параметр data source, сохраняя metadata.

## Проверка ролей

Это учебные учетные записи из исходных XLSX, не учетные данные внешних сервисов.

| Роль | Логин | Пароль |
|---|---|---|
| Администратор | `94d5ous@gmail.com` | `uzWC67` |
| Менеджер | `ptec8ym@yahoo.com` | `LdNyos` |
| Авторизированный клиент | `yzls62@outlook.com` | `JlFRCZ` |

Для гостя нажмите «Войти как гость». Регистр пароля учитывается.

## Структура

- `BikeDrive.sln` — решение Visual Studio.
- `BikeDrive/` — исходный код WPF, EF6 Database First (`Core.cs`, `Models/BikeDriveModel.edmx`), ресурсы.
- `App/` — готовая Release-сборка .NET Framework 4.8 и XML-документация к коду.
- `db/schema.sql` — создание чистой базы со всеми исходными данными. Не предназначен для повторного импорта в заполненную базу.
- `db/source/` — исходные XLSX; `db/import_notes.txt` — исправленные ошибки исходных данных.
- `db/user.bak` — полная BAK-копия.
- `db/backup_restore_check.sql` — резервное копирование и проверка восстановления.
- `db/backup_results.txt` — успешное восстановление и сравнение всех 11 таблиц.
- `db/final_sql_results.txt` — проверка финального SQL генерации ID с откатом.
- `docs/` — ERD, алгоритм ГОСТ 19.701-90, диаграмма прецедентов DRAWIO/PDF, тесты DOCX/PDF, отчет об отладке и подтверждение резервного копирования.
- `docs/verification/` — 32 успешные проверки первичного прогона и снимки реальных форм.
- `images/` — копия ресурсов для структуры сдаваемого репозитория.
