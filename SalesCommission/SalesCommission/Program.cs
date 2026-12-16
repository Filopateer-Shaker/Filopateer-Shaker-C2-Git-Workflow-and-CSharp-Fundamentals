// ========== EMPLOYEE DATA ==========
string Employee_name = "Mona Adel";
decimal Basic_monthly_salary = 8000m;
decimal Gross_monthly_sales_revenue = 210_000m;
decimal Returned_products_value = 6000m;
decimal Monthly_sales_target = 120_000m;

// ========== VALIDATION ==========
 
bool isValid = false;
string errorMessage = "";

if (Basic_monthly_salary < 0)
{
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (Gross_monthly_sales_revenue < 0)
{
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (Returned_products_value < 0)
{
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (Returned_products_value > Gross_monthly_sales_revenue)
{
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (Monthly_sales_target <= 0)
{
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal net_sales = Gross_monthly_sales_revenue - Returned_products_value ;
    
    // ========== REPORT ==========
    Console.WriteLine("Employee name : " + Employee_name);
    Console.WriteLine("Net sales :  " + net_sales);
}
else
{
    Console.WriteLine(errorMessage);
}