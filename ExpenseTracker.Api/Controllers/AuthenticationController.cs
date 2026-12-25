using Application.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Shared.Dtos;

namespace ExpenseTrackerAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
    IAuthService authService,
    IValidator<SignupRequest> signupValidator,
    IValidator<LoginRequest> loginValidator,
    IValidator<RefreshTokenRequest> refreshTokenValidator

    ) : ControllerBase
{
    [HttpPost("signup")]
    public async Task<IActionResult> Register([FromBody] SignupRequest request)
    {
        var validationResult = await signupValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

            return ValidationProblem(ModelState);
        }

        var result = await authService.SignupAsync(request);
        if (result.StatusCode != 201)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var validationResult = await loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        var result = await authService.LoginAsync(request);
        if (result.StatusCode != 200)
            return BadRequest(result);
        return Ok(result.Data);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var validationResult = await refreshTokenValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            return ValidationProblem(ModelState);
        }
        var result = await authService.RefreshTokenAsync(request);
        if (result.StatusCode != 200)
            return BadRequest(result);
        return Ok(result.Data);
    }

    [HttpPost("Logout")]
    public async Task<IActionResult> LogoutAsync([FromBody] RefreshTokenRequest request)
    {
        var validationResult=await refreshTokenValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            foreach(var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return ValidationProblem(ModelState);
        }
        var result=await authService.LogoutAsync(request);
        return Ok(new {message=result.Message});
    }
}