using System;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using PostService.WinClient.Forms;

namespace PostService.WinClient
{
    internal static class Program
    {
        private const string LogFileName = "crash_report.log";

        [STAThread]
        static void Main()
        {
            // Підписка на глобальний обробник ДО ініціалізації форм
            AppDomain.CurrentDomain.UnhandledException += OnCriticalException;

            ApplicationConfiguration.Initialize();
            Application.Run(new ShipmentsForm());
        }

        /// <summary>
        /// Глобальний обробник непередбачених винятків.
        /// Записує діагностику у файл та показує повідомлення користувачу.
        /// </summary>
        private static void OnCriticalException(object sender, UnhandledExceptionEventArgs args)
        {
            var exception = args.ExceptionObject as Exception;

            // Розгортання TargetInvocationException (WinForms async wrappers)
            if (exception is TargetInvocationException wrapper && wrapper.InnerException != null)
            {
                exception = wrapper.InnerException;
            }

            // 1. Діагностичний вивід у вікно Output (для розробника під час налагодження)
            System.Diagnostics.Debug.WriteLine("╔══════════════ КРИТИЧНА ПОМИЛКА ══════════════╗");
            System.Diagnostics.Debug.WriteLine($"  Час:          {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            System.Diagnostics.Debug.WriteLine($"  Тип винятку:  {exception?.GetType().FullName}");
            System.Diagnostics.Debug.WriteLine($"  Опис:         {exception?.Message}");
            System.Diagnostics.Debug.WriteLine($"  Стек:         {exception?.StackTrace}");
            System.Diagnostics.Debug.WriteLine("╚══════════════════════════════════════════════╝");

            // 2. Запис у файл журналу
            try
            {
                using var writer = new StreamWriter(LogFileName, append: true);
                writer.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {exception?.GetType().Name}");
                writer.WriteLine($"  Повідомлення: {exception?.Message}");
                writer.WriteLine($"  Стек: {exception?.StackTrace}");
                writer.WriteLine(new string('-', 60));
            }
            catch
            {
                // Не допускаємо додаткових збоїв під час запису журналу
            }

            // 3. Зрозуміле повідомлення для кінцевого користувача
            MessageBox.Show(
                "У програмі виникла критична помилка.\nДеталі збережено у файлі crash_report.log.",
                "Непередбачена помилка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
