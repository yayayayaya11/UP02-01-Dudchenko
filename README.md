# Учебная практика УП.02.01

Три варианта: велосипеды, игрушки, строительные материалы. WPF / C# / .NET Framework 4.8 / SQL Server / Entity Framework 6 (EDMX, Database First).

Автор — Дудченко Р.А., группа 4ИСИП-123.

## Открыть проекты

| Вариант | Приложение | Решение Visual Studio | База |
|---|---|---|---|
| Велосипеды | [Запуск](BikeDrive_Exam/BikeDrive_Exam/App/BikeDrive.exe) | [BikeDrive.sln](BikeDrive_Exam/BikeDrive_Exam/BikeDrive.sln) | BikeDrivePractice |
| Игрушки | [Запуск](Игрушки/App/ToyStore.exe) | [ToyStore.sln](Игрушки/ToyStore.sln) | ToyStorePractice |
| Строительные материалы | [Запуск](Строительные%20материалы/App/BuildStore.exe) | [BuildStore.sln](Строительные%20материалы/BuildStore.sln) | BuildStorePractice |

Сервер в SSMS: `(localdb)\MSSQLLocalDB`, проверка подлинности Windows. Все базы уже созданы на этом ПК. В каждом проекте Core.Context открывает контекст по строке EntityClient из App.Config.
Учебные логины и инструкции приведены в README каждого варианта.

## Документы и проверка

- [Общий отчет PDF](Отчет_по_учебной_практике.pdf).
- В папке каждого варианта `docs/`: ERD, алгоритм, UML Use Case, тестовые сценарии, подтверждение BAK.
- В `db/`: SQL, BAK, исходные XLSX, протоколы импорта и восстановления.

