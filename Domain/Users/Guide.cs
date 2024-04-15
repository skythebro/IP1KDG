namespace Domain.Users;

public class Guide : Account
{
    public Guide(){}
    public Guide(string userName, string password, string email, bool verified, string role) : base(userName, password, email, verified, role)
    {
    }
}