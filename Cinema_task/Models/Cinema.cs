using System.ComponentModel.DataAnnotations.Schema;

namespace Cinema_task.Models
{
    public class Cinema
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Img{ get; set; } = "defaultImg.png";
        public string status { get; set; }
        [NotMapped]
        public object ImgPath { get; internal set; }
    }
}
