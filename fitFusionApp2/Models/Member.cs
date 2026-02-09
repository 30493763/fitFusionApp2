using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fitFusionApp2.Models
{
    // This class represents a member in the fitFusion application.
    public class Member
    {
        public int MemberID { get; set; } // primary key
        public string Title { get; set; }
        public string Forename { get; set; }
        public string Surname { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string HouseNumber { get; set; }
        public string Street { get; set; }
        public string TownCity { get; set; }
        public string PostCode { get; set; }
        public string MemberShipType { get; set; }
        public string AdditionalPerks { get; set; }
        public string PaymentMethod { get; set; }
        public decimal TotalPaymentAmount { get; set; }
    }
}
