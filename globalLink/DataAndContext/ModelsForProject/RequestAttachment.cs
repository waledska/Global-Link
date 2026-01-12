using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class RequestAttachment : Entity
    {
        public Guid RequestId { get; set; }
        public string Url { get; set; } = default!;
        public string? Caption { get; set; }
        public string FileName { get; set; } = default!; // For services compatibility
        public string FileType { get; set; } = default!; // For services compatibility
        public string FileSize { get; set; } = default!; // For services compatibility
    }
}
