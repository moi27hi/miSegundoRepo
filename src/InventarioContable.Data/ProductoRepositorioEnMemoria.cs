using InventarioContable.Core.Inventario;

namespace InventarioContable.Data;

/// <summary>
/// Repositorio provisional que guarda los productos en memoria mientras se agrega la base de datos.
/// </summary>
public class ProductoRepositorioEnMemoria : IProductoRepositorio
{
    private readonly List<Producto> _productos = new();
    private int _siguienteId = 1;

    public IReadOnlyList<Producto> ObtenerTodos() =>
        _productos.OrderBy(p => p.Codigo, StringComparer.OrdinalIgnoreCase).ToList();

    public Producto? ObtenerPorCodigo(string codigo) =>
        _productos.FirstOrDefault(p => string.Equals(p.Codigo, codigo?.Trim(), StringComparison.OrdinalIgnoreCase));

    public void Agregar(Producto producto)
    {
        ArgumentNullException.ThrowIfNull(producto);
        if (ObtenerPorCodigo(producto.Codigo) is not null)
            throw new InvalidOperationException($"Ya existe un producto con el código '{producto.Codigo}'.");

        producto.Id = _siguienteId++;
        _productos.Add(producto);
    }
}
