using Microsoft.EntityFrameworkCore;
using UserManagement.Core.Entities;
using UserManagement.Data.Context;
using UserManagement.Data.Repositories;

public class CategorieRepository : GenericRepository<Categorie>, ICategorieRepository
{
    public CategorieRepository(ApplicationDbContext context) : base(context) { }

    public async Task<IEnumerable<Categorie>> GetAllActiveAsync()
    {
        return await _dbSet.Where(c => c.Actif).ToListAsync();
    }
}
