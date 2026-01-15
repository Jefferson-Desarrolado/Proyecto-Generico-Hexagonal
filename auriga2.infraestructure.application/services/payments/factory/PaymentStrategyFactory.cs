using System;
using System.Collections.Generic;
using auriga2.infraestructure.application.services.payments.interfaces;
using auriga2.infraestructure.application.services.payments.strategies;

namespace auriga2.infraestructure.application.services.payments.factory;
public static class PaymentStrategyFactory
{
    private static readonly Dictionary<string, Func<IPaymentStrategy>> _strategies = new()
    {
        { "creditcard", () => new CreditCardPaymentStrategy() },
        { "paypal", () => new PayPalPaymentStrategy() }
    };

    public static IPaymentStrategy CreateStrategy(string type)
    {
        if (_strategies.TryGetValue(type.ToLower(), out var strategyFunc))
        {
            return strategyFunc();
        }
        throw new ArgumentException("Invalid payment type");
    }
}