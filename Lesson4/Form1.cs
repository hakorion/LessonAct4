using System;
using System.Linq;
using System.Windows.Forms;

namespace PayrollExact
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double GetVal(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return 0;

            var control = this.Controls.Find(name, true).FirstOrDefault();

            if (control == null || !(control is TextBox))
                return 0;

            double v;
            return double.TryParse(((TextBox)control).Text, out v) ? v : 0;
        }

        private void SetVal(string name, double value)
        {
            if (string.IsNullOrWhiteSpace(name))
                return;

            var control = this.Controls.Find(name, true).FirstOrDefault();

            if (control == null || !(control is TextBox))
                return;

            ((TextBox)control).Text = value.ToString("N2");
        }

        private void CalculatePayroll()
        {
  
            double basicIncome = GetVal("txtBasicRate") * GetVal("txtBasicHours");
            SetVal("txtBasicIncome", basicIncome);

        
            double honorTotal = GetVal("txtHonorRate") * GetVal("txtHonorHours");
            SetVal("txtHonorTotal", honorTotal);

      
            double otherTotal = GetVal("txtOtherRate") * GetVal("txtOtherHours");
            SetVal("txtOtherTotal", otherTotal);

      
            double gross = basicIncome + honorTotal + otherTotal;
            SetVal("txtGross", gross);

       
            double totalDed =
                GetVal("txtSSS") +
                GetVal("txtPhil") +
                GetVal("txtPagibig") +
                GetVal("txtTax") +
                GetVal("txtSSSLoan") +
                GetVal("txtPagibigLoan") +
                GetVal("txtFSD") +
                GetVal("txtFSL") +
                GetVal("txtSalaryLoan");

            SetVal("txtTotalDed", totalDed);

        
            double net = gross - totalDed;
            SetVal("txtNet", net);
        }

   
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.ImageLocation = ofd.FileName;
            }
        }

  
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

   
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var btnCalc = this.Controls
                .OfType<Button>()
                .FirstOrDefault(b => b.Text == "CALCULATE");

            if (btnCalc != null)
                btnCalc.Click += (s, ev) => CalculatePayroll();
        }
    }
}