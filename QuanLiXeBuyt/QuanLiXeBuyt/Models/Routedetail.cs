using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Routedetail
{
    public string RouteId { get; set; } = null!;

    public int StopId { get; set; }

    public int? StopOrder { get; set; }

    public sbyte Direction { get; set; }

    public virtual Route Route { get; set; } = null!;

    public virtual Stop Stop { get; set; } = null!;
}
