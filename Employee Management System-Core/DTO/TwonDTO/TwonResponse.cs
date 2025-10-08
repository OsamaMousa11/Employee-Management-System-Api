using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.DTO.TwonDto
{
    public class TwonResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }

        public Guid CityId { get; set; }
        public string CityName { get; set; }
    }
}
