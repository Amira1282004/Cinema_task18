using Cinema_task.Models;
using Cinema_task.Repository.IRepository;

namespace Cinema_task.Repository.IRepository
{
    public interface IMovieImgRepository : IRepository<MovieSubImages>
    {
        void Remove(IEnumerable<IMovieImgRepository> Movies);
    }
}