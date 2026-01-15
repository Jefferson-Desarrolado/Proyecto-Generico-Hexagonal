using auriga2.infraestructure.application.services.payments.interfaces;

namespace auriga2.infraestructure.application.services.payments.strategies;
public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public string ProcessPayment(decimal amount, string details)
    {
        // Mock implementation
        return $"Credit Card payment of {amount} processed successfully. Details: {details}";
    }
}