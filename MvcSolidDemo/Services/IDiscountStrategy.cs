namespace MvcSolidDemo.Services
{
    public interface IDiscountStrategy
    {
        double ApplyDiscount(double originalPrice);
    }
    public class DefaultDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice;
    }
    public class ClearanceDiscount : IDiscountStrategy
    {
        public double ApplyDiscount(double originalPrice) => originalPrice * 0.8;
    }
}