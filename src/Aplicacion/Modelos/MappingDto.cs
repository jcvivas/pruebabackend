using Aplicacion.Modelos;
using Aplicacion.Modelos;
using AutoMapper;
using Dominio.Modelos.Entidades;

namespace Aplicacion.Mapping;

public class MappingDto : Profile
{
    public MappingDto()
    {
        
        CreateMap<Categoria, CategoriaDto>().ReverseMap();
        CreateMap<CategoriaCrearDto, Categoria>();
        CreateMap<CategoriaActualizarDto, Categoria>();

        CreateMap<Producto, ProductoDto>().ReverseMap();
        CreateMap<ProductoCrearDto, Producto>();
        CreateMap<ProductoActualizarDto, Producto>();

        CreateMap<Proveedor, ProveedorDto>().ReverseMap();
        CreateMap<ProveedorCrearDto, Proveedor>();
        CreateMap<ProveedorActualizarDto, Proveedor>();

        CreateMap<ProductoProveedorLote, OfertaDto>().ReverseMap();
        CreateMap<OfertaCrearDto, ProductoProveedorLote>();
        CreateMap<OfertaActualizarDto, ProductoProveedorLote>();
        CreateMap<ProductoProveedorLote, ProductoProveedorLoteDto>()
            .ForMember(d => d.CodigoProducto, opt => opt.Ignore())
            .ForMember(d => d.NombreProducto, opt => opt.Ignore())
            .ForMember(d => d.CodigoProveedor, opt => opt.Ignore())
            .ForMember(d => d.NombreProveedor, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(e => e.NumeroLoteNormalizado, opt => opt.Ignore())
            .ForMember(e => e.VersionFila, opt => opt.Ignore())
            .ForMember(e => e.Producto, opt => opt.Ignore())
            .ForMember(e => e.Proveedor, opt => opt.Ignore())
            .ForMember(e => e.Movimientos, opt => opt.Ignore());

        CreateMap<ProductoProveedorLoteCrearDto, ProductoProveedorLote>()
            .ForMember(e => e.IdProductoProveedorLote, opt => opt.Ignore())
            .ForMember(e => e.NumeroLoteNormalizado, opt => opt.Ignore())
            .ForMember(e => e.VersionFila, opt => opt.Ignore())
            .ForMember(e => e.Producto, opt => opt.Ignore())
            .ForMember(e => e.Proveedor, opt => opt.Ignore())
            .ForMember(e => e.Movimientos, opt => opt.Ignore())
            .ForMember(e => e.FechaCreacionUtc, opt => opt.Ignore())
            .ForMember(e => e.FechaModificacionUtc, opt => opt.Ignore())
            .ForMember(e => e.UsuarioCreacion, opt => opt.Ignore())
            .ForMember(e => e.UsuarioModificacion, opt => opt.Ignore());

        CreateMap<ProductoProveedorLoteActualizarDto, ProductoProveedorLote>()
            .ForMember(e => e.NumeroLoteNormalizado, opt => opt.Ignore())
            .ForMember(e => e.VersionFila, opt => opt.Ignore())
            .ForMember(e => e.Producto, opt => opt.Ignore())
            .ForMember(e => e.Proveedor, opt => opt.Ignore())
            .ForMember(e => e.Movimientos, opt => opt.Ignore())
            .ForMember(e => e.FechaCreacionUtc, opt => opt.Ignore())
            .ForMember(e => e.FechaModificacionUtc, opt => opt.Ignore())
            .ForMember(e => e.UsuarioCreacion, opt => opt.Ignore())
            .ForMember(e => e.UsuarioModificacion, opt => opt.Ignore());

    }
}
