using ABC_Medical_API.Model;

namespace ABC_Medical_API.Services
{
    public interface IMedicineService
    {
        Task<IEnumerable<Medicine>> GetAllMedicinesAsync();
        Task<Medicine?> GetMedicineByIdAsync(int id);
        Task<Medicine> CreateMedicineAsync(Medicine medicine);
    }
}
