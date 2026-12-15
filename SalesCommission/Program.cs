// ========== EMPLOYEE DATA ==========


string EmployeeName = "Mona Adel";
decimal BasicMonthlySalary = 8000.00m;
decimal GrossMonthlySalesRevenue = 210000.00m;
decimal ReturnedProductsValue = 6000.00m;
decimal MonthlySalesTarget = 120000.00m;


// ========== VALIDATION ==========
string errorMessage = "";

bool isValid = true;
if (BasicMonthlySalary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
    Console.WriteLine(errorMessage);
} else if (GrossMonthlySalesRevenue < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
    Console.WriteLine(errorMessage);
} else if (ReturnedProductsValue < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
    Console.WriteLine(errorMessage);
} else if (ReturnedProductsValue > GrossMonthlySalesRevenue)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
    Console.WriteLine(errorMessage);
} else if (MonthlySalesTarget < 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
    Console.WriteLine(errorMessage);
}

if (isValid)
{
   // ========== CALCULATIONS ==========

//net sales (T1) << DONE >> · commission  (T3)
    decimal NetSales = GrossMonthlySalesRevenue - ReturnedProductsValue;
    decimal TargetAchievement = NetSales / MonthlySalesTarget * 100m;
    decimal CommissionRate = 0.0m;
    
    if (TargetAchievement < 50)
    {
        CommissionRate = 0.0m;
    } else if ( TargetAchievement >= 50 && TargetAchievement < 100)
    {
        CommissionRate = 0.02m;
    } else if (TargetAchievement >= 100 && TargetAchievement < 150)
    {
        CommissionRate = 0.05m;
    } else if (TargetAchievement >= 150)
    {
        CommissionRate = 0.08m;
    }

    decimal OriginalCommission = NetSales * CommissionRate;
//return rate + penalty (T4)
     // ReturnedProductsValue / GrossMonthlySalesRevenue * 100;

    decimal ReturnRate = 0.0m;
    decimal Deducation = 0.0m;
    decimal FinalCommission = OriginalCommission;

    if (GrossMonthlySalesRevenue == 0)
    {
        ReturnRate = 0.0m;
    }
        else
        {
            ReturnRate = ReturnedProductsValue / GrossMonthlySalesRevenue * 100m;
        


        if (ReturnRate > 10)
            {
                Deducation = OriginalCommission * 0.50m;
                FinalCommission = OriginalCommission - Deducation;
                Console.WriteLine("Final commission after deduction is :" + FinalCommission);

            } else if ( ReturnRate == 10)
                {
                        Deducation = 0.0m;
                }
            
        }
//bonus + final compensation (T5)
 decimal Bonus = 0.0m;

if (TargetAchievement >= 150 && ReturnRate <= 5)
    {
        Bonus = 2000.00m; 
    }

decimal FinalCompensation = BasicMonthlySalary + FinalCommission + Bonus;

// ========== REPORT ==========
//all the Console.WriteLine lines

string PerformanceStatus = "";
if (TargetAchievement >= 150){
    PerformanceStatus = "Outstanding.";
    Console.WriteLine(PerformanceStatus);
} else if (TargetAchievement >= 100 && TargetAchievement < 150)
    {
        PerformanceStatus = " Target Achieved.";
        Console.WriteLine(PerformanceStatus);
    } else if (TargetAchievement >= 50 && TargetAchievement < 100)
    {
        PerformanceStatus = " Below Target.";
        Console.WriteLine(PerformanceStatus);
    } else if (TargetAchievement < 50)
    {
        PerformanceStatus = "Needs Improvement.";
        Console.WriteLine(PerformanceStatus);
    }

Console.WriteLine("==================================================");
Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
Console.WriteLine("==================================================");

Console.WriteLine("Name                :" + EmployeeName);
Console.WriteLine("Basic Salary        :" + BasicMonthlySalary);
Console.WriteLine("--------------------------------------------------");

Console.WriteLine("Gross Sales         :" + GrossMonthlySalesRevenue);
Console.WriteLine("Returned Products   :" + ReturnedProductsValue);
Console.WriteLine("Net sales           :" + NetSales);
Console.WriteLine("Monthly Target      :" + MonthlySalesTarget);
Console.WriteLine("Target Achievement  :" + TargetAchievement + "%");
Console.WriteLine("Return Rate         :" + ReturnRate.ToString("N2") + "%");
Console.WriteLine("--------------------------------------------------");

Console.WriteLine("Commission Rate     :" + CommissionRate * 100 + "%");
Console.WriteLine("Original Commission :" + OriginalCommission);
Console.WriteLine("Commission Deduction:" + Deducation);
Console.WriteLine("Final Commission    :" + FinalCommission);
Console.WriteLine("Performance Bonus   :" + Bonus);
Console.WriteLine("--------------------------------------------------");

Console.WriteLine("Final Compensation  :" + FinalCompensation);
Console.WriteLine("Performance Status  :" + PerformanceStatus);


} else
{
    

//print errorMessage

}