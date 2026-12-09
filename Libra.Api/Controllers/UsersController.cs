using Libra.Api.Authorization;
using Libra.Api.Contracts.Users;
using Libra.Application.Features.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly GetUserByIdHandler _getUserHandler;

        public UsersController(
            GetUserByIdHandler getUserHandler)
        {
            _getUserHandler = getUserHandler;
        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpGet("{id}")]
        public async Task<ActionResult<GetUserByIdResponse>> Get(int id, CancellationToken cancellationToken)
        {
            var query = new GetUserByIdQuery(id);

            var result = await _getUserHandler.HandleAsync(query, cancellationToken);

            var response = new GetUserByIdResponse(
                result.Name,
                result.Surname,
                result.Email,
                result.UserRole);

            return Ok(response);
        }


    }
}
