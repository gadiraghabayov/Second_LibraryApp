namespace LibraryApp.Configurations
{
    public class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
    {
        public void Configure(EntityTypeBuilder<BookCopy> builder)
        {
            builder.ToTable("BookCopies");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.InventoryNumber).IsRequired().HasMaxLength(InventoryNumberMaxLength);
            builder.HasIndex(x => x.InventoryNumber).IsUnique();

            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(StatusMaxLength);


            // // Relationships

            // * - 1
            builder.HasOne(b => b.Book)
                .WithMany(bc => bc.BookCopies)
                .HasForeignKey(b => b.BookId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        private const int StatusMaxLength = 20;
        private const int InventoryNumberMaxLength = 50;
    }
}
