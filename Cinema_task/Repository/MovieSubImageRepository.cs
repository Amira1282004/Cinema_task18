using Cinema_task.DataAccess;
using Cinema_task.Models;
using Cinema_task.Repository.IRepository;
using Cinema_task.Repository;

namespace Cinema_task.Repository
{
    public class MovieSubImageRepository : Repository<MovieSubImages>, IMovieSubImage
    {
        private ApplicationDbContext _context;

        

        public MovieSubImageRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }
        public void Remove(IEnumerable<MovieSubImageRepository> Movies)
        {
            _context.Remove(Movies);
        }

        internal async Task CreateAsync(MovieSubImages MovieSubimg, CancellationToken CancellationToken)
        {
            throw new NotImplementedException();
        }
    }

    internal interface IMovieSubImage
    {
    }
}