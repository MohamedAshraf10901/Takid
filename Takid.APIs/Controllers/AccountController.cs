using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Takid.APIs.Dtos.Auth;
using Takid.APIs.Errors;
using Takid.Core.Entities.Identity;
using Takid.Core.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Takid.APIs.Controllers;

[ApiController]
[Route("api/account")]
public class AccountController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
        ITokenService tokenService, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _roleManager = roleManager;
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login(LoginDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null) return Unauthorized(new ApiResponse(401, "Invalid email or password"));

        var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
        if (!result.Succeeded) return Unauthorized(new ApiResponse(401, "Invalid email or password"));

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? "Guard";
        var token = await _tokenService.CreateTokenAsync(user, role);

        return Ok(new UserDto { DisplayName = user.DisplayName, Email = user.Email!, Token = token, Role = role });
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterDto dto)
    {
        if (await _userManager.FindByEmailAsync(dto.Email) != null)
            return BadRequest(new ApiResponse(400, "Email already in use"));

        var user = new AppUser
        {
            DisplayName = dto.DisplayName,
            Email = dto.Email,
            UserName = dto.Email,
            GuardId = dto.GuardId
        };

        var result = await _userManager.CreateAsync(user, dto.Password);
        if (!result.Succeeded) return BadRequest(new ApiValidationErrorResponse
        {
            Errors = result.Errors.Select(e => e.Description)
        });

        var role = dto.Role == "Admin" ? "Admin" : "Guard";
        await _userManager.AddToRoleAsync(user, role);

        var token = await _tokenService.CreateTokenAsync(user, role);
        return Ok(new UserDto { DisplayName = user.DisplayName, Email = user.Email!, Token = token, Role = role });
    }
}
