using auriga2.domain.models;

using auriga2.domain.models;
using auriga2.infraestructure.application.models;

namespace auriga2.infraestructure.application
{
    public partial interface IApplicationService
    {
        PaymentMethodModel CreatePaymentMethod(PaymentMethodModel paymentMethodModel);
        PaymentMethodModel UpdatePaymentMethod(PaymentMethodModel paymentMethodModel);
        bool DeletePaymentMethod(int id);
        PagedCollection<PaymentMethodModel> GetAllPaymentMethods(int offset, int limit);
        string ProcessPayment(string type, decimal amount, string details);
    }
}
