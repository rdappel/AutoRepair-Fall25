using RDA.AutoRepair.BL;
using RDA.AutoRepair.PL;

namespace RDA.AutoRepair.UI
{
    public partial class MainForm : Form
    {
        // field
        private CustomerCollection customers = new CustomerCollection();

        public MainForm()
        {
            InitializeComponent();

            DataAccess.XmlFilepath = "customers.xml";

            try
            {
                customers.LoadFromDB();
                //object? temp = DataAccess.LoadXml(typeof(CustomerCollection));
                //if (temp != null) customers = (CustomerCollection)temp;
            }
            catch
            {
                MessageBox.Show("Could not load xml. Falling back to test data.");
                customers.LoadTestCustomers();
            }

            RebindCustomers();

            customers.CustomerAdded += RebindCustomers;
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            customer.FirstName = txtFirstName.Text;
            customer.LastName = txtLastName.Text;
            customer.PhoneNumber = txtPhoneNumber.Text;
            customers.Add(customer);
            //RebindCustomers(); // this is now called by the delegate
        }

        private void RebindCustomers()
        {
            if (chkSortByLast.Checked)
            {
                customers.Sort(delegate (Customer c1, Customer c2)
                {
                    return c1.LastName.CompareTo(c2.LastName);
                });
            }
            else
            {
                customers.Sort();
            }

            lstCustomers.DataSource = null;
            lstCustomers.DataSource = customers;
        }

        private void RebindCars(List<Car> cars)
        {
            lstCars.DataSource = null;
            lstCars.DataSource = cars;
        }

        private void lstCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            Customer? selectedCustomer = lstCustomers.SelectedItem as Customer;
            if (selectedCustomer != null)
            {
                txtFirstName.Text = selectedCustomer.FirstName;
                txtLastName.Text = selectedCustomer.LastName;
                txtPhoneNumber.Text = selectedCustomer.PhoneNumber;
                RebindCars(selectedCustomer.Cars);
            }
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            Customer? selectedCustomer = lstCustomers.SelectedItem as Customer;
            if (selectedCustomer != null)
            {
                CarDialog dlgCar = new CarDialog(CarDialogOperation.AddNew);
                if (dlgCar.ShowDialog() == DialogResult.OK)
                {
                    Car? car = dlgCar.GetNew();
                    if (car == null) return;
                    selectedCustomer.Cars.Add(car);
                    RebindCars(selectedCustomer.Cars);
                }
            }
        }

        private void lstCars_SelectedIndexChanged(object sender, EventArgs e)
        {
            Car? selectedCar = lstCars.SelectedItem as Car;
            if (selectedCar != null)
            {
                //txtMake.Text = selectedCar.Make;
                //txtModel.Text = selectedCar.Model;
                //txtYear.Text = selectedCar.Year.ToString();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                DataAccess.SaveXml(customers, typeof(CustomerCollection));
            }
            catch
            {
                e.Cancel = true;
                MessageBox.Show("An error occured...");
            }

        }

        private void btnUpdateCustomer_Click(object sender, EventArgs e)
        {
            Customer? selectedCustomer = lstCustomers.SelectedItem as Customer;
            if (selectedCustomer != null)
            {
                selectedCustomer.FirstName = txtFirstName.Text;
                selectedCustomer.LastName = txtLastName.Text;
                selectedCustomer.PhoneNumber = txtPhoneNumber.Text;
                RebindCustomers();
            }
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            Customer? selectedCustomer = lstCustomers.SelectedItem as Customer;
            if (selectedCustomer != null)
            {
                customers.Remove(selectedCustomer);
                RebindCustomers();
            }
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            Car? selectedCar = lstCars.SelectedItem as Car;
            if (selectedCar != null)
            {
                Customer? selectedCustomer = lstCustomers.SelectedItem as Customer;
                if (selectedCustomer != null)
                {
                    selectedCustomer.Cars.Remove(selectedCar);
                    RebindCars(selectedCustomer.Cars);
                }
            }
        }

        private void lstCars_DoubleClick(object sender, EventArgs e)
        {
            Car? selectedCar = lstCars.SelectedItem as Car;
            if (selectedCar == null) return;

            Customer? selectedCustomer = lstCustomers.SelectedItem as Customer;
            if (selectedCustomer == null) return;

            CarDialog dlgCar = new CarDialog(CarDialogOperation.UpdateExisting);
            dlgCar.Display(selectedCar);
            if (dlgCar.ShowDialog() != DialogResult.OK) return;

            dlgCar.Update(selectedCar);
            RebindCars(selectedCustomer.Cars);
        }

        private void chkSortByLast_CheckedChanged(object sender, EventArgs e)
        {
            RebindCustomers();
        }
    }
}
