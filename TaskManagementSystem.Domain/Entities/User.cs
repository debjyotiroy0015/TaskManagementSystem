using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementSystem.Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // Default role
        public ICollection<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}

