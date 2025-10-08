using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.CityDTO
{
    public class CityAddRequest
    {
        [Required(ErrorMessage = "City name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Country is required")]
        public Guid CountryId { get; set; }
    }
}
