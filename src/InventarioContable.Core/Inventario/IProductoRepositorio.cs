namespace InventarioContable.Core.Inventario;

/// <summary>
/// Acceso a los productos guardados. La implementación vive en el proyecto de datos.
/// </summary>
public interface IProductoRepositorio
{
    IReadOnlyList<Producto> ObtenerTodos();

    Producto? ObtenerPorCodigo(string codigo);

    void Agregar(Producto producto);
}
