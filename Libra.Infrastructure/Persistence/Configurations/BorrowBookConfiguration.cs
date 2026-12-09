using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Libra.Infrastructure.Persistence.Configurations
{
    public sealed class BorrowBookConfiguration : IEntityTypeConfiguration<BorrowBook>
    {
        public void Configure(EntityTypeBuilder<BorrowBook> builder)
        {
            builder.ToTable("BorrowBooks");
            builder.HasKey(x => x.Id);

            builder.HasOne(p => p.User)
                .WithMany()
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(p => p.UserId)
                .IsRequired();

            builder.HasOne(p => p.Book)
                .WithMany()
                .HasForeignKey(p => p.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(p => p.BookId)
                .IsRequired();

            builder.Property(p => p.LoanStatu)
                .IsRequired();

            builder.Property(p => p.BorrowDate)
                .IsRequired();

            builder.Property(p => p.DueDate);

            builder.Property(p => p.ReturnDate);


        }
    }
}
