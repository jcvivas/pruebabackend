namespace Aplicacion.Modelos
{
    public class ProductoProveedorLoteDto
    {
        public int IdProductoProveedorLote { get; set; }
        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }
        public string? NumeroLote { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int StockDisponible { get; set; }
        public int StockReservado { get; set; }
        public string Moneda { get; set; } = "USD";
        public DateTime? FechaVencimiento { get; set; }
        public bool Activo { get; set; }
        public string? UsuarioCreacion { get; set; }
        public DateTime FechaCreacionUtc { get; set; }
        public string? UsuarioModificacion { get; set; }
        public DateTime? FechaModificacionUtc { get; set; }
        public string? CodigoProducto { get; set; }
        public string? NombreProducto { get; set; }
        public string? CodigoProveedor { get; set; }
        public string? NombreProveedor { get; set; }

    }

    public class ProductoProveedorLoteCrearDto
    {
        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }

        public string? NumeroLote { get; set; }

        public decimal PrecioUnitario { get; set; }
        public int StockDisponible { get; set; }
        public int StockReservado { get; set; }

        public string? Moneda { get; set; } = "USD";
        public DateTime? FechaVencimiento { get; set; }

        public bool Activo { get; set; } = true;
    }

    public class ProductoProveedorLoteActualizarDto
    {
        public int IdProductoProveedorLote { get; set; }

        public int IdProducto { get; set; }
        public int IdProveedor { get; set; }

        public string? NumeroLote { get; set; }

        public decimal PrecioUnitario { get; set; }
        public int StockDisponible { get; set; }
        public int StockReservado { get; set; }

        public string? Moneda { get; set; } = "USD";
        public DateTime? FechaVencimiento { get; set; }

        public bool Activo { get; set; } = true;
    }
}
