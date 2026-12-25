using Application.Interfaces.Services;
using Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Shared.Dtos;

namespace ExpenseTrackerAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryControllerr(ICategoryService service,
       IValidator<CreateCategoryRequest> createvalidator,
       IValidator<UpdateCategoryRequest> updateValidator
        
        ) : ApiBaseController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryRequest request)
        {
            var validationResult=await createvalidator.ValidateAsync(request);
            if (validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                return ValidationProblem(ModelState);
            }
            var result = await service.CreateCategoryAsync(CurrentUserId,request);
            if(result.StatusCode!=201)
                return StatusCode(result.StatusCode,result.Message);
            return  StatusCode(StatusCodes.Status201Created,result.Data);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await service.GetCategoriesAsync(CurrentUserId);
            return Ok(result.Data);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryRequest request)
        {
            var validationResult = await updateValidator.ValidateAsync(request);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                return ValidationProblem(ModelState);
            }
            var result = await service.UpdateCategoryAsync(CurrentUserId,id, request);
            if( result.StatusCode!=201)
                return StatusCode(result.StatusCode,result.Message);
            return Ok(result.Data);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await service.DeleteCategoryAsync(CurrentUserId, id);
            if (result.StatusCode != 200)
                return StatusCode(result.StatusCode, result.Message);

            return NoContent();
        }
    }
}
