using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace Ecommerce.api.Domain.Entities
{
    [Table("User")]
    public class User 
    {
        public string Id{ get; set; } 
        public string FullName{ get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email{ get; set;} = string.Empty;
        public string PasswordHash{ get; set; } = string.Empty;
        public DateTime CreatedAt{ get; set; } = DateTime.Now;

        public string? CartId{ get; set;}
        public Cart? Cart{ get; set; }

        public List<Order> Orders{ get; set; } = new List<Order>();

        public List<UserRoles> UserRoles{ get; set; } = new List<UserRoles>();
        
    }
}