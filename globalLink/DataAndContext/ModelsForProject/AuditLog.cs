using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class AuditLog : Entity
    {
        public string? UserId { get; set; }
        public string Action { get; set; } = default!;
        public string EntityName { get; set; } = default!;
        public string EntityId { get; set; } = default!;
        public string? BeforeJson { get; set; }
        public string? AfterJson { get; set; }
    }
}
