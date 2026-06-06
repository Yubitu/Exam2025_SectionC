using Microsoft.AspNetCore.Identity;

namespace Exam_Section_C_Question_1.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
