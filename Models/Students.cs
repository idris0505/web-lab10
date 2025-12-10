#nullable disable  
using System.ComponentModel.DataAnnotations;

namespace UniversityPortal.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be 2-50 chars")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [StringLength(200)]
        public string Address { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a campus")]
        public int CampusId { get; set; }

        public UniversityCampus Campus { get; set; }
    }
}