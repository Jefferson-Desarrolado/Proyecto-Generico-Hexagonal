using auriga2.domain.models;
using auriga2.domain.entities;
using auriga2.infraestructure.util;
using auriga2.infraestructure.util.exceptions;
using auriga2.infraestructure.application.models;
using auriga2.infraestructure.application.services.payments.factory;
using auriga2.infraestructure.application.services.payments.interfaces;

namespace auriga2.infraestructure.application;
public partial class ApplicationService : IApplicationService
{
    public PaymentMethodModel CreatePaymentMethod(PaymentMethodModel paymentMethodModel)
    {
        PaymentMethodEntity paymentMethodEntity = this._mapper.Map<PaymentMethodEntity>(paymentMethodModel);
        this._paymentMethodRepository.AddSync(paymentMethodEntity);
        return this._mapper.Map<PaymentMethodModel>(paymentMethodEntity);
    }

    public PaymentMethodModel UpdatePaymentMethod(PaymentMethodModel paymentMethodModel)
    {
        PaymentMethodEntity paymentMethodEntity = this._paymentMethodRepository.FirstOrDefaultSync(x => x.Id == paymentMethodModel.Id);
        if (null == paymentMethodEntity) throw new CustomException(ExceptionSettings.NOT_FOUND);
        paymentMethodEntity = this._mapper.Map(paymentMethodModel, paymentMethodEntity);
        this._paymentMethodRepository.UpdateSync(paymentMethodEntity);
        return this._mapper.Map<PaymentMethodModel>(paymentMethodEntity);
    }

    public bool DeletePaymentMethod(int id)
    {
        PaymentMethodEntity paymentMethodEntity = this._paymentMethodRepository.FirstOrDefaultSync(x => x.Id == id);
        if (null == paymentMethodEntity) throw new CustomException(ExceptionSettings.NOT_FOUND);
        this._paymentMethodRepository.RemoveSync(paymentMethodEntity);
        return true;
    }

    public PagedCollection<PaymentMethodModel> GetAllPaymentMethods(int offset, int limit)
    {
        PagedCollection<PaymentMethodEntity> paymentMethodEntityList = new PagedCollection<PaymentMethodEntity>();
        List<string> navigationsProperties = new List<string>();
        paymentMethodEntityList = this._paymentMethodRepository.GetPaginWhereSync(x => true, offset, limit, navigationsProperties);
        return new PagedCollection<PaymentMethodModel>()
        {
            Limit = paymentMethodEntityList.Limit,
            Offset = paymentMethodEntityList.Offset,
            Size = paymentMethodEntityList.Size,
            Items = this._mapper.Map<PaymentMethodModel[]>(paymentMethodEntityList.Items)
        };
    }

    public string ProcessPayment(string type, decimal amount, string details)
    {
        IPaymentStrategy strategy = PaymentStrategyFactory.CreateStrategy(type);
        return strategy.ProcessPayment(amount, details);
    }
}