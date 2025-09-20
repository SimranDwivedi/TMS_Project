using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMS_Project.Models
{
    public class Project
    {
        [JsonIgnore]
        public int Id { get; set; }
        [Required(ErrorMessage = "Project_Name is required")]

        public string? Project_Name { get; set; }

        public string? Description { get; set; }
        [Required(ErrorMessage = "You need to cler expected deadline")]

        public DateTime Expected_Deadline { get; set; }
        [Required(ErrorMessage = "UserId is required")]

        public int? UserId { get; set; }
        [Required(ErrorMessage = "Status is required")]

        public int? Status { get; set; }
        [Required(ErrorMessage = "Priority is required")]

        public int? Priority { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string? First_Name { get; set; } = string.Empty;
        public string? SName { get; set; } = string.Empty;
        public string? PName { get; set; } = string.Empty;
        public string? listingtask { get; set; }

    }
}
