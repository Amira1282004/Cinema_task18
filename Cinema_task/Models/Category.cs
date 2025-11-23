
namespace Cinema_task.Models
{
    
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string status { get; set; }

        internal Category? FirstOrDefault()
        {
            throw new NotImplementedException();
        }
    }
}
