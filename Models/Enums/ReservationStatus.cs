namespace LibraryApp.Models.Enums
{
    public enum ReservationStatus
    {
        Active,     // книга занята
        Ready,      // книга свободна
        Cancelled, // отменен 
        Expired // истекший срок бронирования
    }
}
