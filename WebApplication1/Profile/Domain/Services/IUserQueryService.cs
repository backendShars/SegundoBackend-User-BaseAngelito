using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Profile.Domain.Model.Queries;

namespace WebApplication1.Profile.Domain.Services;

public interface IUserQueryService
{
    Task<User?> Handle(GetUserByIdQuery query);
    Task<IEnumerable<User>> Handle(GetAllUsersQuery query); 
}