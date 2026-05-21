namespace LibraryApp.Api.Dto
{
    public class BookStatsDto
    {
        public string Title { get; set; } = string.Empty;
        public int TotalLoans { get; set; }
        public double AverageRating { get; set; }
    }
}
