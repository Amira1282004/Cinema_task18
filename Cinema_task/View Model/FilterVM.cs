namespace Cinema_task.Models
{
    public class FilterVM
    {
        internal bool IsLowQuantity;

        public string MovieName { get; set; }
        public decimal MinPrice { get; set; }
        public decimal MaxPrice { get; set; }
        public int CategoryId { get; set; }
        public bool IsHot { get; set; }
    }
}
