using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{

    public class Notification : Entity
    {
        public string UserId { get; set; } = default!;
        public string Type { get; set; } = default!;
        public string Title { get; set; } = default!;
        public string Body { get; set; } = default!;
        public string Message { get; set; } = default!; // For services compatibility
        public string Data { get; set; } = default!; // For services compatibility
        public string? DataJson { get; set; }
        public string ActionUrl { get; set; } = default!; // For services compatibility
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; } // For services compatibility
    }
}
