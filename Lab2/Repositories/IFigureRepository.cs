using Lab2.Models;

namespace Lab2.Repositories
{
    public interface IFigureRepository
    {
        Task<IEnumerable<Figure>> GetAllAsync();
        Task<Figure?> GetByIdAsync(int id);
        Task AddAsync(Figure figure);
        Task UpdateAsync(Figure figure);
        Task DeleteAsync(Figure figure);
        Task DeleteAllAsync();
    }
}
