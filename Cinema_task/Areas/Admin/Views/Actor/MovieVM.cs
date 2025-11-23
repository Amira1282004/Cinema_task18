namespace Cinema_task.Models.ViewModels
{
    public class ActorListVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime dateTime { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CinemaName { get; set; } = string.Empty;
    }
}
