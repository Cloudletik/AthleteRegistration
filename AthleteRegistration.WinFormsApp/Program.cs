using System;
using System.Windows.Forms;
using AthleteRegistration.DataAccessLayer;

namespace AthleteRegistration.WinFormsApp
{
    static class Program
    {

        /// <summary>
        /// главная точка входа для приложения
        /// </summary>

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(CreateForm1());
        }

        private static Form1 CreateForm1()
        {
            /// <summary>
            /// вызываемый нужный конструктор Form1 без параметров
            /// </summary>

            return new Form1();
        }
    }   
}