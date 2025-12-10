using Microsoft.AspNetCore.Mvc.Rendering; // SelectListItem
using System.Collections.Generic;

namespace UniversityPortal.Models.ViewModels
{
    public class StudentIndexVm
    {
       
        public List<Student> Students { get; set; }

    
        public string SearchName { get; set; }

  
        public int? SelectedCampusId { get; set; }

     
        public SelectList CampusList { get; set; }
    }
}