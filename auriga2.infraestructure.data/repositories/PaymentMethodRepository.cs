using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using auriga2.domain.entities;
using auriga2.domain.models;
using System.Threading.Tasks;

namespace auriga2.infraestructure.data.repositories;
public class PaymentMethodRepository
{
    private readonly List<PaymentMethodEntity> _mockData = new List<PaymentMethodEntity>
    {
        new PaymentMethodEntity { Id = 1, Name = "Credit Card", Description = "Payment via credit card", Type = "CreditCard", IsActive = true },
        new PaymentMethodEntity { Id = 2, Name = "PayPal", Description = "Payment via PayPal", Type = "PayPal", IsActive = true },
        new PaymentMethodEntity { Id = 3, Name = "Bank Transfer", Description = "Direct bank transfer", Type = "BankTransfer", IsActive = false }
    };

    // Implemented methods
    public void AddSync(PaymentMethodEntity entity)
    {
        entity.Id = _mockData.Max(x => x.Id) + 1;
        _mockData.Add(entity);
    }

    public void UpdateSync(PaymentMethodEntity entity)
    {
        var existing = _mockData.FirstOrDefault(x => x.Id == entity.Id);
        if (existing != null)
        {
            existing.Name = entity.Name;
            existing.Description = entity.Description;
            existing.Type = entity.Type;
            existing.IsActive = entity.IsActive;
        }
    }

    public void RemoveSync(PaymentMethodEntity entity)
    {
        _mockData.Remove(entity);
    }

    public PaymentMethodEntity FirstOrDefaultSync(Expression<Func<PaymentMethodEntity, bool>> where)
    {
        return _mockData.AsQueryable().FirstOrDefault(where);
    }

    public PaymentMethodEntity FirstOrDefaultSync(Expression<Func<PaymentMethodEntity, bool>> where, List<string> navigationProperties)
    {
        return _mockData.AsQueryable().FirstOrDefault(where);
    }

    public PagedCollection<PaymentMethodEntity> GetPaginWhereSync(Expression<Func<PaymentMethodEntity, bool>> where, int offset, int limit, List<string> navigationProperties)
    {
        var query = _mockData.AsQueryable().Where(where);
        var count = query.Count();
        var items = query.Skip(offset).Take(limit).ToArray();
        return new PagedCollection<PaymentMethodEntity>
        {
            Items = items,
            Offset = offset,
            Limit = limit,
            Size = count
        };
    }
}