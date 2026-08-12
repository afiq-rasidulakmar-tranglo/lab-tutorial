public class CustomerReportService
{
    const decimal HighValueThreshold = 10000m;
    const string VipCustomerType = "VIP";
    const string RegularCustomerType = "Regular";
    const string HighValueCategory = "High Value";
    const string NormalCategory = "Normal";
    const string NameRequiredError = "ERROR: Customer name required";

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

    static bool IsCustomerNameMissing(string customerName)
    {
        return customerName == null || customerName == "";
    }

    static string GetCustomerTypeLabel(string customerType)
    {
        if (customerType == VipCustomerType)
        {
            return VipCustomerType;
        }

        return RegularCustomerType;
    }

    static string GetCustomerCategoryLabel(decimal amount)
    {
        if (amount > HighValueThreshold)
        {
            return HighValueCategory;
        }

        return NormalCategory;
    }

    static string BuildActiveReport(string customerName, string type, decimal amount, string category)
    {
        return
            "Customer: " + customerName +
            ", Type: " + type +
            ", Amount: RM" + amount +
            ", Status: Active" +
            ", Category: " + category;
    }

    static string BuildInactiveReport(string customerName)
    {
        return
            "Customer: " + customerName +
            ", Status: Inactive";
    }
}