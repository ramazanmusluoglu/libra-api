using Libra.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Libra.Infrastructure.Persistence.Configurations
{
    public sealed class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.HasKey(p => p.Id);

            builder.HasIndex(p => new { p.BookSubCategoryId, p.Slug })
                .IsUnique();

            builder.HasOne(p => p.BookSubCategory)
                .WithMany()
                .HasForeignKey(p => p.BookSubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Author)
                .WithMany()
                .HasForeignKey(p => p.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.Property(x => x.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Slug)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.BookSubCategoryId)
                .IsRequired();

            builder.Property(p => p.AuthorId)
                .IsRequired();

            builder.Property(x => x.ISBN)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.PageSize)
                .IsRequired();

            builder.Property(p => p.CreatedAtUtc)
                .IsRequired();

            builder.Property(p => p.UpdatedAtUtc);


        }
    }
}
