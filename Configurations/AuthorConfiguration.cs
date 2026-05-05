 //using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryApp.Configurations
{
    public class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.ToTable("Authors");

            builder.HasKey(a => a.Id);
            builder.Property(a => a.FirstName).IsRequired().HasMaxLength(MaxNameLength);
            builder.Property(a => a.LastName).IsRequired().HasMaxLength(MaxNameLength);
            builder.Property(a => a.Bio).HasMaxLength(MaxBioLength);
        }
        private const int MaxNameLength = 100;
        private const int MaxBioLength = 1000;
    }
}
