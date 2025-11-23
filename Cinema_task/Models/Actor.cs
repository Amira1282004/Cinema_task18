using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema_task.Models
{
    public class Actor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        [Column(TypeName = "NVARCHAR(100)")]
        public string Image { get; set; } = string.Empty;
        public string Description { get; set; }
    }
}
