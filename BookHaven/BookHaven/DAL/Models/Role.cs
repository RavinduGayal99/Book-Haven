using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
namespace BookHaven.DAL.Models { public class Role { [Key] public int RoleID { get; set; } public string RoleName { get; set; } public virtual ICollection<User> Users { get; set; } } }