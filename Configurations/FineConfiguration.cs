namespace LibraryApp.Configurations
{
    public class FineConfiguration : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.ToTable("Fines");
            builder.HasKey(f => f.Id);
            builder.Property(f => f.Amount).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(f => f.CreatedAt).IsRequired();

            // // Relationships

            // * - 1
            builder.HasOne( u => u.User)
                .WithMany( f => f.Fines)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            
            
            // 1 - 1
            builder.HasOne( l => l.Loan )
                .WithOne( f => f.Fine)
                .HasForeignKey<Fine> (l => l.LoanId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
