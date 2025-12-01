namespace RDA.AutoRepair.UI
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnAddCustomer = new Button();
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            txtPhoneNumber = new TextBox();
            lblFirstName = new Label();
            lblLastName = new Label();
            lblPhoneNumber = new Label();
            lstCustomers = new ListBox();
            btnAddCar = new Button();
            lstCars = new ListBox();
            chkSortByLast = new CheckBox();
            btnUpdateCustomer = new Button();
            btnDeleteCustomer = new Button();
            btnDeleteCar = new Button();
            SuspendLayout();
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddCustomer.Location = new Point(75, 224);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(219, 48);
            btnAddCustomer.TabIndex = 6;
            btnAddCustomer.Text = "Add New Customer";
            btnAddCustomer.UseVisualStyleBackColor = true;
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // txtFirstName
            // 
            txtFirstName.Font = new Font("Segoe UI", 14.25F);
            txtFirstName.Location = new Point(170, 40);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(124, 33);
            txtFirstName.TabIndex = 1;
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 14.25F);
            txtLastName.Location = new Point(170, 97);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(124, 33);
            txtLastName.TabIndex = 3;
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Font = new Font("Segoe UI", 14.25F);
            txtPhoneNumber.Location = new Point(170, 154);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(124, 33);
            txtPhoneNumber.TabIndex = 5;
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Font = new Font("Segoe UI", 14.25F);
            lblFirstName.Location = new Point(58, 43);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(106, 25);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "First Name:";
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 14.25F);
            lblLastName.Location = new Point(60, 100);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(104, 25);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Last Name:";
            // 
            // lblPhoneNumber
            // 
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Font = new Font("Segoe UI", 14.25F);
            lblPhoneNumber.Location = new Point(20, 157);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Size = new Size(144, 25);
            lblPhoneNumber.TabIndex = 4;
            lblPhoneNumber.Text = "Phone Number:";
            // 
            // lstCustomers
            // 
            lstCustomers.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstCustomers.FormattingEnabled = true;
            lstCustomers.ItemHeight = 25;
            lstCustomers.Location = new Point(324, 40);
            lstCustomers.Name = "lstCustomers";
            lstCustomers.Size = new Size(222, 379);
            lstCustomers.TabIndex = 7;
            lstCustomers.SelectedIndexChanged += lstCustomers_SelectedIndexChanged;
            // 
            // btnAddCar
            // 
            btnAddCar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddCar.Location = new Point(594, 270);
            btnAddCar.Name = "btnAddCar";
            btnAddCar.Size = new Size(222, 48);
            btnAddCar.TabIndex = 6;
            btnAddCar.Text = "Add New Car";
            btnAddCar.UseVisualStyleBackColor = true;
            btnAddCar.Click += btnAddCar_Click;
            // 
            // lstCars
            // 
            lstCars.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstCars.FormattingEnabled = true;
            lstCars.ItemHeight = 25;
            lstCars.Location = new Point(594, 40);
            lstCars.Name = "lstCars";
            lstCars.Size = new Size(222, 204);
            lstCars.TabIndex = 7;
            lstCars.SelectedIndexChanged += lstCars_SelectedIndexChanged;
            lstCars.DoubleClick += lstCars_DoubleClick;
            // 
            // chkSortByLast
            // 
            chkSortByLast.AutoSize = true;
            chkSortByLast.Location = new Point(324, 425);
            chkSortByLast.Name = "chkSortByLast";
            chkSortByLast.Size = new Size(122, 19);
            chkSortByLast.TabIndex = 8;
            chkSortByLast.Text = "Sort by Last Name";
            chkSortByLast.UseVisualStyleBackColor = true;
            chkSortByLast.CheckedChanged += chkSortByLast_CheckedChanged;
            // 
            // btnUpdateCustomer
            // 
            btnUpdateCustomer.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateCustomer.Location = new Point(75, 288);
            btnUpdateCustomer.Name = "btnUpdateCustomer";
            btnUpdateCustomer.Size = new Size(219, 48);
            btnUpdateCustomer.TabIndex = 6;
            btnUpdateCustomer.Text = "Update Customer";
            btnUpdateCustomer.UseVisualStyleBackColor = true;
            btnUpdateCustomer.Click += btnUpdateCustomer_Click;
            // 
            // btnDeleteCustomer
            // 
            btnDeleteCustomer.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteCustomer.Location = new Point(75, 354);
            btnDeleteCustomer.Name = "btnDeleteCustomer";
            btnDeleteCustomer.Size = new Size(219, 48);
            btnDeleteCustomer.TabIndex = 6;
            btnDeleteCustomer.Text = "Delete Customer";
            btnDeleteCustomer.UseVisualStyleBackColor = true;
            btnDeleteCustomer.Click += btnDeleteCustomer_Click;
            // 
            // btnDeleteCar
            // 
            btnDeleteCar.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteCar.Location = new Point(594, 337);
            btnDeleteCar.Name = "btnDeleteCar";
            btnDeleteCar.Size = new Size(222, 48);
            btnDeleteCar.TabIndex = 6;
            btnDeleteCar.Text = "Delete Car";
            btnDeleteCar.UseVisualStyleBackColor = true;
            btnDeleteCar.Click += btnDeleteCar_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1193, 494);
            Controls.Add(chkSortByLast);
            Controls.Add(lstCars);
            Controls.Add(lstCustomers);
            Controls.Add(lblPhoneNumber);
            Controls.Add(lblLastName);
            Controls.Add(lblFirstName);
            Controls.Add(txtPhoneNumber);
            Controls.Add(txtLastName);
            Controls.Add(btnDeleteCar);
            Controls.Add(btnAddCar);
            Controls.Add(txtFirstName);
            Controls.Add(btnDeleteCustomer);
            Controls.Add(btnUpdateCustomer);
            Controls.Add(btnAddCustomer);
            Name = "MainForm";
            Text = "Auto Repiar";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddCustomer;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtPhoneNumber;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblPhoneNumber;
        private ListBox lstCustomers;
        private Button btnAddCar;
        private ListBox lstCars;
        private CheckBox chkSortByLast;
        private Button btnUpdateCustomer;
        private Button btnDeleteCustomer;
        private Button btnDeleteCar;
    }
}
