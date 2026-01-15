using auriga2.infraestructure.application.services.payments.interfaces;

namespace auriga2.infraestructure.application.services.payments.strategies;
public class PayPalPaymentStrategy : IPaymentStrategy
{
    public string ProcessPayment(decimal amount, string details)
    {
        // Mock implementation
        return $"PayPal payment of {amount} processed successfully. Details: {details}";
    }
}