using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class UserAddress : Entity
    {
        public string UserId { get; set; } = default!;
        public string Label { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Line1 { get; set; } = default!;
        public string? Line2 { get; set; }
        public string? PostalCode { get; set; }
        public decimal? Lat { get; set; }
        public decimal? Lng { get; set; }
        public bool IsDefault { get; set; } = false;
        public string Address { get; set; } = default!;
    }
}
