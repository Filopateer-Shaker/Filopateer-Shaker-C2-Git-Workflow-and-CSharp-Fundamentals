// ========== EMPLOYEE DATA ==========

string employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000m;
decimal grossMonthlySalesRevenue = 210_000m;
decimal returnedProductsValue = 6000m;
decimal monthlySalesTarget = 120_000m;

// ========== VALIDATION ==========

bool isValid = true;
string errorMessage = "";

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

    decimal targetAchievement = (netSales / monthlySalesTarget) * 100;

    decimal commissionRate;
    decimal returnRate;

    if (grossMonthlySalesRevenue == 0)
    {
        returnRate = 0;
    }
    else
    {
        returnRate = (returnedProductsValue / grossMonthlySalesRevenue) * 100;
    }

    decimal performanceBonus = 0;

    if (targetAchievement >= 150 && returnRate <= 5)
    {
        performanceBonus = 2000m;
    }

    if (targetAchievement < 50)
    {
        commissionRate = 0;
    }
    else if (targetAchievement >= 50 && targetAchievement < 100)
    {
        commissionRate = 0.02m;
    }
    else if (targetAchievement >= 100 && targetAchievement < 150)
    {
        commissionRate = 0.05m;
    }
    else
    {
        commissionRate = 0.08m;
    }

    decimal originalCommission = netSales * commissionRate;

    decimal deduction = 0;

    if (returnRate > 10)
    {
        deduction = originalCommission / 2;
    }

    decimal finalCommission = originalCommission - deduction;

    decimal finalCompensation =
        basicMonthlySalary + finalCommission + performanceBonus;

    // ========== PERFORMANCE STATUS ==========

    string performanceStatus;

    if (targetAchievement >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    // ========== REPORT ==========

    Console.WriteLine("==========================================");
    Console.WriteLine("       MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==========================================");

    Console.WriteLine($"Employee Name       : {employeeName}");
    Console.WriteLine($"Basic Salary        : {basicMonthlySalary:N2} EGP");

    Console.WriteLine("------------------------------------------");

    Console.WriteLine($"Gross Sales         : {grossMonthlySalesRevenue:N2} EGP");
    Console.WriteLine($"Returned Products   : {returnedProductsValue:N2} EGP");
    Console.WriteLine($"Net Sales           : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target      : {monthlySalesTarget:N2} EGP");
    Console.WriteLine($"Target Achievement  : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate         : {returnRate:N2}%");

    Console.WriteLine("------------------------------------------");

    Console.WriteLine($"Commission Rate     : {commissionRate * 100:0.##}%");
    Console.WriteLine($"Original Commission : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction: {deduction:N2} EGP");
    Console.WriteLine($"Final Commission    : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus   : {performanceBonus:N2} EGP");

    Console.WriteLine("------------------------------------------");

    Console.WriteLine($"Final Compensation  : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status  : {performanceStatus}");

    Console.WriteLine("==========================================");
}
else
{
    Console.WriteLine(errorMessage);
}
