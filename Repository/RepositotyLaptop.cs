using Microsoft.EntityFrameworkCore;
using RepositoryLaptop.Models;

namespace RepositoryLaptop.Repository
{
    public class RepositotyLaptop : ILaptop
    {
        private readonly LapDbContext db;

        public RepositotyLaptop(LapDbContext context)
        {
            this.db = context;
        }
        public async Task<Laptop> AddAsync(Laptop lap)
        {
            await db.Laptops.AddAsync(lap);
            await db.SaveChangesAsync();
            return lap;
        }

        public async Task<Laptop> DeleteAsync(int id)
        {
            var lap = await db.Laptops.FindAsync(id);
            if(lap != null)
            {
                db.Laptops.Remove(lap);
                await db.SaveChangesAsync();
            }
            return lap;
        }

        public async Task<List<Laptop>> GetAllAsync()
        {
            return await db.Laptops.ToListAsync();
        }

        public async Task<Laptop> GetByIdAsync(int id)
        {
            return await db.Laptops.FindAsync(id);
        }

        public async Task<Laptop> UpdateAsync(int id, Laptop lap)
        {
            var existing = await db.Laptops.FindAsync(id);
            if (existing == null)
            {
                return null;
            }
            db.Entry(existing).CurrentValues.SetValues(lap);
            await db.SaveChangesAsync();
            return lap;
        }
    }
}
