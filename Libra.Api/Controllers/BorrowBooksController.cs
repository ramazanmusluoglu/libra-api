using Libra.Api.Authorization;
using Libra.Api.Contracts.BorrowBooks;
using Libra.Application.Features.BorrowBooks.CreateLoan;
using Libra.Application.Features.BorrowBooks.ReturnBook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libra.Api.Controllers
{
    [Route("api/borrow-books")]
    [ApiController]
    public class BorrowBooksController : ControllerBase
    {
        private readonly CreateLoanHandler _createLoanHandler;
        private readonly ReturnBookHandler _returnBookHandler;
        private readonly PayPenaltyHandler _payPenaltyHandler;

        public BorrowBooksController(
            CreateLoanHandler createLoanHandler,
            ReturnBookHandler returnBookHandler,
            PayPenaltyHandler payPenaltyHandler)
        {
            _createLoanHandler = createLoanHandler;
            _returnBookHandler = returnBookHandler;
            _payPenaltyHandler = payPenaltyHandler;
        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost]
        public async Task<ActionResult<CreateBorrowBookResponse>> CreateLoan(CreateBorrowBookRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateLoanCommand(
                request.UserId,
                request.BookId);

            var result = await _createLoanHandler.HandleAsync(command, cancellationToken);

            var response = new CreateBorrowBookResponse(result);

            return Ok(response);

        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost("return")]
        public async Task<IActionResult> ReturnBook(ReturnBookRequest request, CancellationToken cancellationToken)
        {
            var command = new ReturnBookCommand(request.BookId);

            await _returnBookHandler.HandleAsync(command, cancellationToken);

            return NoContent();
        }

        [Authorize(Roles = RoleNames.AdminOrLibrarian)]
        [HttpPost("pay-penalty")]
        public async Task<IActionResult> PayPenalty(PayPenaltyRequest request, CancellationToken cancellationToken)
        {
            var command = new PayPenaltyCommand(request.BorrowId);

            await _payPenaltyHandler.HandleAsync(command, cancellationToken);

            return NoContent();

        }

    }
}
