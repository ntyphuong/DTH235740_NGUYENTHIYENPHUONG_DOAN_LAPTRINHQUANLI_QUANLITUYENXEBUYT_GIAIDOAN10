using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Stop
{
    public int StopId { get; set; }

    public string? StopName { get; set; }

    public double? Latitude { get; set; }

    public double? Longitude { get; set; }

    public virtual ICollection<Routedetail> Routedetails { get; set; } = new List<Routedetail>();
}
