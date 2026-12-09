using Libra.Api.Authorization;
using Libra.Api.Contracts.Authors;
using Libra.Api.Contracts.Common;
using Libra.Application.Features.Authors.Create;
using Libra.Application.Features.Authors.Delete;
using Libra.Application.Features.Authors.GetAll;
using Libra.Application.Features.Authors.GetById;
using Libra.Application.Features.Authors.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Controllers
{
    [Route("api/authors")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly CreateAuthorHandler _createHandler;
        private readonly GetByIdAuthorHandler _getByIdHandler;
        private readonly GetAuthorsHandler _getAuthorsHandler;
        private readonly UpdateAuthorHandler _updateHandler;
        private readonly DeleteAuthorHandler _deleteHandler;

        public AuthorsController(
            CreateAuthorHandler createHandler,
            GetByIdAuthorHandler getByIdHandler,
            GetAuthorsHandler getAuthorsHandler,
            UpdateAuthorHandler updateHandler,
            DeleteAuthorHandler deleteHandler)
        {
            _createHandler = createHandler;
            _getByIdHandler = getByIdHandler;
            _getAuthorsHandler = getAuthorsHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost]
        public async Task<ActionResult<CreateAuthorResponse>> Create(CreateAuthorRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateAuthorCommand(
                request.Name,
                request.Surname,
                request.Slug,
                request.Biography);

            var result = await _createHandler.HandleAsync(command, cancellationToken);

            var response = new CreateAuthorResponse(result);

            return CreatedAtAction(nameof(GetById), new { id = result }, response);

        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<GetByIdAuthorResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var query = new GetByIdAuthorQuery(id);

            var result = await _getByIdHandler.HandleAsync(query, cancellationToken);

            var response = new GetByIdAuthorResponse(
                result.Name,
                result.Surname,
                result.Slug,
                result.Biography,
                result.CreatedAtUtc,
                result.UpdatedAtUtc);

            return Ok(response);

        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<GetAuthorsListItemResponse>> GetAll([FromQuery] GetAuthorsRequest request, CancellationToken cancellationToken)
        {
            var query = new GetAuthorsQuery(
                            request.PageNumber,
                            request.PageSize,
                            request.Search,
                            request.Sort,
                            request.Direction);

            var result = await _getAuthorsHandler.HandleAsync(query, cancellationToken);

            var items = result.Items.Select(author =>
                    new GetAuthorsListItemResponse(
                        author.Name,
                        author.Surname,
                        author.Slug,
                        author.Biography,
                        author.CreatedAtUtc,
                        author.UpdatedAtUtc)).ToList();

            var response = new PagedResponse<GetAuthorsListItemResponse>(
                    items,
                    result.PageNumber,
                    result.PageSize,
                    result.TotalCount,
                    result.TotalPages,
                    result.HasPreviousPage,
                    result.HasNextPage);

            return Ok(response);

        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateAuthorRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateAuthorCommand(
                id,
                request.Name,
                request.Surname,
                request.Slug,
                request.Biography);

            await _updateHandler.HandleAsync(command, cancellationToken);

            return NoContent();

        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteAuthorCommand(id);

            await _deleteHandler.HandleAsync(command, cancellationToken);

            return NoContent();

        }

    }
}
