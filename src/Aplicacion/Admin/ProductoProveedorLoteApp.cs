using Aplicacion.Modelos;
using Aplicacion.Utils;
using AutoMapper;
using Dominio.Modelos;
using Dominio.Modelos.Entidades;
using Dominio.Repositorios;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.Admin
{
    public class ProductoProveedorLoteApp : IProductoProveedorLoteApp
    {
        private readonly IMapper _mapper;
        private readonly ILogger<ProductoProveedorLoteApp> _logger;
        private readonly IProductoProveedorLoteRepositorio _repo;

        public ProductoProveedorLoteApp(
            IMapper mapper,
            ILogger<ProductoProveedorLoteApp> logger,
            IProductoProveedorLoteRepositorio repo)
        {
            _mapper = mapper;

            _logger = logger;
            _repo = repo;
        }

        public async Task<List<ProductoProveedorLoteDto>> GetPorProductoAsync(int idProducto, CancellationToken ct = default)
        {
            _logger.LogsInit("App", "GetPorProducto", new { idProducto });

            var entidades = await _repo.ObtenerPorProductoAsync(idProducto, ct);
            var result = _mapper.Map<List<ProductoProveedorLoteDto>>(entidades);
            _logger.LogsEnd("App", "GetPorProducto", result);
            return result;
        }

        public async Task<ProductoProveedorLoteDto?> GetPorIdAsync(int idProductoProveedorLote, CancellationToken ct = default)
        {
            _logger.LogsInit("App", "GetPorId", new { idProductoProveedorLote });

            var entidad = await _repo.ObtenerPorIdAsync(idProductoProveedorLote, ct);

            if (entidad == null)
                throw new CustomException(TipoErrorEnum.NO_ENCONTRADO, "Lote/Proveedor no encontrado.");
            var dto = _mapper.Map<ProductoProveedorLoteDto>(entidad);
            _logger.LogsEnd("App", "GetPorId", dto);
            return dto;
        }

        public async Task<RespuestaDto<int>> CrearAsync(ProductoProveedorLoteCrearDto body, string? usuario, CancellationToken ct = default)
        {
            _logger.LogsInit("App", "Crear", body);

            var entidad = _mapper.Map<ProductoProveedorLote>(body);
            entidad.UsuarioCreacion = usuario;
            var id = await _repo.InsertarAsync(entidad, ct);

            if (id <= 0)
                throw new CustomException(TipoErrorEnum.SOLICITUD_INVALIDA, "No se pudo crear el lote del proveedor.");
            var resp = new RespuestaDto<int>
            {
                IsSuccess = true,
                Message = "Lote del proveedor creado correctamente.",
                Data = id
            };

            _logger.LogsEnd("App", "Crear", resp);
            return resp;
        }

        public async Task<RespuestaDto<bool>> ActualizarAsync(ProductoProveedorLoteActualizarDto body, string? usuario, CancellationToken ct = default)
        {
            _logger.LogsInit("App", "Actualizar", body);

            var existente = await _repo.ObtenerPorIdAsync(body.IdProductoProveedorLote, ct);
            if (existente == null)
                throw new CustomException(TipoErrorEnum.NO_ENCONTRADO, "Lote/Proveedor no encontrado.");

            var entidad = _mapper.Map<ProductoProveedorLote>(body);
            entidad.UsuarioModificacion = usuario;
            var ok = await _repo.ActualizarAsync(entidad, ct);

            if (!ok)
                throw new CustomException(TipoErrorEnum.SOLICITUD_INVALIDA, "No se pudo actualizar el lote del proveedor.");

            var resp = new RespuestaDto<bool>
            {
                IsSuccess = true,
                Message = "Lote del proveedor actualizado correctamente.",
                Data = true
            };
            _logger.LogsEnd("App", "Actualizar", resp);
            return resp;
        }
    }
}
