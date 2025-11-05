namespace WebApplication1.Profile.Domain.Model.Commands;

public record UpdateUserCommand(int Id, string Name, string Email);