using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public interface IPaymentProcessor
{
    void ProcessPayment(decimal amount);
}
public class PayPalPaymentProcessor : IPaymentProcessor
{
    public void ProcessPayment(decimal amount)
    {
    }
}
public class StripePaymentService
{
    public void ExecutePayment(decimal amount) { }
}
public class StripeAdapter : IPaymentProcessor
{
    private readonly StripePaymentService _serviceA;
    public StripeAdapter(StripePaymentService serviceA)
    {
        _serviceA = serviceA;
    }
    public void ProcessPayment(decimal amount)
    {
        _serviceA.ExecutePayment(amount);
    }
}
class Program
{
    static void Main(string[] args)
    {
        IPaymentProcessor payPal = new PayPalPaymentProcessor();
        payPal.ProcessPayment(100.0m);
        StripePaymentService stripe = new StripePaymentService();
        IPaymentProcessor stripeAdapter = new StripeAdapter(stripe);
        stripeAdapter.ProcessPayment(200.0m);
    }
}