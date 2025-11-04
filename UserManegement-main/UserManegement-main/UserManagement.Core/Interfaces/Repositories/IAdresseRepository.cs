using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.Entities ;
using UserManagement.Core.Interfaces.Repositories;

namespace UserManagement.Core.Interfaces.Repositories
{
    public interface IAdresseRepository : IGenericRepository<Adresse>
    {
        /// <summary>
        /// Recherche les adresses par ville
        /// </summary>
        Task<IEnumerable<Adresse>> GetByVilleAsync(string ville);

        /// <summary>
        /// Recherche les adresses par code postal
        /// </summary>
        Task<IEnumerable<Adresse>> GetByCodePostalAsync(string codePostal);

        /// <summary>
        /// Recherche les adresses par pays
        /// </summary>
        Task<IEnumerable<Adresse>> GetByPaysAsync(string pays);

        /// <summary>
        /// Vérifie si une adresse existe déjà (pour éviter les doublons)
        /// </summary>
        Task<bool> ExistsAsync(string rue, string ville, string codePostal, string pays);
    }
}
