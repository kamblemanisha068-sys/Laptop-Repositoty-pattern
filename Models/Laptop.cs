using System;
using System.Collections.Generic;

namespace RepositoryLaptop.Models;

public partial class Laptop
{
    public int LaptopId { get; set; }

    public string? Name { get; set; }

    public int? Price { get; set; }

    public string? CompanyName { get; set; }
}
