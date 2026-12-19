using InventarioContable.Core.Inventario;

namespace InventarioContable.Tests;

public class ProductoTests
{
    private static Producto NuevoProducto() => new("P-001", "Cuaderno", costoUnitario: 1.50m, precioVenta: 2.25m);

    [Fact]
    public void Un_producto_nuevo_empieza_sin_existencia()
    {
        var producto = NuevoProducto();

        Assert.Equal(0, producto.Existencia);
        Assert.Equal(0m, producto.ValorInventario);
    }

    [Fact]
    public void Entradas_y_salidas_actualizan_la_existencia_y_el_valor()
    {
        var producto = NuevoProducto();

        producto.RegistrarEntrada(10);
        producto.RegistrarSalida(4);

        Assert.Equal(6, producto.Existencia);
        Assert.Equal(9.00m, producto.ValorInventario);
    }

    [Fact]
    public void No_se_puede_sacar_mas_de_lo_que_hay()
    {
        var producto = NuevoProducto();
        producto.RegistrarEntrada(2);

        Assert.Throws<InvalidOperationException>(() => producto.RegistrarSalida(3));
        Assert.Equal(2, producto.Existencia);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void La_cantidad_debe_ser_positiva(int cantidad)
    {
        var producto = NuevoProducto();

        Assert.Throws<ArgumentOutOfRangeException>(() => producto.RegistrarEntrada(cantidad));
        Assert.Throws<ArgumentOutOfRangeException>(() => producto.RegistrarSalida(cantidad));
    }

    [Theory]
    [InlineData("", "Cuaderno")]
    [InlineData("P-001", " ")]
    public void Codigo_y_nombre_son_obligatorios(string codigo, string nombre)
    {
        Assert.Throws<ArgumentException>(() => new Producto(codigo, nombre, 1m, 2m));
    }
}
