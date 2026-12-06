using System;
using System.Windows;

namespace BuildStore
{
    /// <summary>Окна сообщений с заголовком и пиктограммой нужного типа.</summary>
    public static class Dialogs
    {
        public static void Info(string message, string title = "Информация")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public static void Warning(string message, string title = "Внимание")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static void Error(string message, string title = "Ошибка")
        {
            MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>Предупреждение о необратимой операции, по умолчанию выбрано «Нет».</summary>
        public static bool Confirm(string message, string title = "Подтверждение")
        {
            return MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning,
                MessageBoxResult.No) == MessageBoxResult.Yes;
        }

        public static void DbError(Exception ex)
        {
            System.Diagnostics.Trace.TraceError(ex.ToString());
            Error("Не удалось выполнить операцию с базой данных.\n\n" + ex.Message +
                  "\n\nПроверьте, что SQL Server запущен и база данных BuildStorePractice создана скриптом db\\schema.sql, " +
                  "затем повторите действие.", "Ошибка базы данных");
        }
    }
}
