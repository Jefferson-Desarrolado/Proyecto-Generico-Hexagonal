namespace auriga2.infraestructure.application.models;
public class PaymentMethodModel
{
    public System.Int32? Id { get; set; }
    public System.String Name { get; set; }
    public System.String Description { get; set; }
    public System.String Type { get; set; }
    public System.Boolean IsActive { get; set; }
}