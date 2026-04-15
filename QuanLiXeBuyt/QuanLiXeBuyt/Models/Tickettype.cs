using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Tickettype
{
    public int TypeId { get; set; }

    public string? TypeName { get; set; }

    public int? Price { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
