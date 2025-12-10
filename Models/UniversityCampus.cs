#nullable disable   
using System.ComponentModel.DataAnnotations;

namespace UniversityPortal.Models
{
    public class UniversityCampus
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Campus name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}