using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BorrowBooks.ReturnBook
{
    public sealed class ReturnBookHandler
    {
        private readonly IBorrowBookRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<ReturnBookCommand> _validator;

        public ReturnBookHandler(
            IBorrowBookRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<ReturnBookCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(ReturnBookCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var borrowBook = await _repository.GetActiveLoanByBookIdAsync(command.BookId, cancellationToken);

            if (borrowBook == null)
                throw new NotFoundException($"'{command.BookId}' Kitabına Ait Bir Kayıt Bulunamadı.");

            if (borrowBook.DueDate < DateTimeOffset.UtcNow && borrowBook.PenaltyPaidAmount == null)
            {
                int overdueDays = (int)((DateTimeOffset.UtcNow - borrowBook.DueDate).TotalDays);
                var penalytAmount = (overdueDays * 10);

                borrowBook.ReturnBook(penalytAmount);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                throw new ConflictException($"Kitabın İadesinin {overdueDays.ToString("n0")} Gün Geciktiği Tespit Edilmiştir. " +
                    $"Ödenmesi Gereken Ceza Tutarı: {penalytAmount.ToString("c2")}");

            }

            if (borrowBook.DueDate < DateTimeOffset.UtcNow && borrowBook.PenaltyPaidAmount != null && borrowBook.PenaltyPaidDate == null)
            {
                throw new ConflictException($"Kitabın İadesi Gecikmiştir ve {(borrowBook.PenaltyPaidAmount)?.ToString("c2")} Gecikme Cezası Ödenmemiştir." +
                    $"Gecikme Cezası Ödenmeden İade İşlemi Gerçekleştirilemez.");
            }

            borrowBook.ReturnBook(0);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        }
    }
}
