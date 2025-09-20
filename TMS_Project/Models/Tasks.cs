using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TMS_Project.Models
{
    public class Tasks
    {
        [JsonIgnore]
        public int Id { get; set; }
        [Required (ErrorMessage ="Title is required")]
        public string? Title { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Project Id is required")]

        public int? ProjectId { get; set; }
        [Required(ErrorMessage = "AssignedId is required")]

        public int? AssignedId { get; set; }
        [Required(ErrorMessage = "Status is required")]

        public int? Status { get; set; }
        [Required(ErrorMessage = "Priority is required")]

        public int? Priority { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedOn { get; set; }
        public int? CreatedBy { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsActive { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime ModifiedOn { get; set; }
        public string? AssignedTo { get; set; }
        public string? SName { get; set; }

        public string? PName { get; set; }
        public string? ProjectName { get; set; }

        public string? Pleader {  get; set; }
    }
}
