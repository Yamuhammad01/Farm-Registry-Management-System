using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Core.Entities
{
    public class Farmers
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        //public string MiddleName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string NIN { get; set; } = string.Empty;
        public string BVN { get; set; } = string.Empty;
        //public DateTime DateTime { get; set; } = DateTime.MinValue;
        public string Gender { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        
        /*
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string OtherPhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string LGA { get; set; } = string.Empty;
        public string Ward { get; set; } = string.Empty;
       
       
        public string IdCardNumber { get; set; } = string.Empty;
        public string NextOfKin { get; set; } = string.Empty;
        public string NextOfKinPhoneNumber { get; set; } = string.Empty;
        public string NextOfKinAddress { get; set; } = string.Empty;
        public string NextOfKinRelationship { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string FingerPrintPath { get; set; } = string.Empty;
        public string FingerPrintPath2 { get; set; } = string.Empty;
        public string IDCardImagePath { get; set; } = string.Empty;
        */
    }
}
