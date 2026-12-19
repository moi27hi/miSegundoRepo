using System.Windows;
using InventarioContable.App.ViewModels;
using InventarioContable.Core.Inventario;
using InventarioContable.Data;

namespace InventarioContable.App;

public partial class App : Application
{
    private void AlIniciar(object sender, StartupEventArgs e)
    {
        // Composición manual de dependencias. Cuando la app crezca se puede pasar a un contenedor (Microsoft.Extensions.DependencyInjection).
        IProductoRepositorio repositorio = new ProductoRepositorioEnMemoria();
        DatosDeEjemplo.Cargar(repositorio);

        var ventana = new MainWindow { DataContext = new MainViewModel(repositorio) };
        ventana.Show();
    }
}
