using AutoMapper;
using RestobarApi.DTOs.Producto;
using RestobarApi.Models;
using RestobarApi.DTOs.Categoria;
using RestobarApi.DTOs.Mesa;


namespace RestobarApi.Mappings
{
    public class AutoMapperProfile : Profile
    {

        public AutoMapperProfile()
        {
            // Mapeos de Categoria (los que ya tenías)
            CreateMap<Categoria, CategoriaDTO>();
            CreateMap<CrearCategoriaDTO, Categoria>();


            CreateMap<CrearMesaDTO, Mesa>();

            // Mapeos de Producto
            CreateMap<Producto, ProductoDTO>()
                .ForMember(dest => dest.CategoriaNombre, opt => opt.MapFrom(src => src.Categoria!.Nombre));

            CreateMap<CrearProductoDTO, Producto>();

            // Mapeos de Mesa

            CreateMap<Mesa, MesaDTO>()
                // Convertimos el Enum a String para el Frontend
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()));

            // Añade esto debajo de tus otros mapeos
            CreateMap<Models.Usuario, DTOs.Usuario.UsuarioDTO>()
                .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => src.Rol!.Nombre));

            CreateMap<DTOs.Usuario.CrearUsuarioDTO, Models.Usuario>()
                .ForMember(dest => dest.PasswordHash, opt => opt.MapFrom(src => src.Password));
            

        }
    }
}