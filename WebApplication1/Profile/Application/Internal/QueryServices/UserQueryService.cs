using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Profile.Domain.Model.Queries;
using WebApplication1.Profile.Domain.Repositories;
using WebApplication1.Profile.Domain.Services;

namespace WebApplication1.Profile.Application.Internal.QueryServices;

public class UserQueryService (IUserRepository userRepository) : IUserQueryService
{
    public async Task<User?> Handle(GetUserByIdQuery query) => await userRepository.FindByIdAsync(query.Id);
    public async Task<IEnumerable<User>> Handle(GetAllUsersQuery query) => await userRepository.ListAsync(); 
}