namespace Phygital.BL;

public interface ITokenService
{
    void SaveToken(string email, string token);
    Task<bool> ValidateTokenAsync(string email, string token);
}