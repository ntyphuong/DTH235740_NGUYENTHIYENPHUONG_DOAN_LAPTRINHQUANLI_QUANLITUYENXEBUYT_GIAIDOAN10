using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Route
{
    public string RouteId { get; set; } = null!;

    public string? RouteName { get; set; }

    public int? BaseFare { get; set; }

    public int? StartStopId { get; set; }

    public int? EndStopId { get; set; }

    public virtual Stop? StartStop { get; set; }

    public virtual Stop? EndStop { get; set; }

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual ICollection<Bus> Buses { get; set; } = new List<Bus>();

    public virtual ICollection<Routedetail> Routedetails { get; set; } = new List<Routedetail>();
}
