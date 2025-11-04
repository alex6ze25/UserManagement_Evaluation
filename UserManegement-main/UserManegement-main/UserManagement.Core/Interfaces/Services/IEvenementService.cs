using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.Entities;

namespace UserManagement.Core.Interfaces.Services
{
    public interface IEvenementService
    {
        // ========== CRUD de base ==========

        Task<Evenement?> GetEvenementByIdAsync(int id);
        Task<IEnumerable<Evenement>> GetAllEvenementsAsync();
        Task<Evenement> CreateEvenementAsync(Evenement evenement);
        Task<Evenement> UpdateEvenementAsync(int id, Evenement evenement);
        Task<bool> DeleteEvenementAsync(int id);

        // ========== Recherche spécifique ==========

        Task<IEnumerable<Evenement>> GetEvenementsByDateAsync(DateTime date);
        Task<IEnumerable<Evenement>> GetEvenementsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<Evenement>> GetEvenementsByVilleAsync(string ville);
        Task<IEnumerable<Evenement>> GetEvenementsByStatutAsync(string statut);

        // ========== Recherche avec pagination ==========

        Task<(IEnumerable<Evenement> items, int totalCount)> SearchEvenementsPagedAsync(
            string? searchTerm,
            DateTime? startDate,
            DateTime? endDate,
            int pageNumber,
            int pageSize,
            string? sortBy = "DateDebut",
            bool ascending = true
        );
    }
}
