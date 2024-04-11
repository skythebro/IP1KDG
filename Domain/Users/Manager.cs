namespace Domain.Users;

public class Manager : Account
{
    public string _organisation { get; set; }

    public Manager(){}
    
    public Manager(string userName, string password, string email, bool verified, string role, string organisation) : base(userName, password, email, verified, role)
    {
        _organisation = organisation;
    }
}