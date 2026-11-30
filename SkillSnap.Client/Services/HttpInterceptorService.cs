using System.Net.Http.Headers;
using Toolbelt.Blazor;

namespace SkillSnap.Client.Services
{
    public class HttpInterceptorService 
    {
        //contains four event handlers that enable us to control when the interception will happen
        private readonly HttpClientInterceptor _interceptor;
        private readonly RefreshTokenService _refreshTokenService;

        public HttpInterceptorService(HttpClientInterceptor interceptor, RefreshTokenService refreshTokenService)
        {
            _interceptor = interceptor;
            _refreshTokenService = refreshTokenService;
        }

        //register our event to the BeforeSendAsync event handler -> intercepts the HTTP request before sending it and fire the event
        public void RegisterEvent() => _interceptor.BeforeSendAsync += InterceptBeforeHttpAsync;


        public async Task InterceptBeforeHttpAsync(object sender, HttpClientInterceptorEventArgs e)
        {
            //first check the request URI of the intercepted request
            var absPath = e.Request.RequestUri.AbsolutePath; 

            //if the doesn’t contain token in the URI, we call the TryRefreshToken method
            if (!absPath.Contains("token") && !absPath.Contains("auth"))
            {
                var token = await _refreshTokenService.TryRefreshToken();
                if(!string.IsNullOrEmpty(token))
                {
                     //if method returns a refreshed token, we attach it to the current request before we let it move on towards the API
                    e.Request.Headers.Authorization = new AuthenticationHeaderValue("bearer", token);
                }
            }
        }

        // removes the event subscription from the event handler
        public void DisposeEvent() => _interceptor.BeforeSendAsync -= InterceptBeforeHttpAsync;
    }
}
