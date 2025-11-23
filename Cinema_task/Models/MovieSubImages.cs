using Microsoft.EntityFrameworkCore;

namespace Cinema_task.Models
{
  
    [PrimaryKey(nameof(MovieId), nameof(SubImage))]
    public class MovieSubImages
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
        public string SubImage { get; set; } = string.Empty;
    }
}
