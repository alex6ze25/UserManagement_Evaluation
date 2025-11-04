using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Interfaces.Services
{
    public interface IAdresseService
    {
        // ========== CRUD de base ==========

        Task<Adresse?> GetAdresseByIdAsync(int id);
        Task<IEnumerable<Adresse>> GetAllAdressesAsync();
        Task<Adresse> CreateAdresseAsync(Adresse adresse);
        Task<Adresse> UpdateAdresseAsync(int id, Adresse adresse);
        Task<bool> DeleteAdresseAsync(int id);

        // ========== Recherche spécifique ==========

        Task<IEnumerable<Adresse>> GetAdressesByVilleAsync(string ville);
        Task<IEnumerable<Adresse>> GetAdressesByCodePostalAsync(string codePostal);
        Task<IEnumerable<Adresse>> GetAdressesByPaysAsync(string pays);

        // ========== Validation ==========

        Task<bool> AdresseExistsAsync(string rue, string ville, string codePostal, string pays);
    }
}
