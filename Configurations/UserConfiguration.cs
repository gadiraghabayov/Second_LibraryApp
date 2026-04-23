namespace LibraryApp.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.FirstName).IsRequired().HasMaxLength(MaxNameLength);
            builder.Property(u => u.LastName).IsRequired().HasMaxLength(MaxNameLength);

            builder.Property(u => u.Email).IsRequired().HasMaxLength(EmailMaxLength);
            builder.HasIndex(e  => e.Email).IsUnique();

            builder.Property(u => u.PasswordHash).IsRequired().HasMaxLength(PasswordHashMaxLength);

            builder.Property(u => u.Role).HasConversion<string>().HasMaxLength(RoleMaxLength);
            builder.Property(u => u.Balance).HasColumnType("decimal(18,2)").HasDefaultValue(0);
        }
        private const int MaxNameLength = 32;
        private const int EmailMaxLength = 100;
        private const int RoleMaxLength = 100;
        private const int PasswordHashMaxLength = 256;

    }
}
