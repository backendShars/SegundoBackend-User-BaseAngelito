using WebApplication1.Profile.Domain.Model.Commands;

namespace WebApplication1.Profile.Domain.Model.Aggregates;

public partial class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }

    protected User ()
    {
        Name = string.Empty;
        Email = string.Empty;
    }

    public User(string name, string email)
    {
        Name = name; 
        Email = email;
    }

    public User(CreateUserCommand command)
    {
        Name = command.Name; 
        Email = command.Email;
    }
}