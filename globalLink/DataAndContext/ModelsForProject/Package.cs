using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Package : Entity
    {
        public Guid RequestId { get; set; } // FK -> BuyerRequest
        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public int Quantity { get; set; } = 1;

        public decimal? WeightKg { get; set; }
        public decimal? LengthCm { get; set; }
        public decimal? WidthCm { get; set; }
        public decimal? HeightCm { get; set; }

        public decimal? DeclaredValue { get; set; }   // per-package declared value (optional)
        public string? Category { get; set; }         // optional override (same taxonomy as BuyerRequest.Category)

        public bool? IsFragile { get; set; }
        public string? BatteryType { get; set; }      // None/Li-ion/etc.
        public string? Notes { get; set; }
        
        // Navigation properties
        public BuyerRequest Request { get; set; } = default!;
    }
}
