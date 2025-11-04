using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;

namespace UserManagement.Core.Interfaces.Repositories
{
    public interface IEvenementRepository : IGenericRepository<Evenement>
    {
        /// <summary>
        /// Récupère les événements par date
        /// </summary>
        Task<IEnumerable<Evenement>> GetByDateAsync(DateTime date);

        /// <summary>
        /// Récupère les événements d'une période
        /// </summary>
        Task<IEnumerable<Evenement>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);

        /// <summary>
        /// Récupère les événements par ville
        /// </summary>
        Task<IEnumerable<Evenement>> GetByVilleAsync(string ville);

        /// <summary>
        /// Recherche par statut (planifié, annulé, terminé)
        /// </summary>
        Task<IEnumerable<Evenement>> GetByStatutAsync(string statut);

        /// <summary>
        /// Recherche avec pagination et tri
        /// </summary>
        Task<(IEnumerable<Evenement> items, int totalCount)> SearchPagedAsync(
            string? searchTerm,
            DateTime? startDate,
            DateTime? endDate,
            int pageNumber,
            int pageSize,
            string? sortBy = "DateDebut",
            bool ascending = true);
    }
}
