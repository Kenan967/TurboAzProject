using System;
using System.Collections.Generic;

namespace TurboAzProject.Models;

public partial class Car
{
    public int Id { get; set; }

    public string? Marka { get; set; }

    public string? Model { get; set; }

    public string? BanNovu { get; set; }

    public int? Yurush { get; set; }

    public int? BuraxilisIli { get; set; }

    public string? Reng { get; set; }

    public decimal? Qiymet { get; set; }

    public string? Yanacaq { get; set; }

    public bool? IsNew { get; set; }
}
