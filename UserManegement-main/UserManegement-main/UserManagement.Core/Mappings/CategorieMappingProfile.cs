using AutoMapper;
using UserManagement.Core.Entities;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;

namespace UserManagement.Core.Mappings
{
    public class CategorieMappingProfile : Profile
    {
        public CategorieMappingProfile()
        {
            
            CreateMap<Categorie, CategorieDto>();

           
            CreateMap<CreateCategorieDto, Categorie>()
                .ForMember(dest => dest.DateCreation, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Actif, opt => opt.MapFrom(src => true));

           
            CreateMap<UpdateCategorieDto, Categorie>()
                .ForAllMembers(opt => opt.Condition(
                    (src, dest, srcMember) => srcMember != null // ne met à jour que les champs non nuls
                ));
        }
    }
}
