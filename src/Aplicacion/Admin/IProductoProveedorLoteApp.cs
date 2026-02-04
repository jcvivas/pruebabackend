using Aplicacion.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Admin
{
    public interface IProductoProveedorLoteApp
    {
        Task<List<ProductoProveedorLoteDto>> GetPorProductoAsync(int idProducto, CancellationToken ct = default);
        Task<ProductoProveedorLoteDto?> GetPorIdAsync(int idProductoProveedorLote, CancellationToken ct = default);

        Task<RespuestaDto<int>> CrearAsync(ProductoProveedorLoteCrearDto body, string? usuario, CancellationToken ct = default);
        Task<RespuestaDto<bool>> ActualizarAsync(ProductoProveedorLoteActualizarDto body, string? usuario, CancellationToken ct = default);
    }
}
