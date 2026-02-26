using System;
using System.Windows.Forms;

namespace Tyuiu.GnidenkoPA.Sprint6.Task5.V8
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMain_GPA());
        }
    }
}