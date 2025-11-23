using System.ComponentModel.DataAnnotations;

namespace Cinema_task.View_Model
{
    public class LoginVM
    {
        public int Id { get; set; }

        [Required,Display(Name ="UserName OR Email")]
        public string UserNameOREmail { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
