using GameShop_Api.Data;
using GameShop_Api.Data.GameShop_Api.Data;
using GameShop_Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GameShop_Api.Repositories
{
    public class BoothRepository
    {
        private readonly GameShopDbContext _context;

        public BoothRepository(GameShopDbContext context)
        {
            _context = context;
        }

        public async Task<List<Booth>> GetAllAsync()
        {
            return await _context.Booths
                .Include(b => b.CurrentSession)
                .ToListAsync();
        }

        public async Task<Booth?> GetByIdAsync(int id)
        {
            return await _context.Booths
                .Include(b => b.CurrentSession)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Booth> AddAsync(Booth booth)
        {
            _context.Booths.Add(booth);
            await _context.SaveChangesAsync();
            return booth;
        }

        public async Task<Session> AddSessionAsync(Session session)
        {
            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();
            return session;
        }

        public async Task UpdateAsync(Booth booth)
        {
            _context.Booths.Update(booth);
            await _context.SaveChangesAsync();
        }
    }
}
