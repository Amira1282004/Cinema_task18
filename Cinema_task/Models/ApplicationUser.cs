using Microsoft.AspNetCore.Identity;

namespace Cinema_task.Models
{
    public class ApplicationUser:IdentityUser
    {
        public string Name { get; set; } = string.Empty;
        public String ? Address { get; set; }

        internal string? Adapt<T>()
        {
            throw new NotImplementedException();
        }
    }
}
