public class OrderService
{
    const string VipCustomerType = "VIP";
    const decimal DiscountThreshold = 100m;
    const decimal VipHighSubtotalDiscountRate = 0.20m;
    const decimal VipLowSubtotalDiscountRate = 0.10m;
    const decimal StandardHighSubtotalDiscountRate = 0.05m;
    const decimal CouponDiscountRate = 0.10m;
    const int CurrencyDecimalPlaces = 2;

    public decimal CalculateFinalAmount(
        decimal subtotal,
        string customerType,
        bool hasCoupon)
    {
        ValidateSubtotal(subtotal);

        decimal total = ApplyBaseDiscount(subtotal, customerType);
        total = ApplyCouponDiscountIfEligible(total, customerType, hasCoupon);
        total = ClampToNonNegative(total);

        return RoundToCurrency(total);
    }

    static void ValidateSubtotal(decimal subtotal)
    {
        if (subtotal < 0)
        {
            throw new ArgumentException("Subtotal cannot be negative.");
        }
    }

    static decimal ApplyBaseDiscount(decimal subtotal, string customerType)
    {
        if (IsVipCustomer(customerType))
        {
            if (subtotal >= DiscountThreshold)
            {
                return ApplyPercentageDiscount(subtotal, VipHighSubtotalDiscountRate);
            }

            return ApplyPercentageDiscount(subtotal, VipLowSubtotalDiscountRate);
        }

        if (subtotal >= DiscountThreshold)
        {
            return ApplyPercentageDiscount(subtotal, StandardHighSubtotalDiscountRate);
        }

        return subtotal;
    }

    static decimal ApplyCouponDiscountIfEligible(decimal total, string customerType, bool hasCoupon)
    {
        if (hasCoupon && !IsVipCustomer(customerType))
        {
            return ApplyPercentageDiscount(total, CouponDiscountRate);
        }

        return total;
    }

    static bool IsVipCustomer(string customerType)
    {
        return customerType == VipCustomerType;
    }

    static decimal ApplyPercentageDiscount(decimal amount, decimal discountRate)
    {
        return amount - (amount * discountRate);
    }

    static decimal ClampToNonNegative(decimal amount)
    {
        if (amount < 0)
        {
            return 0;
        }

        return amount;
    }

    static decimal RoundToCurrency(decimal amount)
    {
        return Math.Round(amount, CurrencyDecimalPlaces);
    }
}