
// checks firtst wether the token is expired or about to expire before sending a refresh request to server

namespace SkillSnap.Client.Services
{
    public class RefreshTokenService
    {
        private readonly AuthStateProvider _authProvider;
        private readonly IAuthService _authService;

        public RefreshTokenService(AuthStateProvider authProvider, IAuthService authService)
        {
            _authProvider = authProvider;
            _authService = authService;
        }

        public async Task<string> TryRefreshToken()
        {
            // use the AuthStateProvider object to extract the user’s authentication state with the GetAuthenticationStateAsync method
            var authState = await _authProvider.GetAuthenticationStateAsync();

            //From the authState variable of type AuthenticationState, we can extract the ClaimsPrincipal object by using the User property
            var user = authState.User;

            // extract the expiry claim in the exp variable and convert it to the DateTimeOffset type inside the expTime variable
            var exp = user.FindFirst(c => c.Type.Equals("exp")).Value;
            var expTime = DateTimeOffset.FromUnixTimeSeconds(Convert.ToInt64(exp));

            // get the current date in the timeUTC variable
            var timeUTC = DateTime.UtcNow;

            // If the result in minutes is less than equal to two, we want to execute the RefreshToken method
            var diff = expTime - timeUTC;
            if (diff.TotalMinutes <= 2)
                return await _authService.RefreshToken();

            return string.Empty;
        }
    }
}
