using Libra.Api.Authorization;
using Libra.Api.Contracts.Books;
using Libra.Api.Contracts.Common;
using Libra.Application.Features.Books.Create;
using Libra.Application.Features.Books.Delete;
using Libra.Application.Features.Books.GetAll;
using Libra.Application.Features.Books.GetById;
using Libra.Application.Features.Books.Update;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly CreateBookHandler _createHandler;
        private readonly GetBookByIdHandler _byIdHandler;
        private readonly GetBooksHandler _getAllHandler;
        private readonly UpdateBookHandler _updateHandler;
        private readonly DeleteBookHandler _deleteHandler;

        public BooksController(
            CreateBookHandler createHandler,
            GetBookByIdHandler byIdHandler,
            GetBooksHandler GetAllHandler,
            UpdateBookHandler updateHandler,
            DeleteBookHandler deleteHandler)
        {
            _createHandler = createHandler;
            _byIdHandler = byIdHandler;
            _getAllHandler = GetAllHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost]
        public async Task<ActionResult<CreateBookResponse>> Create(CreateBookRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBookCommand(
                request.Name,
                request.Slug,
                request.BookSubCategoryId,
                request.AuthorId,
                request.Isbn,
                request.PageSize);

            var result = await _createHandler.HandleAsync(command, cancellationToken);

            var response = new CreateBookResponse(result);

            return CreatedAtAction(nameof(GetById), new { id = result }, response);
        }

        [AllowAnonymous]
        [HttpGet("{id}")]
        public async Task<ActionResult<GetBookByIdResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var query = new GetBookByIdQuery(id);

            var result = await _byIdHandler.HandleAsync(query, cancellationToken);

            var response = new GetBookByIdResponse(
                result.Id,
                result.Name,
                result.Slug,
                result.BookSubCategoryId,
                result.AuthorId,
                result.Isbn,
                result.PageSize,
                result.BookSubCategoryName,
                result.AuthorName,
                result.CreatedAtUtc,
                result.UpdatedAtUtc);

            return Ok(response);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<PagedResponse<GetBooksResponse>>> GetAll([FromQuery] GetBooksRequest request, CancellationToken cancellationToken)
        {
            var query = new GetBooksQuery(
                request.PageNumber,
                request.PageSize,
                request.Search,
                request.Sort,
                request.Direction);

            var result = await _getAllHandler.HandleAsync(query, cancellationToken);

            var items = result.Items.Select(book =>
            new GetBooksResponse(
                book.Id,
                book.Name,
                book.Slug,
                book.BookSubCategoryId,
                book.AuthorId,
                book.ISBN,
                book.PageSize,
                book.BookSubCategoryName,
                book.AuthorName,
                book.CreatedAtUtc,
                book.UpdatedAtUtc)).ToList();

            var response = new PagedResponse<GetBooksResponse>(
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
        public async Task<IActionResult> Update(int id, UpdateBookRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBookCommand(
                id,
                request.Name,
                request.Slug,
                request.BookSubCategoryId,
                request.AuthorId,
                request.Isbn,
                request.PageSize);

            await _updateHandler.HandleAsync(command, cancellationToken);

            return NoContent();

        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var command = new DeleteBookCommand(id);

            await _deleteHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }

    }
}
