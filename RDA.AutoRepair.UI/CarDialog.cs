
using RDA.AutoRepair.BL;

namespace RDA.AutoRepair.UI
{
    public enum CarDialogOperation
    {
        AddNew,
        UpdateExisting
    }

    public partial class CarDialog : Form
    {
        public CarDialog(CarDialogOperation operation)
        {
            InitializeComponent();

            if (operation == CarDialogOperation.AddNew)
            {
                Text = "New Car Details";
                btnOK.Text = "Add New Car";
            }
            else
            {
                Text = "Update Car Details";
                btnOK.Text = "Update Car";
            }
        }

        public Car? GetNew()
        {
            try
            {
                Car car = new Car();
                car.Make = txtMake.Text;
                car.Model = txtModel.Text;
                car.Year = int.Parse(txtYear.Text);
                return car;
            }
            catch (InvalidYearException iye)
            {
                //MessageBox.Show($"Year must be at least 1910, you entered {iye.IncorrectYear}");
                MessageBox.Show(iye.Message);
            }
            catch (FormatException)
            {
                MessageBox.Show("Year must be a number");
            }
            catch
            {
                MessageBox.Show("Something went wrong");
            }

            return null;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public void Display(Car car)
        {
            txtMake.Text = car.Make;
            txtModel.Text = car.Model;
            txtYear.Text = car.Year.ToString();
        }

        public void Update(Car car)
        {
            car.Make = txtMake.Text;
            car.Model = txtModel.Text;
            car.Year = int.Parse(txtYear.Text); // should really be try-parse
        }
    }
}
