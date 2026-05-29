using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MzansiPayrollSystem
{
    public class PayrollCalculator
    {
        //The hourly rate is fixed at R950 
        public const double HourlyRate = 950.00;

        //Calculating Gross Pay
        //Formula: Hours Worked * Hourly Rate
        public double CalculateGrossPay(double hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

    // Calculating UIF Deduction
    //Formula: Gross Pay * 1%
    public double CalculateUIF(double grossPay)
        {
            return grossPay * 0.01;
        }

        //Calculating Membership Fee
        //Formula: Gross Pay * 13%
        public double CalculateMembershipFee(double grossPay)
        {
            return grossPay * 0.13;
        }

        //Calculationg PAYE Deduction
        //Formula:(Gross Pay - (Gross Pay * 0.0575 * Dependents)) * 25%
        public double CalculatePAYE(double grossPay, int dependents)
             
        {
            return (grossPay - (grossPay * 0.0575 * dependents)) * 0.25;
        }

        //Calculating Total Deductions
        //Formula: UIF + PAYE + Membership Fee
        public double CalculateTotalDeductions(double uif, double paye, double membership)
        {
            return uif + paye + membership;
        }


        //Calculating Net Pay
        //Formula:Gross Pay - UIF - PAYE - Membership Fee
        public double CalculateNetPay(double rossPay, double uif, double paye, double membership)
        {
            return rossPay - uif - paye - membership;
        }

    }
}
