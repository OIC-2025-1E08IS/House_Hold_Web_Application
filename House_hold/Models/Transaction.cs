using System;
using System.Collections.Generic;

namespace House_hold.Models;

public partial class Transaction
{
    public int TranId { get; set; }

    public DateTime TranDate { get; set; }

    public bool TranType { get; set; }

    public decimal TranAmount { get; set; }

    public string TranNote { get; set; } = null!;

    public decimal Balance { get; set; }
}
