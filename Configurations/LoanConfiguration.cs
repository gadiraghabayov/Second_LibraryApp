namespace LibraryApp.Configurations
{
    public class LoanConfiguration : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.ToTable("Loans");
            builder.HasKey( i => i.Id );
            builder.Property(l => l.IssuedAt).IsRequired();
            builder.Property(l => l.DueDate).IsRequired();
            builder.Property(l => l.Status).HasConversion<string>().HasMaxLength(StatusMaxLength);


            // // Relationships

            // * - 1
            builder.HasOne(u => u.User)
                .WithMany(l => l.Loans)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bk => bk.BookCopy)
                .WithMany(l => l.Loans)
                .HasForeignKey(bk => bk.BookCopyId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        private const int StatusMaxLength = 20;
    }
}
