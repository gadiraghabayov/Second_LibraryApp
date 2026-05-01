namespace LibraryApp.Repositories.Interfaces
{
    public interface IReservationRepository
    {
        ICollection<Reservation> GetReservations();
        ICollection<Reservation> GetReservationsByUserId(int userId);
        ICollection<Reservation> GetReservationsByBookId(int bookId);
        Reservation GetReservation(int reservationId);

        bool ReservationExists(int reservationId);
        bool CreateReservation(Reservation reservation);
        bool UpdateReservation(Reservation reservation);
        bool DeleteReservation(Reservation reservation);
        bool Save();
    }
}
