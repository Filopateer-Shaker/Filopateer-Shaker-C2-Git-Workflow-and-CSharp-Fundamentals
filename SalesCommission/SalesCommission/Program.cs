// ========== EMPLOYEE DATA ==========
string Employee_name = "Mona Adel";
decimal Basic_monthly_salary = 8000m;
decimal Gross_monthly_sales_revenue = 210_000m;
decimal Returned_products_value = 6000m;
decimal Monthly_sales_target = 120_000m;

// ========== VALIDATION ==========
 
bool isValid = true;
string errorMessage = "";

if (Basic_monthly_salary < 0)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (Gross_monthly_sales_revenue < 0)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (Returned_products_value < 0)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (Returned_products_value > Gross_monthly_sales_revenue)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (Monthly_sales_target <= 0)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal net_sales = Gross_monthly_sales_revenue - Returned_products_value ;
    decimal target_achievement = ( net_sales / Monthly_sales_target ) * 100;
    decimal rate;
    decimal return_rate ;
    if (Gross_monthly_sales_revenue == 0)
    {
        return_rate = 0;
    }
    else
    {
        return_rate = Returned_products_value / Gross_monthly_sales_revenue * 100;
    }
    decimal Performance_bonus = 0;
    if (target_achievement >= 150 && return_rate <= 5)
    {
        Performance_bonus = 2000m;
    }
    if (target_achievement < 50)
    {
        rate = 0;
    }
    else if (target_achievement >= 50 && target_achievement < 100)
    {
        rate = 0.02m;
    }
    else if (target_achievement >= 100 && target_achievement < 150)
    {
        rate = 0.05m;
    }
    else
    {
        rate = 0.08m;
    }
    decimal original_commission = (net_sales * rate);

    decimal deduction = 0;
    
    if (return_rate > 10)
    {
        deduction = original_commission / 2 ;
    }

    decimal final_commission = original_commission - deduction;
    decimal final_compensation = (Basic_monthly_salary + final_commission + Performance_bonus);
    
    // ========== REPORT ==========
    string performance_status;
    if (target_achievement >= 150m)
    {
        performance_status = "Outstanding";
    }
    else if (target_achievement >= 100m)
    {
        performance_status = "Target Achieved";
    }
    else if (target_achievement >= 50m)
    {
        performance_status = "Below Target";
    }
    else
    {
        performance_status = "Needs Improvement";
    }
    
    Console.WriteLine("==========================================");
    Console.WriteLine("==========================================");
    Console.WriteLine("               MONTHLY SALES COMPENSATION REPORT               ");
    Console.WriteLine("==========================================");
    Console.WriteLine($"Employee Name      : {Employee_name}");
    Console.WriteLine($"Basic Salary       : {Basic_monthly_salary:N2} EGP");
    Console.WriteLine("------------------------------------------");
    Console.WriteLine($"Gross Sales        : {Gross_monthly_sales_revenue:N2} EGP");
    Console.WriteLine($"Returned Products  : {Returned_products_value:N2} EGP");
    Console.WriteLine($"Net Sales          : {net_sales:N2} EGP");
    Console.WriteLine($"Monthly Target     : {Monthly_sales_target:N2} EGP");
    Console.WriteLine($"Target Achievement : {target_achievement:N2}%");
    Console.WriteLine($"Return Rate         : {return_rate:N2}%");
    Console.WriteLine("------------------------------------------");
    Console.WriteLine($"Commission Rate     : {rate * 100:0.##}%");
    Console.WriteLine($"Original Commission : {original_commission:N2} EGP");
    Console.WriteLine($"Commission Deduction: {deduction:N2} EGP");
    Console.WriteLine($"Final Commission    : {final_commission:N2} EGP");
    Console.WriteLine($"Performance Bonus   : {Performance_bonus:N2} EGP");
    Console.WriteLine($"Final Compensation  : {final_compensation:N2} EGP");
    Console.WriteLine($"Performance Status  : {performance_status}");
}
else
{
    Console.WriteLine(errorMessage);
}