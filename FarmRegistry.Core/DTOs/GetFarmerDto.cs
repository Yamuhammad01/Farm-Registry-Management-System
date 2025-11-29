using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Core.DTOs
{
    public class GetFarmerDto
    {
        public int Id { get; set; } 
        public string FirstName { get; set; } = string.Empty;
        //public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email {get; set; } = string.Empty;
       
        public string Gender { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
    }
}
