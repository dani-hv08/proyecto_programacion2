using HospitalSystem.Data;
using HospitalSystem.Data.LiteDB;
using HospitalSystem.Data.SQLite;
using HospitalSystem.WPF.MVVM.Stores;
using HospitalSystem.WPF.MVVM.ViewModels;
using System.Windows;

namespace HospitalSystem.WPF
{
    public partial class App : Application
    {
        public static NavigationStore NavigationStore { get; private set; } = new();
        public static LiteDbContext LiteDb { get; private set; }



        protected override void OnStartup(StartupEventArgs e)
        {
            NavigationStore = new NavigationStore();

            // Inicializar bases de datos
            
            SQLiteInitializer.Initialize(new SQLiteContext());
            // Inicializar LiteDB
            LiteDb = new LiteDbContext("nosql.db");   // <<< AQUÍ LA MAGIA
            // Arrancar en el menú principal
            NavigationStore.CurrentViewModel = new MenuPrincipalViewModel(NavigationStore);

            MainWindow window = new MainWindow();
            window.DataContext = new MainWindowViewModel(NavigationStore);
            window.Show();

            base.OnStartup(e);
        }

    }
}

