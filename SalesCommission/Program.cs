// ========== EMPLOYEE DATA ==========


string employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000.00m;
decimal grossMonthlySalesRevenue = 210000.00m;
decimal returnedProductsValue = 6000.00m;
decimal monthlySalesTarget = 120000.00m;


// ========== VALIDATION ==========
string errorMessage = "";

bool isValid = true;
if (basicMonthlySalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossMonthlySalesRevenue < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProductsValue < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProductsValue > grossMonthlySalesRevenue)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========

    decimal netSales = grossMonthlySalesRevenue - returnedProductsValue;
    decimal targetAchievement = netSales / monthlySalesTarget * 100m;
    decimal commissionRate = 0.0m;

    if (targetAchievement < 50)
    {
        commissionRate = 0.0m;
    }
    else if (targetAchievement >= 50 && targetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement >= 100 && targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else if (targetAchievement >= 150)
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;

    decimal returnRate = 0.0m;
    decimal deduction = 0.0m;
    decimal finalCommission = originalCommission;

    if (grossMonthlySalesRevenue == 0)
    {
        returnRate = 0.0m;
    }
    else
    {
        returnRate = returnedProductsValue / grossMonthlySalesRevenue * 100m;



        if (returnRate > 10)
        {
            deduction = originalCommission * 0.50m;
            finalCommission = originalCommission - deduction;
        }
        else if (returnRate == 10)
        {
            deduction = 0.0m;
        }

    }
    decimal bonus = 0.0m;

    if (targetAchievement >= 150 && returnRate <= 5)
    {
        bonus = 2000.00m;
    }

    decimal finalCompensation = basicMonthlySalary + finalCommission + bonus;

    // ========== REPORT ==========

    string performanceStatus = "";
    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding.";
        Console.WriteLine(performanceStatus);
    }
    else if (targetAchievement >= 100 && targetAchievement < 150)
    {
        performanceStatus = " Target Achieved.";
    }
    else if (targetAchievement >= 50 && targetAchievement < 100)
    {
        performanceStatus = " Below Target.";
    }
    else if (targetAchievement < 50)
    {
        performanceStatus = "Needs Improvement.";
    }

    Console.WriteLine("==================================================");
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");

    Console.WriteLine("Name                : " + employeeName);
    Console.WriteLine($"Basic Salary        :  {basicMonthlySalary:N2} +   EGP");
    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Gross Sales         :  {grossMonthlySalesRevenue:N2}  EGP");
    Console.WriteLine($"Returned Products   :  {returnedProductsValue:N2}    EGP");
    Console.WriteLine($"Net sales           :  {netSales:N2}  EGP");
    Console.WriteLine($"Monthly Target      :  {monthlySalesTarget:N2}  EGP");
    Console.WriteLine($"Target Achievement  :  {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate         :  {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Commission Rate     :  {commissionRate * 100:N2}%");
    Console.WriteLine($"Original Commission :  {originalCommission:N2}  EGP");
    Console.WriteLine($"Commission Deduction:  {deduction:N2}  EGP");
    Console.WriteLine($"Final Commission    :  {finalCommission:N2}  EGP");
    Console.WriteLine($"Performance Bonus   :  {bonus:N2}   EGP");
    Console.WriteLine("--------------------------------------------------");

    Console.WriteLine($"Final Compensation  :  {finalCompensation:N2}  EGP");
    Console.WriteLine($"Performance Status  :  {performanceStatus}");


}
else
{

    Console.WriteLine(errorMessage);

}