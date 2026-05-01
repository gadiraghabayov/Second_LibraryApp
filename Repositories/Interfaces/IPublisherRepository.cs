namespace LibraryApp.Repositories.Interfaces
{
    public interface IPublisherRepository
    {
        ICollection<Publisher> GetPublishers();
        Publisher GetPublisher(int publisherId);
        Publisher GetPublisherByName(string name);
         
        bool PublisherExists(int publisherId);
        bool CreatePublisher(Publisher publisher);
        bool UpdatePublisher(Publisher publisher);
        bool DeletePublisher(Publisher publisher);
        bool Save();
    }
}
