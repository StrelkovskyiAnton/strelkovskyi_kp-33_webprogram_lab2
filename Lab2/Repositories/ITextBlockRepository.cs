using Lab2.Models;

namespace Lab2.Repositories
{
    public interface ITextBlockRepository
    {
        Task<IEnumerable<TextBlock>> GetAllAsync();
        Task<TextBlock?> GetByIdAsync(int id);
        Task AddAsync(TextBlock textBlock);
        Task UpdateAsync(TextBlock textBlock);
        Task DeleteAsync(TextBlock textBlock);
        Task DeleteAllAsync();
    }
}
