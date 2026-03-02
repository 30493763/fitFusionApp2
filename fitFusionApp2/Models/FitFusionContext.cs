using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace fitFusionApp2.Models
{
    public class FitFusionContext : DbContext
    {
        // this is the entity
        public DbSet<Member> Members { get; set; }

        // this is the constructor that tells the context which database to connect to
        public FitFusionContext() : base("fitFusionApp2.Properties.Settings.FitFusionConnectionv2ConnectionString")
        {
            Database.SetInitializer(new FitFusionDatabaseInitializer());
        }
    }// end of FitFusionContext:DbContext

    public class FitFusionDatabaseInitializer : DropCreateDatabaseIfModelChanges<FitFusionContext>
    {
        protected override void Seed(FitFusionContext context)
        {
            base.Seed(context);

            Member member1 = new Member
            {
                Title = "Mr",
                Forename = "John",
                Surname = "Doe",
                Email = "johndoe@email.com",
                PhoneNumber = "1234567890",
                HouseNumber = "123a",
                Street = "Main St",
                TownCity = "Anytown",
                PostCode = "A1 2BC",
                Age = 30,
                MemberShipType = "peak", // 3 options only "peak", "OffPeak", or "student"
                AdditionalPerks = "0110",
                PaymentMethod = "directDebit", // 2 options only "directDebit" or "cash"
                TotalPaymentAmount = 45.00m
            };

            Member member2 = new Member
            {
                Title = "Ms",
                Forename = "Jane",
                Surname = "Smith",
                Email = "janesmith@email.com",
                PhoneNumber = "0987654321",
                HouseNumber = "45",
                Street = "High Street",
                TownCity = "Glasgow",
                PostCode = "G1 3XY",
                Age = 22,
                MemberShipType = "student", // 3 options only "peak", "OffPeak", or "student"
                AdditionalPerks = "1001",
                PaymentMethod = "cash", // 2 options only "directDebit" or "cash"
                TotalPaymentAmount = 25.00m
            };

            Member member3 = new Member
            {
                Title = "Mrs",
                Forename = "Sarah",
                Surname = "Johnson",
                Email = "sarahjohnson@email.com",
                PhoneNumber = "0771234567",
                HouseNumber = "78",
                Street = "Park Avenue",
                TownCity = "Edinburgh",
                PostCode = "EH2 4LN",
                Age = 45,
                MemberShipType = "OffPeak", // 3 options only "peak", "OffPeak", or "student"
                AdditionalPerks = "1111",
                PaymentMethod = "directDebit", // 2 options only "directDebit" or "cash"
                TotalPaymentAmount = 35.00m
            };

            context.Members.Add(member1);
            context.Members.Add(member2);
            context.Members.Add(member3);
            context.SaveChanges();
        }// end of protected override void Seed(FitFusionContext context)
    } // end of FitFusionDatabaseInitializer
}
