namespace GLMS_Frontend.Authentication
{
    public class TokenHandler:DelegatingHandler
    {
        //automatically attaches a jwt token to api requests
        private readonly TokenAuthentication _tokenAuthentication;
        public TokenHandler(TokenAuthentication tokenAuthentication)
        {
            _tokenAuthentication = tokenAuthentication;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (_tokenAuthentication.IsAuthenticated) //checking if user is authenticated first
            {
                //injecting the jwt token
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenAuthentication.Token);
            }

            return await base.SendAsync(request, cancellationToken); //passing on the request
        }
    }
}
