using System;
using System.Windows;

namespace ActivityWatcher
{
    public static class Program
    {
        [STAThread]
        public static void Main()
        {
            // Crea la App de WPF y carga App.xaml (recursos + StartupUri si lo tenés)
            var app = new App();
            app.InitializeComponent();   // lee App.xaml
            app.Run();                   // arranca el bucle de mensajes (Dispatcher)
        }
    }
}
