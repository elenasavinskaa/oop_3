using System;
using System.Windows.Forms;
using Hotel_1.Forms;
using Hotel_1.Infrastructure;

namespace Hotel_1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var provider = Container.Create();

            Application.Run(new MainForm(provider));
        }
    }
}