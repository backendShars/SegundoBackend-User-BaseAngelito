using WebApplication1.Profile.Domain.Model.Commands;
using WebApplication1.Profile.Interfaces.REST.Resources;

namespace WebApplication1.Profile.Interfaces.REST.Transform;

public static class UpdateUserCommandFromResourceAssembler
{
    public static UpdateUserCommand ToCommandFromResource (UpdateUserResource r) => new (r.Id, r.Name, r.Email);
}