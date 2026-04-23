namespace LibraryApp.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews");

            builder.HasKey(r => r.Id);
            builder.Property(r => r.Rating).IsRequired().HasDefaultValue(0);
            builder.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "Rating >= 1 AND Rating <= 5"));
            builder.Property(r => r.Comment) .HasMaxLength(MaxCommentLength);
            builder.Property(r => r.CreatedAt).IsRequired();


            // // Relationships

            // * - 1
            builder.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

          builder.HasOne(r => r.Book)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        private const int MaxCommentLength = 256;
    }
}
