using InventarioContable.Core.Inventario;

namespace InventarioContable.App;

/// <summary>
/// Productos de muestra para ver la ventana con datos mientras no hay base de datos.
/// </summary>
internal static class DatosDeEjemplo
{
    public static void Cargar(IProductoRepositorio repositorio)
    {
        var cuaderno = new Producto("P-001", "Cuaderno rayado", 1.50m, 2.25m);
        cuaderno.RegistrarEntrada(40);
        repositorio.Agregar(cuaderno);

        var lapicero = new Producto("P-002", "Lapicero azul", 0.25m, 0.50m);
        lapicero.RegistrarEntrada(120);
        repositorio.Agregar(lapicero);

        var resma = new Producto("P-003", "Resma de papel carta", 4.10m, 5.75m);
        resma.RegistrarEntrada(15);
        repositorio.Agregar(resma);
    }
}
