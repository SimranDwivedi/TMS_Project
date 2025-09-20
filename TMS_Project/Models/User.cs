using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMS_Project.Models
{
    public class User
    {
        [JsonIgnore]
        public int Id { get; set; }
        [Required(ErrorMessage ="First name is required")]
        public string? First_Name { get; set; }
        [Required(ErrorMessage = "First name is required")]
        public string? Last_Name { get; set; }
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Invalid mobile number")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Mobile number must be 10 digits")]
        //[Remote(action: "IsMobileAvailable", controller: "User", ErrorMessage = "Mobile number already exists")]

        public string? Mobile { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
    ErrorMessage = "Invalid email format")]
        //[Remote(action: "IsEmailAvailable", controller: "User", ErrorMessage = "Email already exists")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime DOB { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [MinLength(4, ErrorMessage = "Password must be at least 4 characters long")]
        public string Passwords { get; set; } 
        public int? CreatedBy { get; set; }
        [Required(ErrorMessage ="role id is required")]
        public int RoleId { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string Name { get; set; } = string.Empty;
        

    }
}
