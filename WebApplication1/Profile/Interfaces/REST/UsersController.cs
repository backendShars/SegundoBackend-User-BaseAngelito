using Microsoft.AspNetCore.Mvc;
using WebApplication1.Profile.Domain.Model.Queries;
using WebApplication1.Profile.Domain.Services;
using WebApplication1.Profile.Interfaces.REST.Resources;
using WebApplication1.Profile.Interfaces.REST.Transform;

namespace WebApplication1.Profile.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
public class UsersController (IUserCommandService userCommandService, IUserQueryService userQueryService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> CreateUser([FromBody] CreateUserResource c)
    {
        var cmd = CreateUserCommandFromResourceAssembler.ToCommandFromResource(c);
        var result = await userCommandService.Handle(cmd);
        if (result == null) return BadRequest();
        return CreatedAtAction(nameof(GetUserById), new { id = result.Id },
            UserResourceFromEntityAssembler.ToResourceFromEntity(result)); 
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult> GetUserById(int id)
    {
        var result = await userQueryService.Handle(new GetUserByIdQuery(id)); 
        if (result == null) return NotFound();
        return Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(result));
    }

    [HttpGet]
    public async Task<ActionResult> GetAllUsers()
    {
        var result = await userQueryService.Handle(new GetAllUsersQuery());
        var resources = result.Select(UserResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }

    [HttpPut]
    public async Task<ActionResult> UpdateUser([FromBody] UpdateUserResource c)
    {
        var cmd = UpdateUserCommandFromResourceAssembler.ToCommandFromResource(c);
        var result = await userCommandService.Handle(cmd);
        if (result == null) return NotFound();
        return Ok(UserResourceFromEntityAssembler.ToResourceFromEntity(result));
    }
   
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteUser(int id)
    {
        var result = await userCommandService.HandleDelete(id);
        if (!result) return NotFound();
        return NoContent();
    }
}






















