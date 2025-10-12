using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.CountryDTO
{
    public class CountryAddRequest
    {
        [Required(ErrorMessage = "Branch name can't be blank")]

        public string? name { get; set; } 

    }
}
