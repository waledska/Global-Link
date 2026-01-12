using System;
using System.Collections.Generic;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class UserLanguage : Entity
    {
        public string UserId { get; set; } = default!;
        public string LanguageCode { get; set; } = default!;
        public string Fluency { get; set; } = "Conversational"; // Basic/Conversational/Fluent/Native
    }
}
