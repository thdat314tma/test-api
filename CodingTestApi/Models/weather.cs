using System;
using System.Collections.Generic;

namespace CodingTestApi.Models;

public partial class weather
{
    public Guid id { get; set; }

    public string city { get; set; } = null!;

    public decimal temperature { get; set; }

    public decimal humidity { get; set; }

    public string description { get; set; } = null!;

    public DateTime? last_updated { get; set; }

    public DateTime? created_at { get; set; }

    public DateTime? updated_at { get; set; }
}
