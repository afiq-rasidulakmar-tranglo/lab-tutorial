public class CustomerReportService
{
    private const decimal HighValueThreshold = 10000m;
    private const string VipCustomerType = "VIP";
    private const string RegularCustomerType = "Regular";
    private const string HighValueCategory = "High Value";
    private const string NormalCategory = "Normal";
    private const string NameRequiredError = "ERROR: Customer name required";

    public string GenerateReport(
        string customerName,
        string customerType,
        decimal amount,
        bool isActive)
    {
        if (IsCustomerNameMissing(customerName))
        {
            return NameRequiredError;
        }

        if (!isActive)
        {
            return BuildInactiveReport(customerName);
        }

        string customerTypeLabel = GetCustomerTypeLabel(customerType);
        string customerCategoryLabel = GetCustomerCategoryLabel(amount);

        return BuildActiveReport(customerName, customerTypeLabel, amount, customerCategoryLabel);
    }

    private static bool IsCustomerNameMissing(string customerName)
    {
        return customerName == null || customerName == "";
    }

    private static string GetCustomerTypeLabel(string customerType)
    {
        if (customerType == VipCustomerType)
        {
            return VipCustomerType;
        }

        return RegularCustomerType;
    }

    private static string GetCustomerCategoryLabel(decimal amount)
    {
        if (amount > HighValueThreshold)
        {
            return HighValueCategory;
        }

        return NormalCategory;
    }

    private static string BuildActiveReport(string customerName, string type, decimal amount, string category)
    {
        return
            "Customer: " + customerName +
            ", Type: " + type +
            ", Amount: RM" + amount +
            ", Status: Active" +
            ", Category: " + category;
    }

    private static string BuildInactiveReport(string customerName)
    {
        return
            "Customer: " + customerName +
            ", Status: Inactive";
    }
}