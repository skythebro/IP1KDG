namespace Phygital.BL;

public class TokenService: ITokenService
{
    private readonly Dictionary<string, string> _tokens = new();

    public void SaveToken(string email, string token)
    {
        _tokens[email] = token;
    }

    public Task<bool> ValidateTokenAsync(string email, string token)
    {
        if (_tokens.TryGetValue(email, out var savedToken) && savedToken == token)
        {
            _tokens.Remove(email);
            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }
}