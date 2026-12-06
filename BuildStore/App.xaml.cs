using System.Windows;

namespace BuildStore
{
    public partial class App : Application
    {
        public App()
        {

            // Любая непредвиденная ошибка не должна приводить к аварийному завершению
            DispatcherUnhandledException += (sender, e) =>
            {
                Dialogs.Error(
                    "В приложении произошла непредвиденная ошибка:\n" + e.Exception.Message +
                    "\n\nПовторите действие. Если ошибка повторяется, обратитесь к администратору.",
                    "Непредвиденная ошибка");
                e.Handled = true;
            };
        }

        protected override void OnExit(ExitEventArgs e)
        {
            Core.Dispose();
            base.OnExit(e);
        }
    }
}
