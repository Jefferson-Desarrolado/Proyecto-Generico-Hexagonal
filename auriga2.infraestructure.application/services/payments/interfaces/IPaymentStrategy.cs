namespace auriga2.infraestructure.application.services.payments.interfaces;
public interface IPaymentStrategy
{
    string ProcessPayment(decimal amount, string details);
}