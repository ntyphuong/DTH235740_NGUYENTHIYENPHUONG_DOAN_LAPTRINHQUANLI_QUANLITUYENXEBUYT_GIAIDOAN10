using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Bus
{
    public int BusId { get; set; }

    public string? LicensePlate { get; set; }

    public string? Status { get; set; }

    public string? ImagePath { get; set; }

    public string? RouteId { get; set; }

    public virtual ICollection<Assignment> Assignments { get; set; } = new List<Assignment>();

    public virtual Route? Route { get; set; }
}
