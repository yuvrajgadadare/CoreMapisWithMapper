using System;
using System.Collections.Generic;

namespace CoreMapisWithMapper.Models;

public partial class Tblstate
{
    public int StateId { get; set; }

    public string StateName { get; set; } = null!;

    public virtual ICollection<Tblcity> Tblcities { get; set; } = new List<Tblcity>();
}
