using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Profile.Domain.Repositories;
using WebApplication1.Shared.Infrastructure.Persistence.EFC.Configuration;
using WebApplication1.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace WebApplication1.Profile.Infrastructure.Persistence.EFC.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }
}