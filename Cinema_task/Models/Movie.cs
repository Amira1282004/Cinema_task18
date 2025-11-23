using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema_task.Models
{
    public class Movie
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        //public decimal price { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime dateTime { get; set; }
        public string MainImage { get; set; } = string.Empty;
        public string? SubImages { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public int CinemaId { get; set; }
        public Cinema Cinema { get; set; }
        public string CinemaName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; internal set; }

        public List<Category> Categories { get; set; }
        public List<Cinema> Cinemas{ get; set; }
        [NotMapped]
        public object MainImg { get; internal set; }

        //public string Image { get; internal set; }
        //public string MainImg { get; internal set; }

        LinkedList<Actor> actors = new LinkedList<Actor>();
    }
}
