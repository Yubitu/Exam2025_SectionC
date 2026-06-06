using System.ComponentModel.DataAnnotations;

namespace Exam_Section_C_Question_1.DTOs
{
    public class AssignRolesRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public List<string> Roles { get; set; } = new List<string>();
    }
}
