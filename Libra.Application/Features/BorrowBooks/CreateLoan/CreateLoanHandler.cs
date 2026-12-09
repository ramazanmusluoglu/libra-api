using FluentValidation;
using FluentValidation.Results;
using Libra.Application.Abstractions.Persistence;
using Libra.Application.Common.Exceptions;
using Libra.Domain.Entities;

namespace Libra.Application.Features.BorrowBooks.CreateLoan
{
    public sealed class CreateLoanHandler
    {
        private readonly IBorrowBookRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IValidator<CreateLoanCommand> _validator;
        private readonly IUserRepository _userRepository;
        private readonly IBookRepository _bookRepository;

        public CreateLoanHandler(
            IBorrowBookRepository repository,
            IUnitOfWork unitOfWork,
            IValidator<CreateLoanCommand> validator,
            IUserRepository userRepository,
            IBookRepository bookRepository)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _validator = validator;
            _userRepository = userRepository;
            _bookRepository = bookRepository;
        }

        public async Task<int> HandleAsync(CreateLoanCommand command, CancellationToken cancellationToken)
        {
            await _validator.ValidateAndThrowAsync(command, cancellationToken);

            var user = await _userRepository.GetById(command.UserId, cancellationToken);

            if (user == null)
                throw new NotFoundException($"'{command.UserId}' kimliğine sahip kullanıcı bulunamadı");

            if (user.Role != Domain.Enums.UserRole.Member)
                throw new ValidationException(
                    [new ValidationFailure(nameof(command.UserId), "Sadece kütüphane üyeleri ödünç kitap alabilir.")]);

            var book = await _bookRepository.GetByIdAsync(command.BookId, cancellationToken);

            if (book == null)
                throw new NotFoundException($"{command.BookId}' kimliğine sahip kitap bulunamadı.");

            var activeBorrowBook = await _repository.GetActiveLoanByBookIdAsync(command.BookId, cancellationToken);

            if (activeBorrowBook != null)
            {
                throw new ConflictException($"'{book.Name}' kitabını, '{activeBorrowBook.User.FirstName} {activeBorrowBook.User.LastName}' kullanıcısı ödünç aldı. " +
                    $"Geri iade tarihi: {activeBorrowBook.DueDate.ToString("dd.MM.yyyy")}");
            }

            var userBorrowedBooks = await _repository.GetActiveLoansByUserIdAsync(command.UserId, cancellationToken);
            if (userBorrowedBooks.Count() >= 2)
            {
                var barrowedBooks = string.Join(
                    " | ",
                    userBorrowedBooks.Select(p =>
                    $"{p.Book.Name} - Son Teslim tarihi: {p.DueDate.ToString("dd.MM.yyyy")}"));


                throw new ValidationException(
                    [new ValidationFailure(nameof(command.UserId), $"{user.FirstName} {user.LastName} kullanıcının ödünç aldığı 2 kitap bulunuyor." +
                    $"Bu kitaplardan birini teslim etmeden yeni bir kitabı ödünç alamaz. Kitaplar: {barrowedBooks}")]);
            }
            var borrowBook = new BorrowBook(
                command.UserId,
                command.BookId,
                Domain.Enums.LoanStatu.Borrowed,
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(14),
                null);

            _repository.Create(borrowBook);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return borrowBook.Id;

        }


    }
}
