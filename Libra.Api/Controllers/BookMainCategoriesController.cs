using Libra.Api.Authorization;
using Libra.Api.Contracts.BookMainCategories;
using Libra.Api.Contracts.Common;
using Libra.Application.Features.BookMainCategories.Create;
using Libra.Application.Features.BookMainCategories.Delete;
using Libra.Application.Features.BookMainCategories.GetAll;
using Libra.Application.Features.BookMainCategories.GetById;
using Libra.Application.Features.BookMainCategories.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Controllers
{
    [Route("api/book-main-categories")]
    [ApiController]
    public sealed class BookMainCategoriesController : ControllerBase
    {
        private readonly CreateBookMainCategoryHandler _createHandler;
        private readonly GetBookMainCategoryByIdHandler _getByIdHandler;
        private readonly GetBookMainCategoriesHandler _getAllHandler;
        private readonly UpdateBookMainCategoryHandler _updateHandler;
        private readonly DeleteBookMainCategoryHandler _deleteHandler;

        public BookMainCategoriesController(
            CreateBookMainCategoryHandler createHandler,
            GetBookMainCategoryByIdHandler getByIdHandler,
            GetBookMainCategoriesHandler getAllHandler,
            UpdateBookMainCategoryHandler updateHandler,
            DeleteBookMainCategoryHandler deleteHandler)
        {
            _createHandler = createHandler;
            _getByIdHandler = getByIdHandler;
            _getAllHandler = getAllHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        /// <summary>Yeni bir kitap ana kategorisi oluşturur.</summary>
        [ProducesResponseType(typeof(CreateBookMainCategoryResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost]
        public async Task<ActionResult<CreateBookMainCategoryResponse>> Create(CreateBookMainCategoryRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBookMainCategoryCommand(request.Name, request.Slug);
            int id = await _createHandler.HandleAsync(command, cancellationToken);
            var response = new CreateBookMainCategoryResponse(id);
            return CreatedAtAction(nameof(GetById), new { id }, response);
        }

        /// <summary>Belirtilen kimliğe sahip ana kategoriyi getirir.</summary>
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetBookMainCategoryByIdResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var query = new GetBookMainCategoryByIdQuery(id);
            var result = await _getByIdHandler.HandleAsync(query, cancellationToken);
            var response = new GetBookMainCategoryByIdResponse(result.Id, result.Name, result.Slug, result.CreatedAtUtc, result.UpdatedAtUtc);
            return Ok(response);
        }

        /// <summary>Ana kategorileri sayfalama, arama ve sıralama seçenekleriyle listeler.</summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PagedResponse<BookMainCategoryListItemResponse>>> GetAll([FromQuery] GetBookMainCategoriesRequest request, CancellationToken cancellationToken)
        {
            var query = new GetBookMainCategoriesQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.Sort,
                request.Direction);

            var result = await _getAllHandler.HandleAsync(query, cancellationToken);

            var items = result.Items.Select(category =>
                    new BookMainCategoryListItemResponse(
                        category.Id,
                        category.Name,
                        category.Slug)).ToList();

            var response = new PagedResponse<BookMainCategoryListItemResponse>(
                    items,
                    result.PageNumber,
                    result.PageSize,
                    result.TotalCount,
                    result.TotalPages,
                    result.HasPreviousPage,
                    result.HasNextPage);

            return Ok(response);
        }

        /// <summary>Belirtilen ana kategoriyi günceller.</summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateBookMainCategoryRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBookMainCategoryCommand(id, request.Name, request.Slug);
            await _updateHandler.HandleAsync(command, cancellationToken);
            return NoContent();
        }

        /// <summary>Belirtilen ana kategoriyi siler.</summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteBookMainCategoryCommand(id);
            await _deleteHandler.HandleAsync(command, cancellationToken);
            return NoContent();
        }

    }
}
