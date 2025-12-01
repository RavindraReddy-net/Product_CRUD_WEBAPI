using System;
using System.Collections.Generic;

namespace Product_CRUD_WEBAPI;

public partial class Product
{
    public int ProductId { get; set; }

    public string? ProductName { get; set; }

    public string? ProductDesc { get; set; }

    public int? ProductCost { get; set; }
}
