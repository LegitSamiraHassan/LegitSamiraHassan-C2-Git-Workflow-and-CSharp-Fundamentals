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

   decimal NetSales = GrossMonthlySalesRevenue - ReturnedProductsValue;
//net sales (T1) · commission (T3)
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