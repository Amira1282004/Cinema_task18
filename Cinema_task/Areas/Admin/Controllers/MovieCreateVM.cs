
namespace Cinema_task.View_Model
{
    public class MovieCreateVM
    {
        public Movie Movie { get; set; }
        public IEnumerable<Category> Categories { get; set; }
        public IEnumerable<Cinema> Cinemas { get; set; }
        public IEnumerable<MovieSubImages> MovieSubImage { get; set; }
    }
}
