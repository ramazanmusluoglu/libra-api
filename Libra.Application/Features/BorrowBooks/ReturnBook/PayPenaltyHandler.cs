using FluentValidation;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;

namespace Libra.Application.Features.BorrowBooks.ReturnBook
{
    public sealed class PayPenaltyHandler
    {
        private readonly IBorrowBookRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<PayPenaltyCommand> _validator;

        public PayPenaltyHandler(
            IBorrowBookRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<PayPenaltyCommand> validator)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
        }

        public async Task HandleAsync(PayPenaltyCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var borrowBook = await _repository.GetByIdAsync(command.BorrowId, cancellationToken);

            if (borrowBook == null)
                throw new NotFoundException($"'{command.BorrowId}' İade Kimliğine Sahip Kayıt Bulunamadı.");

            if (borrowBook.PenaltyPaidAmount <= 0)
                throw new ConflictException("Bu İade Kimliğine Ait Ceza Kaydı Bulunamadı");

            borrowBook.PenaltyPaid();
            await _unitOfWork.SaveChangesAsync(cancellationToken);

        }


    }
}
