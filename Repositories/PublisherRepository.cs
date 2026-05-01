using Azure.Core.Pipeline;

namespace LibraryApp.Repositories
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly AppDbContext _appDbContext;

        public PublisherRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public ICollection<Publisher> GetPublishers()
        {
            return _appDbContext.Publishers.OrderBy(i => i.Id).ToList();
        }

        public Publisher GetPublisher(int publisherId)
        {
            return _appDbContext.Publishers.FirstOrDefault(i => i.Id == publisherId)!;
        }

        public Publisher GetPublisherByName(string name) 
        {
            return _appDbContext.Publishers.FirstOrDefault(p => p.Name.ToLower() == name.ToLower())!;
        }

        public bool PublisherExists(int publisherId)
        {
            return _appDbContext.Publishers.Any(i => i.Id == publisherId);
        }

        public bool CreatePublisher(Publisher publisher)
        {
            _appDbContext.Publishers.Add(publisher);
            return Save();
        }

        public bool UpdatePublisher(Publisher publisher)
        {
            _appDbContext.Publishers.Update(publisher);
            return Save();
        }

        public bool DeletePublisher(Publisher publisher)
        {
            _appDbContext.Publishers.Remove(publisher);
            return Save();
        }

        public bool Save()
        {
            return _appDbContext.SaveChanges() > 0;
        }
    }
}
