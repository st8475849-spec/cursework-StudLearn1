using System;
using System;
using System.Windows.Forms;
using StudentIS.Forms;
using StudentIS.Services;

namespace StudentIS
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Завантажуємо дані перед запуском
            DataService.Load();

            // Запускаємо головну форму
            Application.Run(new MainForm());
        }
    }
}