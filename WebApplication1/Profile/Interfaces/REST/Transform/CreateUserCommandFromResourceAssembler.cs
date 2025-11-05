using WebApplication1.Profile.Domain.Model.Commands;
using WebApplication1.Profile.Interfaces.REST.Resources;

namespace WebApplication1.Profile.Interfaces.REST.Transform;

public static class CreateUserCommandFromResourceAssembler
{
    public static CreateUserCommand ToCommandFromResource (CreateUserResource r) => new (r.Name, r.Email);
}