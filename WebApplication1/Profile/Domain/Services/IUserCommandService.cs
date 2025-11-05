using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Profile.Domain.Model.Commands;

namespace WebApplication1.Profile.Domain.Services;

public interface IUserCommandService
{
    Task<User?> Handle(CreateUserCommand command);
    Task<User?> Handle(UpdateUserCommand command);
    Task<bool> HandleDelete(int id); 
}