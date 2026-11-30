using Microsoft.AspNetCore.Mvc;
using SkillSnap.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using SkillSnap.Shared;


[ApiController]
[Route("server/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly ITokenService _tokenService;

    public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration, ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _tokenService = tokenService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync([FromBody] LoginRequestDto request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user == null)
            return Unauthorized(new TokenResponseDto { ErrorMessage = "Invalid Authentication" });

        var result = await _signInManager.PasswordSignInAsync(
                userName: user.UserName,
                password: request.Password,
                isPersistent: false,
                lockoutOnFailure: false
        );

        if (result.Succeeded)
        {
            var signingCredentials = _tokenService.GetSigningCredentials(); 
            var claims = await _tokenService.GetClaims(user); 
            var tokenOptions = _tokenService.GenerateTokenOptions(signingCredentials, claims);
            var token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
            //var token = await GenerateTokenString(user);

            //generates the refresh token
            user.RefreshToken = _tokenService.GenerateRefreshToken();
            user.RefreshTokenExpiryTime = DateTime.Now.AddDays(7);

            Console.WriteLine("Login refresh token " + user.RefreshToken);

            await _userManager.UpdateAsync(user); //saves the refresh token in the database

            return Ok(new TokenResponseDto { IsAuthSuccessful = true, Token = token, RefreshToken = user.RefreshToken });
        }
        else
            return Unauthorized(new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = "Invalid Authentication" });
    }

}
