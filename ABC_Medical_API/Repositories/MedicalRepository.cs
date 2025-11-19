using ABC_Medical_API.Model;
using System.Text.Json;

namespace ABC_Medical_API.Repositories
{
    public class MedicineRepository : IMedicineRepository
    {
        private readonly string _jsonFilePath;
        private readonly ILogger<MedicineRepository> _logger;
        private readonly SemaphoreSlim _fileLock = new(1, 1);

        public MedicineRepository(IWebHostEnvironment environment, ILogger<MedicineRepository> logger)
        {
            _logger = logger;
            _jsonFilePath = Path.Combine(environment.ContentRootPath, "Data", "medicines.json");

            var directory = Path.GetDirectoryName(_jsonFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
                _logger.LogInformation("Created Data directory at: {Directory}", directory);
            }

            InitializeJsonFile();
        }

        private void InitializeJsonFile()
        {
            if (!File.Exists(_jsonFilePath))
            {
                var initialData = new List<Medicine>
                {
                    new Medicine
                    {
                        Id = 1,
                        FullName = "TestMedicine1",
                        Brand = "PharmaCorp",
                        Price = 5.99m,
                        Quantity = 500,
                        Category = "Pain Relief",
                        Notes = "Effective pain reliever and fever reducer",
                        ExpiryDate = new DateOnly(2026, 12, 31)
                    },
                    new Medicine
                    {
                        Id = 2,
                        FullName = "Amoxicillin 250mg",
                        Brand = "MediLife",
                        Price = 12.50m,
                        Quantity = 200,
                        Category = "Antibiotic",
                        Notes = "Broad-spectrum antibiotic for bacterial infections",
                        ExpiryDate = new DateOnly(2026, 6, 30)
                    },
                    new Medicine
                    {
                        Id = 3,
                        FullName = "Ibuprofen 400mg",
                        Brand = "HealthPlus",
                        Price = 8.75m,
                        Quantity = 350,
                        Category = "Pain Relief",
                        Notes = "Anti-inflammatory and pain relief medication",
                        ExpiryDate = new DateOnly(2027, 3, 15)
                    },
                    new Medicine
                    {
                        Id = 4,
                        FullName = "Lisinopril 10mg",
                        Brand = "CardioMed",
                        Price = 15.00m,
                        Quantity = 150,
                        Category = "Blood Pressure",
                        Notes = "ACE inhibitor for high blood pressure",
                        ExpiryDate = new DateOnly(2026, 9, 20)
                    },
                    new Medicine
                    {
                        Id = 5,
                        FullName = "Cetirizine 10mg",
                        Brand = "AllerCare",
                        Price = 6.50m,
                        Quantity = 400,
                        Category = "Antihistamine",
                        Notes = "Relief from allergy symptoms",
                        ExpiryDate = new DateOnly(2027, 1, 10)
                    }
                };

                SaveToFile(initialData);
                _logger.LogInformation("Initialized medicines.json with sample data");
            }
        }

        private async Task<List<Medicine>> ReadFromFileAsync()
        {
            await _fileLock.WaitAsync();
            try
            {
                if (!File.Exists(_jsonFilePath))
                {
                    return new List<Medicine>();
                }

                var jsonString = await File.ReadAllTextAsync(_jsonFilePath);
                var medicines = JsonSerializer.Deserialize<List<Medicine>>(jsonString, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return medicines ?? new List<Medicine>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading medicines from JSON file");
                return new List<Medicine>();
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private async Task SaveToFileAsync(List<Medicine> medicines)
        {
            await _fileLock.WaitAsync();
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var jsonString = JsonSerializer.Serialize(medicines, options);
                await File.WriteAllTextAsync(_jsonFilePath, jsonString);
                _logger.LogInformation("Saved {Count} medicines to JSON file", medicines.Count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error writing medicines to JSON file");
                throw;
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private void SaveToFile(List<Medicine> medicines)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                var jsonString = JsonSerializer.Serialize(medicines, options);
                File.WriteAllText(_jsonFilePath, jsonString);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error writing medicines to JSON file");
                throw;
            }
        }
        public async Task<IEnumerable<Medicine>> GetAllAsync()
        {
            return await ReadFromFileAsync();
        }

        public async Task<Medicine?> GetByIdAsync(int id)
        {
            var medicines = await ReadFromFileAsync();
            return medicines.FirstOrDefault(m => m.Id == id);
        }

        public async Task<Medicine> AddAsync(Medicine medicine)
        {
            var medicines = await ReadFromFileAsync();
            medicine.Id = medicines.Any() ? medicines.Max(m => m.Id) + 1 : 1;
            medicines.Add(medicine);
            await SaveToFileAsync(medicines);
            return medicine;
        }

        public async Task<bool> ExistsAsync(int id)
        {
            var medicines = await ReadFromFileAsync();
            return medicines.Any(m => m.Id == id);
        }
    }
}