using Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.Dtos;

namespace ExpenseTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseController(
  IExpenseService expenseService,
    IValidator<CreateExpenseRequest> createValidator, IValidator<UpdateExpenseRequest> updateValidator, IValidator<GetSummaryRequest> summaryValidator,
    IValidator<GetExpensesRequest> getValidator) : ApiBaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateExpenseRequest request)
        {
            var validationResult = await createValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                return ValidationProblem(ModelState);
            }

            var result = await expenseService.CreateExpenseAsync(CurrentUserId, request);
            if (result.StatusCode != 201)
                return StatusCode(result.StatusCode, result.Message);

            return StatusCode(StatusCodes.Status201Created, result.Data);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] GetExpensesRequest request)
        {
            var validationResult = await getValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                return ValidationProblem(ModelState);
            }

            var result = await expenseService.GetExpensesAsync(CurrentUserId, request);
            return Ok(result.Data);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await expenseService.GetExpenseByIdAsync(CurrentUserId, id);
            if (result.StatusCode != 200)
                return StatusCode(result.StatusCode, result.Message);

            return Ok(result.Data);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateExpenseRequest request)
        {
            var validationResult = await updateValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                return ValidationProblem(ModelState);
            }

            var result = await expenseService.UpdateExpenseAsync(CurrentUserId, id, request);
            if (result.StatusCode != 200)
                return StatusCode(result.StatusCode, result.Message);

            return Ok(result.Data);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await expenseService.DeleteExpenseAsync(CurrentUserId, id);
            if (result.StatusCode != 200)
                return StatusCode(result.StatusCode, result.Message);

            return NoContent();
        }
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] GetSummaryRequest request)
        {
            var validationResult = await summaryValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

                return ValidationProblem(ModelState);
            }

            var result = await expenseService.GetMonthlySummaryAsync(CurrentUserId, request);
            return Ok(result.Data);
        }
    }
}
