using Microsoft.AspNetCore.Mvc;
using TaxCalculator.Application.DTO;
using TaxCalculator.Application.Handlers;
using TaxCalculator.Application.UseCases;

namespace TaxCalculator.Api.Controllers
{
   [ApiController]
   [Route("[controller]")]
   public class SalaryController : ControllerBase
   {
      private readonly SalaryCalculatedHandler _handler;
      private readonly ILogger<SalaryController> _logger;
      private readonly SalaryCalculateUseCase _useCase;

      public SalaryController(ILogger<SalaryController> logger, SalaryCalculateUseCase calculateSalaryUseCase, SalaryCalculatedHandler handler)
      {
         _logger = logger;
         _useCase = calculateSalaryUseCase;
         _handler = handler;
      }

      [HttpPost("Calculate")]
      public async Task<ActionResult<SalaryResponse>> Calculate([FromBody] SalaryRequest request)
      {
         var result = await _useCase.ExecuteAsync(request);
         await _handler.Handle(2, result.AnnualGross);
         return Ok(result);
      }
   }
}
