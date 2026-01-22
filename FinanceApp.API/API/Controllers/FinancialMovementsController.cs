using Microsoft.AspNetCore.Mvc;
using FinanceApp.API.Application.Services;
using FinanceApp.API.API.DTOs;

namespace FinanceApp.API.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinancialMovementsController : ControllerBase
    {
        private readonly FinancialMovementsService _financialMovementsService;

        public FinancialMovementsController(FinancialMovementsService financialMovementsService)
        {
            _financialMovementsService = financialMovementsService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllFinancialMovements()
        {
            var movements = await _financialMovementsService.GetAllFinancialMovementsAsync();
            return Ok(movements);
        }

        [HttpGet("{companyNif}")]
        public async Task<IActionResult> GetFinancialMovementsByCompanyNif(int companyNif)
        {
            var movement = await _financialMovementsService.GetFinancialMovementsByCompanyNifAsync(companyNif);
            if (movement == null) return NotFound();
            return Ok(movement);
        }

        [HttpPost]
        public async Task<IActionResult> AddFinancialMovement([FromBody] FinancialMovementDTO dto)
        {
            var addedMovement = await _financialMovementsService.AddFinancialMovementAsync(dto);
            return CreatedAtAction(nameof(GetFinancialMovementsByCompanyNif), new { companyNif = addedMovement.CompanyNif }, addedMovement);
        }
    }
}