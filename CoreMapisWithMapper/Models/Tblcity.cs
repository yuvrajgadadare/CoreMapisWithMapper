using System;
using System.Collections.Generic;

namespace CoreMapisWithMapper.Models;

public partial class Tblcity
{
    public int CityId { get; set; }

    public string CityName { get; set; } = null!;

    public int? StateId { get; set; }

    public virtual Tblstate? State { get; set; }
}
