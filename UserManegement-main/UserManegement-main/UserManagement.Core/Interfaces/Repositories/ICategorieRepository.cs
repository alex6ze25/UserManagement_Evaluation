using UserManagement.Core.Entities;
using UserManagement.Core.Interfaces.Repositories;

public interface ICategorieRepository : IGenericRepository<Categorie>
{
    Task<IEnumerable<Categorie>> GetAllActiveAsync();
}
