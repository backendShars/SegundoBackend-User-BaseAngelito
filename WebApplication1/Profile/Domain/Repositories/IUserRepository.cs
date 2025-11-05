using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Shared.Domain.Repositories;

namespace WebApplication1.Profile.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{ }