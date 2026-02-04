using Aplicacion.Admin;
using Aplicacion.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Tags("Admin - Productos Proveedor Lote")]
    [Produces("application/json")]
    [Consumes("application/json")]
    [Authorize(Roles = "ADMIN")]
    [Route("api/v1/admin/productos-proveedor-lote")]
    public class AdminProductosProveedorLoteController : ControllerBase
    {
        private readonly ILogger<AdminProductosProveedorLoteController> _log;
        private readonly IProductoProveedorLoteApp _app;

        public AdminProductosProveedorLoteController(
            ILogger<AdminProductosProveedorLoteController> log,
            IProductoProveedorLoteApp app)
        {
            _log = log;
            _app = app;
        }
        [HttpGet]
        [ProducesResponseType(typeof(List<ProductoProveedorLoteDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetPorProducto([FromQuery] int idProducto, CancellationToken ct)
        {
            using (_log.BeginScope("Admin ProductoProveedorLote -> GetPorProducto {idProducto}", idProducto))
            {
                var data = await _app.GetPorProductoAsync(idProducto, ct);
                return Ok(data);
            }
        }

        [HttpGet("{idProductoProveedorLote:int}")]
        [ProducesResponseType(typeof(ProductoProveedorLoteDto), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetById([FromRoute] int idProductoProveedorLote, CancellationToken ct)
        {
            using (_log.BeginScope("Admin ProductoProveedorLote -> GetById {idProductoProveedorLote}", idProductoProveedorLote))
            {
                var data = await _app.GetPorIdAsync(idProductoProveedorLote, ct);
                return Ok(data);
            }
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Create([FromBody] ProductoProveedorLoteCrearDto body, CancellationToken ct)
        {
            using (_log.BeginScope("Admin ProductoProveedorLote -> Create {body}", body))
            {
                var usuario = User?.Identity?.Name;
                var resp = await _app.CrearAsync(body, usuario, ct);
                return Ok(resp);
            }
        }

        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> Update([FromBody] ProductoProveedorLoteActualizarDto body, CancellationToken ct)
        {
            using (_log.BeginScope("Admin ProductoProveedorLote -> Update {body}", body))
            {
                var usuario = User?.Identity?.Name;
                var resp = await _app.ActualizarAsync(body, usuario, ct);
                return Ok(resp);
            }
        }
    }
}
