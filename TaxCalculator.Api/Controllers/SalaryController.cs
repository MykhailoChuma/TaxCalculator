using Microsoft.AspNetCore.Mvc;
using TaxCalculator.Application.DTO;
using TaxCalculator.Application.UseCases;

namespace TaxCalculator.Api.Controllers
{
   [ApiController]
   [Route("[controller]")]
   public class SalaryController : ControllerBase
   {

      private readonly ILogger<SalaryController> _logger;
      private readonly CalculateSalaryUseCase _useCase;

      public SalaryController(ILogger<SalaryController> logger, CalculateSalaryUseCase calculateSalaryUseCase)
      {
         _logger = logger;
         _useCase = calculateSalaryUseCase;
      }

      [HttpPost("Calculate")]
      public async Task<ActionResult<SalaryResponse>> Calculate([FromBody] SalaryRequest request)
      {
         var result = await _useCase.ExecuteAsync(request);
         return Ok(result);
      }
   }
}
