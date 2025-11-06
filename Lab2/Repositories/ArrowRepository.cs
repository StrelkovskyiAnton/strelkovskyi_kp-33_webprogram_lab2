using Lab2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Repositories
{
    public class ArrowRepository : IArrowRepository
    {
        private readonly AppDbContext _context;

        public ArrowRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Arrow>> GetAllAsync() => await _context.Arrows.ToListAsync();

        public async Task<Arrow?> GetByIdAsync(int id) => await _context.Arrows.FindAsync(id);

        public async Task AddAsync(Arrow arrow)
        {
            _context.Arrows.Add(arrow);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Arrow arrow)
        {
            _context.Arrows.Update(arrow);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Arrow arrow)
        {
            _context.Arrows.Remove(arrow);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllAsync()
        {
            _context.Arrows.ExecuteDelete();
            await _context.SaveChangesAsync();
        }
    }

}
