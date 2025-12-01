using System.Data;
using System.Security.Cryptography.X509Certificates;

namespace RDA.AutoRepair.BL
{
    public class Customer : Person, IComparable<Customer>
    {
        public int ID { get; set; }

        public string PhoneNumber { get; set; } = "";

        public List<Car> Cars { get; set; } = new List<Car>();

        public Customer() { }

        public Customer(DataRow row)
        {
            ID = Convert.ToInt32(row["ID"]);
            FirstName = Convert.ToString(row["FirstName"])!;
            LastName = Convert.ToString(row["LastName"])!;
            PhoneNumber = Convert.ToString(row["PhoneNumber"])!;
        }

        public int CompareTo(Customer? other)
        {
            return FirstName.CompareTo(other!.FirstName);
        }
    }
}
