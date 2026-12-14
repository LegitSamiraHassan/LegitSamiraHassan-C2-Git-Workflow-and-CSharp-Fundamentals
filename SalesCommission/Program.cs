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
    decimal TargetAchievement = NetSales / MonthlySalesTarget * 100;
    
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