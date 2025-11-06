using Lab2.Models;

namespace Lab2.Repositories
{
    public interface IArrowRepository
    {
        Task<IEnumerable<Arrow>> GetAllAsync();
        Task<Arrow?> GetByIdAsync(int id);
        Task AddAsync(Arrow arrow);
        Task UpdateAsync(Arrow arrow);
        Task DeleteAsync(Arrow arrow);
        Task DeleteAllAsync();
    }

}
