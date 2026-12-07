# Строительные материалы

Автор — Дудченко Р.А., группа 4ИСИП-123.

## Запуск

Откройте `App/BuildStore.exe`. Рядом должны оставаться `.exe.config`, две библиотеки EntityFramework и каталог `Images`.
На этом ПК база `BuildStorePractice` уже создана в SQL Server `(localdb)\MSSQLLocalDB` через SSMS.
Для просмотра в SQL Server Management Studio используйте проверку подлинности Windows.
Строка подключения задается в `BuildStore/App.Config` (исходники) и `App/BuildStore.exe.config` (готовая сборка).

Модель EDMX можно открыть из папки Models в Visual Studio. Именованная строка EntityClient подключает Core.Context и указывает существующую базу. При изменении сервера меняйте внутренний параметр data source, сохраняя metadata.

## Проверка ролей

Это учебные учетные записи из исходных XLSX, не учетные данные внешних сервисов.

| Роль | Логин | Пароль |
|---|---|---|
| Администратор | `94d5ous@gmail.com` | `uzWC67` |
| Менеджер | `1diph5e@tutanota.com` | `8ntwUp` |
| Авторизированный клиент | `5d4zbu@tutanota.com` | `rwVDh9` |

Для гостя нажмите «Войти как гость». Регистр пароля учитывается.

## Структура

- `BuildStore.sln` — решение Visual Studio.
- `BuildStore/` — исходный код WPF, EF6 Database First (`Core.cs`, `Models/BuildStoreModel.edmx`), ресурсы.
- `App/` — готовая Release-сборка .NET Framework 4.8 и XML-документация к коду.
- `db/schema.sql` — создание чистой базы со всеми исходными данными. Не предназначен для повторного импорта в заполненную базу.
- `db/source/` — исходные XLSX; `db/import_notes.txt` — исправленные ошибки исходных данных.
- `db/user.bak` — полная BAK-копия. 
- `db/backup_restore_check.sql` — резервное копирование и проверка восстановления.
- `db/backup_results.txt` — успешное восстановление и сравнение всех 11 таблиц.
- `db/final_sql_results.txt` — проверка финального SQL генерации ID с откатом.
- `docs/` — ERD, алгоритм ГОСТ 19.701-90, диаграмма прецедентов DRAWIO/PDF, тесты DOCX/PDF и подтверждение резервного копирования.
- `docs/verification/` — 32 успешные проверки первичного прогона и снимки реальных форм.
- `images/` — копия ресурсов для структуры сдаваемого репозитория.

## Сборка

`dotnet build "BuildStore.sln" -c Release`

Можно также открыть решение в Visual Studio с поддержкой разработки классических .NET-приложений.
