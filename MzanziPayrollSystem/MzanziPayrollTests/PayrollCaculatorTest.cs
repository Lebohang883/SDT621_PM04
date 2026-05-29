using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiPayrollSystem;

namespace MzansiPayrollTests
{
    [TestClass] 
    public class PayrollCalculatorTest
    {
        public TestContext TestContext { get; set; } 

        private PayrollCalculator _calculator; 

        [TestInitialize] 
        public void BeforeEachTest()
        {
            _calculator = new PayrollCalculator(); 
            TestContext.WriteLine("Starting: " + TestContext.TestName);
        }

        [TestCleanup] 
        public void AfterEachTest()
        {
            TestContext.WriteLine("Finished: " + TestContext.TestName);
            _calculator = null; 
        }

        //Test 1: Gross Pay 

        [TestMethod]
        [TestCategory("Unit Test")]
        public void GrossPay_40HoursWorked_ShouldReturnR38000()
        {
            // Arrange
            double hoursWorked = 40;
            double expected = 38000.00; // 40 × 950

            // Act
            double actualGrossPay = _calculator.CalculateGrossPay(hoursWorked);

            // Assert
            Assert.AreEqual(expected, actualGrossPay, 0.01, "Gross Pay for 40 hours should be R38,000.00");

            TestContext.WriteLine($"Hours: {hoursWorked}");
            TestContext.WriteLine($"Expected: R{expected:F2}");
            TestContext.WriteLine($"Actual Gross Pay:   R{actualGrossPay:F2}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void UIF_GrossPayR38000_ShouldReturnR380()
        {
            // Arrange
            double grossPay = 38000.00;
            double expectedUIF = 380.00; 

            // Act
            double actualUIF = _calculator.CalculateUIF(grossPay);

            // Assert
            Assert.AreEqual(expectedUIF, actualUIF, 0.01, "UIF should be 1% of gross pay: R380.00");

            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Expected:  R{expectedUIF:F2}");
            TestContext.WriteLine($"Actual:    R{actualUIF:F2}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void MembershipFee_GrossPayR38000_ShouldReturnR4940()
        {
            // Arrange
            double grossPay = 38000.00;
            double expected = 4940.00; 

            // Act
            double actualFee = _calculator.CalculateMembershipFee(grossPay);

            // Assert
            Assert.AreEqual(expected, actualFee, 0.01, "Membership should be 13% of gross pay: R4940.00");

            TestContext.WriteLine($"Gross Pay: R{grossPay:F2}");
            TestContext.WriteLine($"Expected:  R{expected:F2}");
            TestContext.WriteLine($"Actual:    R{actualFee:F2}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void PAYE_GrossR38000With2Dependents_ShouldReturnR8407_50()
        {
            // Arrange
            double grossPay = 38000.00;
            int numberOfDeps = 2;
            double expected = 8407.50; 

            // Act
            double actualPAYE = _calculator.CalculatePAYE(grossPay, numberOfDeps);

            // Assert
            Assert.AreEqual(expected, actualPAYE, 0.01, "PAYE should be R8,407.50");

            TestContext.WriteLine($"Gross Pay:      R{grossPay:F2}");
            TestContext.WriteLine($"Dependents:     {numberOfDeps}");
            TestContext.WriteLine($"Rebate:         R{grossPay * 0.0575 * numberOfDeps:F2}");
            TestContext.WriteLine($"Taxable Income: R{grossPay - (grossPay * 0.0575 * numberOfDeps):F2}");
            TestContext.WriteLine($"Expected PAYE:  R{expected:F2}");
            TestContext.WriteLine($"Actual PAYE:    R{actualPAYE:F2}");
        }

        [TestMethod]
        [TestCategory("Unit Test")]
        public void NetPay_AllDeductions_ShouldReturnR24272_50()
        {
            // Arrange
            double grossPay = 38000.00;
            double uif = 380.00;
            double paye = 8407.50;
            double membership = 4940.00;
            double expectedNetPay = 24272.50;
            // Act
            double actual = _calculator.CalculateNetPay(grossPay, uif, paye, membership);

            // Assert
            Assert.AreEqual(expectedNetPay, actual, 0.01, "Net Pay should be R24,272.50");

            TestContext.WriteLine("=== NET PAY SUMMARY ===");
            TestContext.WriteLine($"Gross Pay:  R{grossPay:F2}");
            TestContext.WriteLine($"UIF:       -R{uif:F2}");
            TestContext.WriteLine($"PAYE:      -R{paye:F2}");
            TestContext.WriteLine($"Membership:-R{membership:F2}");
            TestContext.WriteLine("───────────────────────");
            TestContext.WriteLine($"Expected:   R{expectedNetPay:F2}");
            TestContext.WriteLine($"Actual:     R{actual:F2}");
        }

        //INTEGRATION TEST 

        [TestMethod]
        [TestCategory("Integration")]
        public void FullPayroll_40Hours2Dependents_AllValuesCorrect()
        {
            // Arrange – raw user inputs only
            double hoursWorked = 40;
            int dependents = 2;

            // Act – call each method in sequence (mirrors the Calculate button)
            double grossPay = _calculator.CalculateGrossPay(hoursWorked);
            double uif = _calculator.CalculateUIF(grossPay);
            double paye = _calculator.CalculatePAYE(grossPay, dependents);
            double membership = _calculator.CalculateMembershipFee(grossPay);
            double netPay = _calculator.CalculateNetPay(grossPay, uif, paye, membership);

            // Assert – check every value in the chain
            Assert.AreEqual(38000.00, grossPay, 0.01, "Gross pay incorrect");
            Assert.AreEqual(380.00, uif, 0.01, "UIF incorrect");
            Assert.AreEqual(8407.50, paye, 0.01, "PAYE incorrect");
            Assert.AreEqual(4940.00, membership, 0.01, "Membership incorrect");
            Assert.AreEqual(24272.50, netPay, 0.01, "Net pay incorrect");

            TestContext.WriteLine("=== INTEGRATION: FULL CHAIN ===");
            TestContext.WriteLine($"Input:      {hoursWorked} hours, {dependents} dependents");
            TestContext.WriteLine($"Gross:      R{grossPay:F2}");
            TestContext.WriteLine($"UIF:        R{uif:F2}");
            TestContext.WriteLine($"PAYE:       R{paye:F2}");
            TestContext.WriteLine($"Membership: R{membership:F2}");
            TestContext.WriteLine($"Net Pay:    R{netPay:F2}");
        }
    }
}
