using System.Drawing;
using System.Windows.Forms;

namespace PayrollExact
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox pictureBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Payroll System";
            this.Size = new System.Drawing.Size(1200, 800);

            Font headerFont = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);

       

            AddLabel("Employee Number", 30, 30);
            AddTextbox("txtEmpNo", 180, 30, 250);

            AddLabel("Firstname", 30, 65);
            AddTextbox("txtFirst", 180, 65, 250);

            AddLabel("Middle Name", 30, 100);
            AddTextbox("txtMiddle", 180, 100, 250);

            AddLabel("Surname", 30, 135);
            AddTextbox("txtSurname", 180, 135, 250);

            AddLabel("Civil Status", 30, 170);
            AddTextbox("txtCivil", 180, 170, 250);

            AddLabel("Designation", 30, 205);
            AddTextbox("txtDesig", 180, 205, 250);

      

            AddLabel("Number of Dependent(s)", 500, 30);
            AddTextbox("txtDependents", 700, 30, 250);

            AddLabel("Paydate", 500, 65);
            DateTimePicker dt = new DateTimePicker();
            dt.Location = new System.Drawing.Point(700, 65);
            dt.Width = 250;
            this.Controls.Add(dt);

            AddLabel("Employee Status", 500, 100);
            AddTextbox("txtStatus", 700, 100, 250);

            AddLabel("Department", 500, 135);
            AddTextbox("txtDept", 700, 135, 250);

           

            pictureBox1 = new System.Windows.Forms.PictureBox();
            pictureBox1.Location = new System.Drawing.Point(980, 30);
            pictureBox1.Size = new System.Drawing.Size(180, 150);
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            this.Controls.Add(pictureBox1);

            Button btnBrowse = new Button();
            btnBrowse.Text = "Browse";
            btnBrowse.Location = new System.Drawing.Point(1015, 190);
            btnBrowse.Click += btnBrowse_Click;
            this.Controls.Add(btnBrowse);

       

            AddSection("BASIC PAY", 30, 260);

            AddLabel("Rate / Hour", 30, 290);
            AddTextbox("txtBasicRate", 180, 290, 250);

            AddLabel("No. of Hours / Cut Off", 30, 325);
            AddTextbox("txtBasicHours", 180, 325, 250);

            AddLabel("Income Per Cut Off", 30, 360);
            AddTextbox("txtBasicIncome", 180, 360, 250);

       

            AddSection("HONORARIUM", 30, 400);

            AddLabel("Rate / Hour", 30, 430);
            AddTextbox("txtHonorRate", 180, 430, 250);

            AddLabel("No. of Hours / Cut Off", 30, 465);
            AddTextbox("txtHonorHours", 180, 465, 250);

            AddLabel("Total Honorarium Pay", 30, 500);
            AddTextbox("txtHonorTotal", 180, 500, 250);

       

            AddSection("OTHER INCOME", 30, 540);

            AddLabel("Rate / Hour", 30, 570);
            AddTextbox("txtOtherRate", 180, 570, 250);

            AddLabel("No. of Hours / Cut Off", 30, 605);
            AddTextbox("txtOtherHours", 180, 605, 250);

            AddLabel("Total Other Income Pay", 30, 640);
            AddTextbox("txtOtherTotal", 180, 640, 250);

         

            AddSection("REGULAR DEDUCTIONS", 500, 260);

            AddLabel("SSS Contribution", 500, 290);
            AddTextbox("txtSSS", 700, 290, 250);

            AddLabel("PhilHealth Contribution", 500, 325);
            AddTextbox("txtPhil", 700, 325, 250);

            AddLabel("Pagibig Contribution", 500, 360);
            AddTextbox("txtPagibig", 700, 360, 250);

            AddLabel("Tax", 500, 395);
            AddTextbox("txtTax", 700, 395, 250);

         

            AddSection("OTHER DEDUCTIONS", 500, 440);

            AddLabel("SSS Loan", 500, 470);
            AddTextbox("txtSSSLoan", 700, 470, 250);

            AddLabel("PAGIBIG Loan", 500, 505);
            AddTextbox("txtPagibigLoan", 700, 505, 250);

            AddLabel("Faculty Savings Deposit", 500, 540);
            AddTextbox("txtFSD", 700, 540, 250);

            AddLabel("Faculty Savings Loan", 500, 575);
            AddTextbox("txtFSL", 700, 575, 250);

            AddLabel("Salary Loan", 500, 610);
            AddTextbox("txtSalaryLoan", 700, 610, 250);

            AddLabel("Others", 500, 645);

            ComboBox cbOthers = new ComboBox();
            cbOthers.Location = new System.Drawing.Point(700, 645);
            cbOthers.Width = 250;
            cbOthers.Items.Add("Select other deduction");
            cbOthers.SelectedIndex = 0;
            this.Controls.Add(cbOthers);

            TextBox txtOtherDed = new TextBox();
            txtOtherDed.Location = new System.Drawing.Point(700, 675);
            txtOtherDed.Width = 250;
            this.Controls.Add(txtOtherDed);

          

            AddSection("INCOME SUMMARY", 30, 680);

            AddLabel("GROSS INCOME", 30, 710);
            AddTextbox("txtGross", 180, 710, 250);

            AddLabel("NET INCOME", 30, 745);
            AddTextbox("txtNet", 180, 745, 250);

          

            AddSection("DEDUCTION SUMMARY", 500, 680);

            AddLabel("Total Deductions", 500, 710);
            AddTextbox("txtTotalDed", 700, 710, 250);

         

            AddButton("CALCULATE", 30, 780);
            AddButton("NEW", 150, 780);
            AddButton("CANCEL", 250, 780);
            AddButton("PRINT PAYSLIP", 350, 780);
            AddButton("PREVIEW PAYSLIP DETAILS", 520, 780);
            AddButton("EXIT", 760, 780).Click += btnExit_Click;
        }

        private void AddLabel(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
        }

        private void AddTextbox(string name, int x, int y, int width)
        {
            TextBox txt = new TextBox();
            txt.Name = name;
            txt.Location = new System.Drawing.Point(x, y);
            txt.Width = width;
            this.Controls.Add(txt);
        }

        private Button AddButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Width = 110;
            this.Controls.Add(btn);
            return btn;
        }

        private void AddSection(string text, int x, int y)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.AutoSize = true;
            this.Controls.Add(lbl);
        }
    }
}