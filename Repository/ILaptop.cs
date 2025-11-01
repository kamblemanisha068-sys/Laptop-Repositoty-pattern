using RepositoryLaptop.Models;

namespace RepositoryLaptop.Repository
{
    public interface ILaptop
    {
        Task<List<Laptop>> GetAllAsync();
        Task<Laptop> GetByIdAsync(int id);
        Task<Laptop> AddAsync(Laptop lap);
        Task<Laptop> UpdateAsync(int id, Laptop lap);
        Task<Laptop> DeleteAsync(int id);
    }
}
