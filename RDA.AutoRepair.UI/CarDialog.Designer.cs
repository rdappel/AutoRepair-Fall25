namespace RDA.AutoRepair.UI
{
    partial class CarDialog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblYear = new Label();
            lblModel = new Label();
            lblMake = new Label();
            txtYear = new TextBox();
            txtModel = new TextBox();
            txtMake = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 14.25F);
            lblYear.Location = new Point(89, 159);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(52, 25);
            lblYear.TabIndex = 10;
            lblYear.Text = "Year:";
            // 
            // lblModel
            // 
            lblModel.AutoSize = true;
            lblModel.Font = new Font("Segoe UI", 14.25F);
            lblModel.Location = new Point(71, 100);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(70, 25);
            lblModel.TabIndex = 8;
            lblModel.Text = "Model:";
            // 
            // lblMake
            // 
            lblMake.AutoSize = true;
            lblMake.Font = new Font("Segoe UI", 14.25F);
            lblMake.Location = new Point(79, 43);
            lblMake.Name = "lblMake";
            lblMake.Size = new Size(62, 25);
            lblMake.TabIndex = 6;
            lblMake.Text = "Make:";
            // 
            // txtYear
            // 
            txtYear.Font = new Font("Segoe UI", 14.25F);
            txtYear.Location = new Point(147, 154);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(124, 33);
            txtYear.TabIndex = 11;
            // 
            // txtModel
            // 
            txtModel.Font = new Font("Segoe UI", 14.25F);
            txtModel.Location = new Point(147, 97);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(124, 33);
            txtModel.TabIndex = 9;
            // 
            // txtMake
            // 
            txtMake.Font = new Font("Segoe UI", 14.25F);
            txtMake.Location = new Point(147, 40);
            txtMake.Name = "txtMake";
            txtMake.Size = new Size(124, 33);
            txtMake.TabIndex = 7;
            // 
            // btnOK
            // 
            btnOK.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnOK.Location = new Point(60, 237);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(211, 48);
            btnOK.TabIndex = 12;
            btnOK.Text = "Add New Car";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(60, 307);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(211, 48);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // CarDialog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(326, 403);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblYear);
            Controls.Add(lblModel);
            Controls.Add(lblMake);
            Controls.Add(txtYear);
            Controls.Add(txtModel);
            Controls.Add(txtMake);
            Name = "CarDialog";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblYear;
        private Label lblModel;
        private Label lblMake;
        private TextBox txtYear;
        private TextBox txtModel;
        private TextBox txtMake;
        private Button btnOK;
        private Button btnCancel;
    }
}