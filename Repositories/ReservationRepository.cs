namespace LibraryApp.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly AppDbContext _appDbContext;

        public ReservationRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Reservation> GetReservations()
        {
            return _appDbContext.Reservations.OrderBy(r => r.Id).ToList();
        }

        public Reservation GetReservation(int reservationId)
        {
            return _appDbContext.Reservations.FirstOrDefault(r => r.Id == reservationId);
        }

        public ICollection<Reservation> GetReservationsByUserId(int userId)
        {
            return _appDbContext.Reservations
                .Where(r => r.UserId == userId)
                .OrderBy(r => r.Id)
                .ToList();
        }

        public ICollection<Reservation> GetReservationsByBookId(int bookId)
        {
            return _appDbContext.Reservations
                .Where(r => r.BookId == bookId)
                .OrderBy(r => r.Id)
                .ToList();
        }

        public bool ReservationExists(int reservationId)
        {
            return _appDbContext.Reservations.Any(r => r.Id == reservationId);
        }

        public bool CreateReservation(Reservation reservation)
        {
            _appDbContext.Reservations.Add(reservation);
            return Save();
        }

        public bool UpdateReservation(Reservation reservation)
        {
            _appDbContext.Reservations.Update(reservation);
            return Save();
        }

        public bool DeleteReservation(Reservation reservation)
        {
            _appDbContext.Reservations.Remove(reservation);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }

    }
}
