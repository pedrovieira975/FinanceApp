using FinanceApp.API.Application.Services;
using FinanceApp.API.API.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace FinanceApp.API.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly CompaniesService _companiesService;

        public CompaniesController(CompaniesService companiesService)
        {
            _companiesService = companiesService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCompanies()
        {
            var companies = await _companiesService.GetAllCompaniesAsync();
            return Ok(companies);
        }

        [HttpGet("{nif}")]
        public async Task<IActionResult> GetCompanyById(int nif)
        {
            var company = await _companiesService.GetCompanyByIdAsync(nif);
            if (company == null) return NotFound();
            return Ok(company);
        }

        [HttpPost]
        public async Task<IActionResult> AddCompany([FromBody] CompanyDTO dto)
        {
            try
            {
                var created = await _companiesService.AddCompanyAsync(dto);
                return CreatedAtAction(nameof(GetCompanyById), new { nif = created.Nif }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}