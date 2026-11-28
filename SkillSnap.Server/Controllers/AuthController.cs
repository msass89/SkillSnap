using Microsoft.AspNetCore.Mvc;
using SkillSnap.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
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

            await _userManager.UpdateAsync(user); //saves the refresh token in the database

            return Ok(new TokenResponseDto { IsAuthSuccessful = true, Token = token, RefreshToken = user.RefreshToken });
        }
        else
            return Unauthorized(new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = "Invalid Authentication" });
    }

    // private async Task<string> GenerateTokenString(ApplicationUser user)
    // {
        
    //     // var userRoles = await _userManager.GetRolesAsync(user);

    //     // var claims = new List<Claim>
    //     // {
    //     //     new Claim(ClaimTypes.NameIdentifier, user.Id),
    //     //     new Claim(JwtRegisteredClaimNames.Email, user.Email),
    //     //     new Claim(JwtRegisteredClaimNames.Name, user.FullName),
    //     //     new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    //     // };

    //     // foreach (var role in userRoles)
    //     // {
    //     //     claims.Add(new Claim(ClaimTypes.Role, role));
    //     // }

    //     // var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
    //     // var creds = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

    //     // var token = new JwtSecurityToken(
    //     //     issuer: _configuration["Jwt:Issuer"],
    //     //     audience: _configuration["Jwt:Audience"],
    //     //     claims: claims,
    //     //     expires: DateTime.Now.AddMinutes(30),
    //     //     signingCredentials: creds
    //     // );

    //     // var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

    //     // return await Task.FromResult(tokenString);
    // }
}
