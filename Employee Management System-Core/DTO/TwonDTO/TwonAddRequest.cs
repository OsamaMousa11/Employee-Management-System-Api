using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.TwonDto
{
    public class TwonAddRequest
    {
        [Required(ErrorMessage = "Twon name can't be blank")]
        public string? name { get; set; }

        [Required(ErrorMessage = "CityId can't be blank")]
        public Guid? CityId { get; set; }

    }
}
