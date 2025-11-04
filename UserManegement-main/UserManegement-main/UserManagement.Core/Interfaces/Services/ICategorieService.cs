using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;

namespace UserManagement.Core.Interfaces
{
    public interface ICategorieService
    {
        Task<IEnumerable<CategorieDto>> GetAllAsync();
        Task<CategorieDto> GetByIdAsync(int id);
        Task<CategorieDto> CreateAsync(CreateCategorieDto dto);
        Task<CategorieDto> UpdateAsync(int id, UpdateCategorieDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
