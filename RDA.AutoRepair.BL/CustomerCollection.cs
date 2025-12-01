
using RDA.AutoRepair.PL;
using System.Data;

namespace RDA.AutoRepair.BL
{
    public delegate void CustomerAdded();

    public class CustomerCollection : List<Customer>
    {
        public CustomerAdded? CustomerAdded { get; set; }

        public CustomerCollection()
        {
            DataAccess.ConnectionString = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=AutoRepair;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        }


        public void LoadTestCustomers()
        {
            Customer customer;

            customer = new Customer();
            customer.FirstName = "Dan";
            customer.LastName = "Kretz";
            customer.PhoneNumber = "(920) 555-1212";
            customer.Cars.Add(new Car("Ford", "Mustang", 2025));
            customer.Cars.Add(new Car("GMC", "Sierra", 2022));
            Add(customer);

            customer = new Customer();
            customer.FirstName = "Brian";
            customer.LastName = "Foote";
            customer.PhoneNumber = "(920) 555-2323";
            customer.Cars.Add(new Car("Toyota", "Tundra", 2020));
            customer.Cars.Add(new Car("Chevrolet", "Impala", 2025));
            Add(customer);

            customer = new Customer();
            customer.FirstName = "Mary Kay";
            customer.LastName = "Hinkson";
            customer.PhoneNumber = "(920) 555-3434";
            customer.Cars.Add(new Car("Dodge", "Ram", 2024));
            customer.Cars.Add(new Car("Lotus", "Elise", 2018));
            Add(customer);
        }

        public new void Add(Customer customer)
        {
            base.Add(customer);
            CustomerAdded?.Invoke();
        }


        public void LoadFromDB()
        {
            string sql = "SELECT * FROM customers";
            DataTable table = DataAccess.SelectFromDB(sql);
            foreach (DataRow row in table.Rows)
            {
                Add(new Customer(row));
            }
        }
    }
}
