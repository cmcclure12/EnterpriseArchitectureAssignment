namespace GLMS_Frontend.Authentication
{
    public class TokenAuthentication
    {
        //public string? Token { get; private set; }
        private static string? _token;

        public void SetToken(string token)
        {
            _token = token;
        }

        public void ClearToken()
        {
            _token = null;
        }

        public string? Token => _token;

        public bool IsAuthenticated => !string.IsNullOrEmpty(_token);
    }
}
