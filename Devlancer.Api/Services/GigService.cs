using DevLancer.Api.Data;
using DevLancer.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevLancer.Api.Services
{
    public class GigService
    {
        private readonly ApplicationDbContext _db;

        public GigService(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Gig>> GetAllAsync()
        {
            return await _db.Gigs.Include(g => g.User).ToListAsync();
        }

        public async Task<Gig?> GetByIdAsync(int id)
        {
            return await _db.Gigs.Include(g => g.User).FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<Gig> CreateAsync(Gig gig)
        {
            _db.Gigs.Add(gig);
            await _db.SaveChangesAsync();
            return gig;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var gig = await _db.Gigs.FindAsync(id);
            if (gig == null) return false;
            _db.Gigs.Remove(gig);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}
