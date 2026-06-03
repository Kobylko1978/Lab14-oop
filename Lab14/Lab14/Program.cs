using System;
using System.Windows.Forms;

namespace Lab14
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Саме цей рядок тримає вікно відкритим!
            Application.Run(new Form1());
        }
    }
}