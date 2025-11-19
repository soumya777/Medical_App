using ABC_Medical_API.Model;
using ABC_Medical_API.Repositories;

namespace ABC_Medical_API.Services
{
    public class MedicineService : IMedicineService
    {
        private readonly IMedicineRepository _repository;
        private readonly ILogger<MedicineService> _logger;

        public MedicineService(IMedicineRepository repository, ILogger<MedicineService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<IEnumerable<Medicine>> GetAllMedicinesAsync()
        {
            _logger.LogInformation("Fetching all medicines from repository");
            return await _repository.GetAllAsync();
        }

        public async Task<Medicine?> GetMedicineByIdAsync(int id)
        {
            _logger.LogInformation("Fetching medicine with ID: {MedicineId}", id);
            var medicine = await _repository.GetByIdAsync(id);

            if (medicine == null)
            {
                _logger.LogWarning("Medicine with ID {MedicineId} not found", id);
            }

            return medicine;
        }

        public async Task<Medicine> CreateMedicineAsync(Medicine medicine)
        {
            _logger.LogInformation("Creating new medicine: {MedicineName}", medicine.FullName);

            if (string.IsNullOrWhiteSpace(medicine.FullName))
            {
                throw new ArgumentException("Medicine name is required");
            }

            if (medicine.Price < 0)
            {
                throw new ArgumentException("Price cannot be negative");
            }

            var createdMedicine = await _repository.AddAsync(medicine);
            _logger.LogInformation("Medicine created successfully with ID: {MedicineId}", createdMedicine.Id);

            return createdMedicine;
        }
    }
}