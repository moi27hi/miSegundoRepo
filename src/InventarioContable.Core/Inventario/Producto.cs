namespace InventarioContable.Core.Inventario;

/// <summary>
/// Artículo que se lleva en el inventario.
/// </summary>
public class Producto
{
    public Producto(string codigo, string nombre, decimal costoUnitario, decimal precioVenta)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ArgumentException("El código es obligatorio.", nameof(codigo));
        if (string.IsNullOrWhiteSpace(nombre))
            throw new ArgumentException("El nombre es obligatorio.", nameof(nombre));
        if (costoUnitario < 0)
            throw new ArgumentOutOfRangeException(nameof(costoUnitario), "El costo no puede ser negativo.");
        if (precioVenta < 0)
            throw new ArgumentOutOfRangeException(nameof(precioVenta), "El precio no puede ser negativo.");

        Codigo = codigo.Trim();
        Nombre = nombre.Trim();
        CostoUnitario = costoUnitario;
        PrecioVenta = precioVenta;
    }

    public int Id { get; set; }

    public string Codigo { get; private set; }

    public string Nombre { get; private set; }

    public decimal CostoUnitario { get; private set; }

    public decimal PrecioVenta { get; private set; }

    /// <summary>Unidades disponibles.</summary>
    public int Existencia { get; private set; }

    /// <summary>Valor del inventario de este producto a costo.</summary>
    public decimal ValorInventario => Existencia * CostoUnitario;

    /// <summary>Suma unidades al inventario (compra, devolución de cliente, ajuste positivo).</summary>
    public void RegistrarEntrada(int cantidad)
    {
        ValidarCantidad(cantidad);
        Existencia += cantidad;
    }

    /// <summary>Resta unidades del inventario (venta, merma, ajuste negativo).</summary>
    public void RegistrarSalida(int cantidad)
    {
        ValidarCantidad(cantidad);
        if (cantidad > Existencia)
            throw new InvalidOperationException(
                $"No hay existencia suficiente de '{Codigo}': hay {Existencia} y se pidieron {cantidad}.");
        Existencia -= cantidad;
    }

    private static void ValidarCantidad(int cantidad)
    {
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");
    }
}
