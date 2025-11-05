using WebApplication1.Profile.Domain.Model.Aggregates;
using WebApplication1.Profile.Interfaces.REST.Resources;

namespace WebApplication1.Profile.Interfaces.REST.Transform;

public static class UserResourceFromEntityAssembler
{
    public static UserResource ToResourceFromEntity (User u) => new UserResource(u.Id, u.Name, u.Email);
}