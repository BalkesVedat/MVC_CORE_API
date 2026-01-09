using System;
using System.Collections.Generic;

namespace NorthwindAPI.Models;

public partial class Urunler
{
    public int UrunId { get; set; }

    public string UrunAd { get; set; } = null!;

    public decimal Fiyat { get; set; }
}
