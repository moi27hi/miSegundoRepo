using System.Collections.ObjectModel;
using InventarioContable.Core.Inventario;

namespace InventarioContable.App.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly IProductoRepositorio _repositorio;

    public MainViewModel(IProductoRepositorio repositorio)
    {
        _repositorio = repositorio;
        Recargar();
    }

    public ObservableCollection<Producto> Productos { get; } = new();

    public decimal ValorTotalInventario => Productos.Sum(p => p.ValorInventario);

    public void Recargar()
    {
        Productos.Clear();
        foreach (var producto in _repositorio.ObtenerTodos())
            Productos.Add(producto);
        OnPropertyChanged(nameof(ValorTotalInventario));
    }
}
