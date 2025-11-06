using Lab2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Repositories
{
    public class FigureRepository: IFigureRepository
    {
        private readonly AppDbContext _context;

        public FigureRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Figure>> GetAllAsync() => await _context.Figures.ToListAsync();

        public async Task<Figure?> GetByIdAsync(int id) => await _context.Figures.FindAsync(id);

        public async Task AddAsync(Figure figure)
        {
            _context.Figures.Add(figure);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Figure figure)
        {
            _context.Figures.Update(figure);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Figure figure)
        {
            _context.Figures.Remove(figure);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllAsync()
        {
            _context.Figures.ExecuteDelete();
            await _context.SaveChangesAsync();
        }
    }
}
