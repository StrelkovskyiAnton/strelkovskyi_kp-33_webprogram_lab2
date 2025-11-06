using Lab2.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab2.Repositories
{
    public class TextBlockRepository: ITextBlockRepository
    {
        private readonly AppDbContext _context;

        public TextBlockRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TextBlock>> GetAllAsync() => await _context.TextBlocks.ToListAsync();

        public async Task<TextBlock?> GetByIdAsync(int id) => await _context.TextBlocks.FindAsync(id);

        public async Task AddAsync(TextBlock textBlock)
        {
            _context.TextBlocks.Add(textBlock);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TextBlock textBlock)
        {
            _context.TextBlocks.Update(textBlock);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TextBlock textBlock)
        {
            _context.TextBlocks.Remove(textBlock);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllAsync()
        {
            _context.TextBlocks.ExecuteDelete();
            await _context.SaveChangesAsync();
        }
    }
}
