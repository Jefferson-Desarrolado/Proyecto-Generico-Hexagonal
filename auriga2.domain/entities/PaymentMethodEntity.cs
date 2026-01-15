namespace auriga2.domain.entities;
public class PaymentMethodEntity
{
    public System.Int32 Id { get; set; }
    public System.String Name { get; set; }
    public System.String Description { get; set; }
    public System.String Type { get; set; }
    public System.Boolean IsActive { get; set; }
}