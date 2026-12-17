// ========== EMPLOYEE DATA ==========
string Employee_name = "Mona Adel";
decimal Basic_monthly_salary = 8000m;
decimal Gross_monthly_sales_revenue = 210_000m;
decimal Returned_products_value = 6000m;
decimal Monthly_sales_target = 120_000m;

// ========== VALIDATION ==========
 
bool isValid = true;
string errorMessage = "";

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal net_sales = Gross_monthly_sales_revenue - Returned_products_value ;
    decimal target_achievement = ( net_sales / Monthly_sales_target ) * 100;
    
    // ========== REPORT ==========
    Console.WriteLine("Employee name : " + Employee_name);
    Console.WriteLine("Net sales :  " + net_sales);
}
else
{
    //   print errorMessage
}