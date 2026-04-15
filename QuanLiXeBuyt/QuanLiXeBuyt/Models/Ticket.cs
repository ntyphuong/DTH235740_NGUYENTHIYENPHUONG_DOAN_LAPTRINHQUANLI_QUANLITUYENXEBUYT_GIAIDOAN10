using System;
using System.Collections.Generic;

namespace QuanLiXeBuyt.Models;

public partial class Ticket
{
    public int TicketId { get; set; }

    public string? Qrcode { get; set; }

    public int? TypeId { get; set; }

    public int? UserId { get; set; }

    public DateOnly? ExpiryDate { get; set; }

    public bool? IsActive { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Tickettype? Type { get; set; }

    public virtual User? User { get; set; }
}
