using System;
using System.Collections.Generic;

namespace BtDbFirst.Models;

public partial class HocSinh
{
    public int Id { get; set; }

    public string? TenHocSinh { get; set; }

    public string? Email { get; set; }
}
