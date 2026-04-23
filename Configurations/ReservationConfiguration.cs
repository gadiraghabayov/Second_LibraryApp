namespace LibraryApp.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(r => r.Id);
            builder.Property(r => r.ReservedAt).IsRequired();
            builder.Property(r => r.ExpirationDate).IsRequired();
            builder.Property(r => r.Status).HasConversion<string>().IsRequired();

            // // Relationships

            // * - 1
            builder.HasOne(u => u.User)
                .WithMany( r => r.Reservations)
                .HasForeignKey( u  => u.UserId )
                .OnDelete(DeleteBehavior.Restrict);
            
            builder.HasOne(b => b.Book)
                .WithMany(r => r.Reservations)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}