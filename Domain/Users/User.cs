namespace Domain.Users;

public class User : Account
{
    public User(){}
    public User(string userName, string password, string email, bool verified, string role) : base(userName, password, email, verified, role)
    {
    }
}