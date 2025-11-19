using ABC_Medical_API.Model;
using ABC_Medical_API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABC_Medical_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MedicinesController : ControllerBase
    {
        private readonly IMedicineService _medicineService;
        private readonly ILogger<MedicinesController> _logger;

        public MedicinesController(IMedicineService medicineService, ILogger<MedicinesController> logger)
        {
            _medicineService = medicineService;
            _logger = logger;
        }

        /// <summary>
        /// Get all medicines
        /// </summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Medicine>>> GetMedicines()
        {
            _logger.LogInformation("GET request received for all medicines");
            var medicines = await _medicineService.GetAllMedicinesAsync();
            return Ok(medicines);
        }

        /// <summary>
        /// Get medicine by ID
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Medicine>> GetMedicine(int id)
        {
            _logger.LogInformation("GET request received for medicine with ID: {MedicineId}", id);

            var medicine = await _medicineService.GetMedicineByIdAsync(id);

            if (medicine == null)
            {
                return NotFound(new { message = $"Medicine with ID {id} not found" });
            }

            return Ok(medicine);
        }

        /// <summary>
        /// Add a new medicine
        /// </summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Medicine>> AddMedicine([FromBody] Medicine medicine)
        {
            _logger.LogInformation("POST request received to create medicine");

            if (medicine == null)
            {
                return BadRequest(new { message = "Medicine data is required" });
            }

            try
            {
                var createdMedicine = await _medicineService.CreateMedicineAsync(medicine);
                return CreatedAtAction(nameof(GetMedicine), new { id = createdMedicine.Id }, createdMedicine);
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "Validation error while creating medicine");
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}