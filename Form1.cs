using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Casiano_IT201-WM_Midterm_LabActivity1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            foreach (Control c in this.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Clear();
                }
            }
            txtFirstName.Clear();
            txtSurName.Clear();
            txtEmployeeNum.Clear();
            txtBasicRate.Text = "0";

            txtFirstName.Focus();
        }

        private void btnNet_Click(object sender, EventArgs e)
        {
            double.TryParse(txtBasicRate.Text, out double bRate);
            double.TryParse(txtBasicHours.Text, out double bHours);
            double basicTotal = bRate * bHours;
            txtBasicTotal.Text = basicTotal.ToString("F2");

            double.TryParse(txtHonRate.Text, out double hRate);
            double.TryParse(txtHonHours.Text, out double hHours);
            double honTotal = hRate * hHours;
            txtHonTotal.Text = honTotal.ToString("F2");

            double.TryParse(txtOtherRate.Text, out double oRate);
            double.TryParse(txtOtherHours.Text, out double oHours);
            double otherTotal = oRate * oHours;
            txtOtherTotal.Text = otherTotal.ToString("F2");

            double grossIncome = basicTotal + honTotal + otherTotal;
            txtGrossIncome.Text = grossIncome.ToString("N2");

            double.TryParse(txtSSS.Text, out double sss);
            double.TryParse(txtPhilHealth.Text, out double ph);
            double.TryParse(txtPagibig.Text, out double pi);
            double.TryParse(txtTaxCont.Text, out double tax);

            double totalDeductions = sss + ph + pi + tax + SumOtherLoans();
            txtTotalDeductions.Text = totalDeductions.ToString("N2");

            double netPay = grossIncome - totalDeductions;
            txtNetIncome.Text = netPay.ToString("N2");

            MessageBox.Show("Net Income Calculated: " + netPay.ToString("N2"), "Success");
        }

        private double SumOtherLoans()
        {
            double.TryParse(txtSSSLoan.Text, out double sssL);
            double.TryParse(txtPagibigLoan.Text, out double pagL);
            double.TryParse(txtFacultyDeposit.Text, out double facDep);
            double.TryParse(txtFacultyLoan.Text, out double facL);
            double.TryParse(txtSalaryLoan.Text, out double salL);
            double.TryParse(txtOtherLoans.Text, out double others);

            return sssL + pagL + facDep + facL + salL + others;
        }

        private void btnGross_Click(object sender, EventArgs e)
        {
            double.TryParse(txtBasicRate.Text, out double basicRate);
            double.TryParse(txtBasicHours.Text, out double basicHours);
            double basicTotal = basicRate * basicHours;
            txtBasicTotal.Text = basicTotal.ToString("F2");

            double.TryParse(txtHonRate.Text, out double honRate);
            double.TryParse(txtHonHours.Text, out double honHours);
            double honTotal = honRate * honHours;
            txtHonTotal.Text = honTotal.ToString("F2");

            double.TryParse(txtOtherRate.Text, out double otherRate);
            double.TryParse(txtOtherHours.Text, out double otherHours);
            double otherTotal = otherRate * otherHours;
            txtOtherTotal.Text = otherTotal.ToString("F2"); 

            double grossIncome = basicTotal + honTotal + otherTotal;
            txtGrossIncome.Text = grossIncome.ToString("N2");
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string report = $"--- PAYSLIP REPORT ---\n" +
                            $"Employee: {txtFirstName.Text} {txtSurName.Text}\n" +
                            $"Gross Pay: {txtGrossIncome.Text}\n" +
                            $"Total Deductions: {txtTotalDeductions.Text}\n" +
                            $"Net Pay: {txtNetIncome.Text}";

            System.IO.File.WriteAllText("Payslip_" + txtEmployeeNum.Text + ".txt", report);
            MessageBox.Show("Record Saved Successfully!", "LPU Payroll System");
        }
    }
}