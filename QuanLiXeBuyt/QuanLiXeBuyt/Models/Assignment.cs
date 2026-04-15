using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Assignment
{
    public int AssignmentId { get; set; }

    public string? RouteId { get; set; }

    public int? BusId { get; set; }

    public int? DriverId { get; set; }

    public DateOnly? AssignedDate { get; set; }

    public int? Shift { get; set; }

    public virtual Bus? Bus { get; set; }

    public virtual User? Driver { get; set; }

    public virtual ICollection<Revenue> Revenues { get; set; } = new List<Revenue>();

    public virtual Route? Route { get; set; }
}
