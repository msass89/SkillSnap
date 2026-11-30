// code from https://code-maze.com/refresh-token-with-blazor-webassembly-and-asp-net-core-web-api/
using Microsoft.AspNetCore.Mvc;
using SkillSnap.Server.Models;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using SkillSnap.Shared;
using System.Security.Claims;


[Route("server/token")]
[ApiController]
public class TokenController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ITokenService _tokenService;

    public TokenController(UserManager<ApplicationUser> userManager, ITokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    // takes a refresh token and generates a new valid token before returning it to the user
    [HttpPost]
    [Route("refresh")]
    public async Task<IActionResult> Refresh([FromBody]RefreshTokenDto tokenDto)
    {
        //ensures, that there is a token provided inside the request body
        if (tokenDto == null)
            return BadRequest(new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = "Invalid client request" });
        

        var principal = _tokenService.GetPrincipalFromExpiredToken(tokenDto.Token);
        var userEmail = principal.FindFirst(ClaimTypes.Email)?.Value;

        if (userEmail == null)
            return BadRequest(new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = "Invalid client request" });

        var user = await _userManager.FindByEmailAsync(userEmail);

        // returns a bad request if the user is not found or the refresh token is not matching or the token has expired
        if (user == null || user.RefreshToken != tokenDto.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.Now)
            return BadRequest(new TokenResponseDto { IsAuthSuccessful = false, ErrorMessage = "Invalid client request" });

        var signingCredentials = _tokenService.GetSigningCredentials();
        var claims = await _tokenService.GetClaims(user);
        var tokenOptions = _tokenService.GenerateTokenOptions(signingCredentials, claims);
        var token = new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        user.RefreshToken = _tokenService.GenerateRefreshToken();

        await _userManager.UpdateAsync(user);

        return Ok(new TokenResponseDto { Token = token, RefreshToken = user.RefreshToken, IsAuthSuccessful = true });
    }
}