using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Profile.Domain.Model.Commands;
using WebApplication1.Profile.Domain.Repositories;
using WebApplication1.Profile.Domain.Services;
using WebApplication1.Shared.Domain.Repositories;

namespace WebApplication1.Profile.Application.Internal.CommandServices;

public class UserCommandService (IUserRepository userRepository, IUnitOfWork unitOfWork) : IUserCommandService
{
    public async Task<User?> Handle(CreateUserCommand command)
    {
        var entity = new User(command);
        await userRepository.AddAsync(entity);
        await unitOfWork.CompleteAsync();
        return entity; 
    }

    public async Task<User?> Handle(UpdateUserCommand command)
    {
        var entity = await userRepository.FindByIdAsync(command.Id);
        if (entity == null) return null;
        entity.Name = command.Name; 
        entity.Email = command.Email;
        userRepository.Update(entity); 
        await unitOfWork.CompleteAsync();
        return entity;
    }
    
    public async Task<bool> HandleDelete(int id)
    {
        var entity = await userRepository.FindByIdAsync(id); 
        if (entity == null) return false;
        userRepository.Remove(entity); 
        await unitOfWork.CompleteAsync();
        return true;
    }
}