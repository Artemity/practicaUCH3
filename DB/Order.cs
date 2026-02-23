using System;
using System.Collections.Generic;

namespace OOO_Posuda.DB;

public partial class Order
{
    public int OrderId { get; set; }

    public int OrderNumber { get; set; }

    public DateTime OrderDate { get; set; }

    public DateTime OrderDeliveryDate { get; set; }

    public int OrderPickupPoint { get; set; }

    public string OrderStatus { get; set; } = null!;

    public string? ClientFullName { get; set; }

    public int PickupCode { get; set; }

    public string OrderComposition { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();
}
