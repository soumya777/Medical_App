using ABC_Medical_API.Model;

namespace ABC_Medical_API.Repositories
{
    public interface IMedicineRepository
    {
        Task<IEnumerable<Medicine>> GetAllAsync();
        Task<Medicine?> GetByIdAsync(int id);
        Task<Medicine> AddAsync(Medicine medicine);
        Task<bool> ExistsAsync(int id);
    }
}
