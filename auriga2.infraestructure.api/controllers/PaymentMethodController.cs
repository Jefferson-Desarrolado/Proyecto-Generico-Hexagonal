using auriga2.infraestructure.application.models;
using auriga2.infraestructure.application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace auriga2.infraestructure.api.controllers;
[Route("api/payment-methods")]
[ApiController]
[Authorize]
public class PaymentMethodController : ControllerBase
{
    private readonly IApplicationService _applicationService;
    public PaymentMethodController(IApplicationService applicationService)
    {
        this._applicationService = applicationService;
    }
    [HttpPost]
    public ActionResult CreatePaymentMethod([FromBody] PaymentMethodModel paymentMethodModel) =>
        this.Ok(this._applicationService.CreatePaymentMethod(paymentMethodModel));
    [HttpPut]
    public ActionResult UpdatePaymentMethod([FromBody] PaymentMethodModel paymentMethodModel) =>
        this.Ok(this._applicationService.UpdatePaymentMethod(paymentMethodModel));
    [HttpDelete]
    public ActionResult DeletePaymentMethod(System.Int32 id) =>
        this.Ok(this._applicationService.DeletePaymentMethod(id));
    [HttpGet]
    public ActionResult GetAllPaymentMethods(int offset, int limit) =>
        this.Ok(this._applicationService.GetAllPaymentMethods(offset, limit));
    [HttpPost("process")]
    public ActionResult ProcessPayment([FromQuery] string type, [FromQuery] decimal amount, [FromQuery] string details) =>
        this.Ok(this._applicationService.ProcessPayment(type, amount, details));
}