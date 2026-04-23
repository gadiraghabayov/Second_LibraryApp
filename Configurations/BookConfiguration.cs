using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryApp.Models;

namespace LibraryApp.Configurations
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Books");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Title).IsRequired().HasMaxLength(MaxTitleLength);
            builder.Property(b => b.Description).HasMaxLength(MaxDescriptionLength);

            builder.Property(b => b.ISBN).IsRequired().HasMaxLength(MaxISBNLength);
            builder.HasIndex(b => b.ISBN).IsUnique();

            // Relationships
            // * - 1 relationship
            builder.HasOne(p => p.Publisher)
                .WithMany(b => b.Books)
                .HasForeignKey(p => p.PublisherId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private const int MaxTitleLength = 256;
        private const int MaxDescriptionLength = 1024;
        private const int MaxISBNLength = 32;
    }
}
