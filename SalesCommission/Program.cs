// ========== EMPLOYEE DATA ==========


string EmployeeName = "Mona Adel";
decimal BasicMonthlySalary = 8000.00m;
decimal GrossMonthlySalesRevenue = 210000.00m;
decimal ReturnedProductsValue = 6000.00m;
decimal MonthlySalesTarget = 120000.00m;


// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (isValid)
{
   // ========== CALCULATIONS ==========

//net sales (T1) << DONE >> · commission  (T3)
    decimal NetSales = GrossMonthlySalesRevenue - ReturnedProductsValue;
    decimal TargetAchievement = NetSales / MonthlySalesTarget * 100m;
    decimal Rate = 0.0m;
    
    if (TargetAchievement < 50)
    {
        Rate = 0.0m;
    } else if ( TargetAchievement >= 50 && TargetAchievement < 100)
    {
        Rate = 0.02m;
    } else if (TargetAchievement >= 100 && TargetAchievement < 150)
    {
        Rate = 0.05m;
    } else if (TargetAchievement >= 150)
    {
        Rate = 0.08m;
    }

    decimal OriginalCommission = NetSales * Rate;
    Console.WriteLine("Commission is :" + OriginalCommission);
//return rate + penalty (T4)
//bonus + final compensation (T5)


// ========== REPORT ==========
//all the Console.WriteLine lines

Console.WriteLine("Employee Name: " + EmployeeName);
Console.WriteLine("Net Sales: " + NetSales + " EGP");


} else
{
    

//print errorMessage

}