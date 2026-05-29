using MzansiPayrollSystem;
using System;

using System.Windows.Forms;

namespace MzanziPayrollSystem
{
    public partial class Form1 : Form
    {
        private PayrollCalculator _calculator = new PayrollCalculator();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            //Validate contractor name cannot be empty
            if (string.IsNullOrWhiteSpace(txtContractorName.Text))
            {
                MessageBox.Show("Please enter contractor name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContractorName.Focus();
                return;
            }

            //Validate hours worked is a valid number 
            if (!double.TryParse(txtHoursWorked.Text, out double hours))
            { 
                MessageBox.Show("Hours worked must be a valid number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
                return;
            }

        //Validate hours can not be negative
        if (hours < 0)
                {
                MessageBox.Show("Hours worked cannot be negative.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoursWorked.Focus();
            return;
                }

        //Validate dependents must be a whole number
        if (!int.TryParse(txtDependents.Text, out int dependents))
            {
                MessageBox.Show("Dependents must be a whole number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDependents.Focus();
                return;
            }

        //Validate dependents must be between 0 and 10
        if(dependents < 0 || dependents > 10)
            {
                MessageBox.Show("Dependents must be between 0 and 10.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDependents.Focus();
                return;
            }
            //Calculate payroll
            double grossPay = _calculator.CalculateGrossPay(hours);
            double uif = _calculator.CalculateUIF(grossPay);
            double paye = _calculator.CalculatePAYE(grossPay, dependents);
            double membership = _calculator.CalculateMembershipFee(grossPay);
            double totalDeductions = _calculator.CalculateTotalDeductions(uif, paye, membership);
            double netPay = _calculator.CalculateNetPay(grossPay, uif, paye, membership);
            //Display results
            txtGrossPay.Text = $" R{grossPay:F2}";
            txtUIF.Text = $" R{uif:F2}";
            txtPAYE.Text = $" R{paye:F2}";
            txtMembershipFee.Text = $" R{membership:F2}";
            txtTotalDeductions.Text = $" R{totalDeductions:F2}";
            txtNetPay.Text = $" R{netPay:F2}";
        }

        
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtContractorName.Clear();
            txtHoursWorked.Clear();
            txtDependents.Clear();
            txtGrossPay.Clear();
            txtUIF.Clear();
            txtPAYE.Clear();
            txtMembershipFee.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();

            txtContractorName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
