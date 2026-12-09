using Libra.Api.Authorization;
using Libra.Api.Contracts.BookSubCategories;
using Libra.Api.Contracts.Common;
using Libra.Application.Features.BookSubCategories.Create;
using Libra.Application.Features.BookSubCategories.Delete;
using Libra.Application.Features.BookSubCategories.GetAll;
using Libra.Application.Features.BookSubCategories.GetById;
using Libra.Application.Features.BookSubCategories.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Controllers
{
    [Route("api/book-sub-categories")]
    [ApiController]
    public class BookSubCategoriesController : ControllerBase
    {
        private readonly CreateBookSubCategoryHandler _createHandler;
        private readonly GetBookSubCategoryByIdHandler _getByIdHandler;
        private readonly GetBookSubCategoriesHandler _getAllHandler;
        private readonly UpdateBookSubCategoryHandler _updateHandler;
        private readonly DeleteBookSubCategoryHandler _deleteHandler;

        public BookSubCategoriesController(
            CreateBookSubCategoryHandler createHandler,
            GetBookSubCategoryByIdHandler getByIdHandler,
            GetBookSubCategoriesHandler getAllHandler,
            UpdateBookSubCategoryHandler updateHandler,
            DeleteBookSubCategoryHandler deleteHandler)
        {
            _createHandler = createHandler;
            _getByIdHandler = getByIdHandler;
            _getAllHandler = getAllHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        /// <summary>Yeni bir kitap alt kategorisi oluşturur.</summary>
        [ProducesResponseType(typeof(CreateBookSubCategoryResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost]
        public async Task<ActionResult<CreateBookSubCategoryResponse>> Create(CreateBookSubCategoryRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBookSubCategoryCommand(request.Name, request.Slug, request.BookMainCategoryId);
            int id = await _createHandler.HandleAsync(command, cancellationToken);
            var response = new CreateBookSubCategoryResponse(id);
            return CreatedAtAction(nameof(GetById), new { id }, response);
        }

        /// <summary>Belirtilen kimliğe sahip alt kategoriyi getirir.</summary>
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GetBookSubCategoryByIdResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var query = new GetBookSubCategoryByIdQuery(id);
            var result = await _getByIdHandler.HandleAsync(query, cancellationToken);

            var response = new GetBookSubCategoryByIdResponse(
                result.Id,
                result.Name, result.Slug,
                result.CreatedAtUtc,
                result.UpdatedAtUtc,
                result.BookMainCategoryId,
                result.MainCategoryName);

            return Ok(response);
        }

        /// <summary>Alt kategorileri sayfalama, arama ve sıralama seçenekleriyle listeler.</summary>
        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PagedResponse<BookSubCategoryListItemResponse>>> GetAll([FromQuery] GetBookSubCategoriesRequest request, CancellationToken cancellationToken)
        {
            var query = new GetBookSubCategoriesQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.Sort,
                request.Direction);

            var result = await _getAllHandler.HandleAsync(query, cancellationToken);

            var items = result.Items.Select(category => new BookSubCategoryListItemResponse(
            category.Id,
            category.Name,
            category.Slug,
            category.CreatedAtUtc,
            category.UpdatedAtUtc,
            category.BookMainCategoryId,
            category.BookMainCategoryName)).ToList();

            var response = new PagedResponse<BookSubCategoryListItemResponse>(
                items,
                result.PageNumber,
                result.PageSize,
                result.TotalCount,
                result.TotalPages,
                result.HasPreviousPage,
                result.HasNextPage);

            return Ok(response);
        }

        /// <summary>Belirtilen alt kategoriyi günceller.</summary>
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/problem+json")]
        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Update(int id, UpdateBookSubCategoryRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBookSubCategoryCommand(id, request.Name, request.Slug, request.BookMainCategoryId);
            await _updateHandler.HandleAsync(command, cancellationToken);
            return NoContent();
        }

        /// <summary>Belirtilen alt kategoriyi siler.</summary>
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/problem+json")]
        [Authorize(Roles = RoleNames.Admin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteBookSubCategoryCommand(id);
            await _deleteHandler.HandleAsync(command, cancellationToken);
            return NoContent();
        }
    }
}
