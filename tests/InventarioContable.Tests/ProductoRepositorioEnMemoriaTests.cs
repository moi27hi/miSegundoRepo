using InventarioContable.Core.Inventario;
using InventarioContable.Data;

namespace InventarioContable.Tests;

public class ProductoRepositorioEnMemoriaTests
{
    [Fact]
    public void Agregar_asigna_id_y_permite_buscar_por_codigo_sin_importar_mayusculas()
    {
        var repositorio = new ProductoRepositorioEnMemoria();
        var producto = new Producto("ab-10", "Lapicero", 0.25m, 0.50m);

        repositorio.Agregar(producto);

        Assert.Equal(1, producto.Id);
        Assert.Same(producto, repositorio.ObtenerPorCodigo("AB-10"));
    }

    [Fact]
    public void No_permite_codigos_repetidos()
    {
        var repositorio = new ProductoRepositorioEnMemoria();
        repositorio.Agregar(new Producto("A1", "Uno", 1m, 2m));

        Assert.Throws<InvalidOperationException>(() => repositorio.Agregar(new Producto("a1", "Otro", 1m, 2m)));
    }
}
