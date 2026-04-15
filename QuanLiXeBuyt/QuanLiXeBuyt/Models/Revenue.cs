using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Revenue
{
    public int RevenueId { get; set; }

    public int? AssignmentId { get; set; }

    public int? TotalTicketsSold { get; set; }

    public int? TotalAmount { get; set; }

    public DateOnly? ReportDate { get; set; }

    public virtual Assignment? Assignment { get; set; }
}
