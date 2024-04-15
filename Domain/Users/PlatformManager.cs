namespace Domain.Users;

public class PlatformManager : Account
{
    public PlatformManager(){}
    
    
    public PlatformManager(string userName, string password, string email, bool verified, string role) : base(userName, password, email, verified, role)
    {
    }
}