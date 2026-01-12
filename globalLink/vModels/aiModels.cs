namespace globalLink.vModels
{
    // AI models for traveler registration (only 3 models needed)
    
    // 1. Identity Card Validation Result
    public class IdentityCardValidationResult
    {
        public bool IsValid { get; set; }
        public bool IsRealDocument { get; set; }
        public string Country { get; set; } = default!;
        public string DocumentType { get; set; } = default!; // National ID, Passport, etc.
        public decimal ConfidenceScore { get; set; }
        public string Status { get; set; } = default!; // Valid, Invalid, Suspicious, Error
        public string[] DetectedIssues { get; set; } = new string[0];
        public string? Reason { get; set; }
        public DateTime ProcessedAt { get; set; }
    }

    // 2. Face Match Result
    public class FaceMatchResult
    {
        public bool IsMatch { get; set; }
        public decimal MatchConfidence { get; set; }
        public string Status { get; set; } = default!; // Match, NoMatch, Error, LowQuality
        public string? Reason { get; set; }
        public DateTime ProcessedAt { get; set; }
    }

    // 3. Document Data Extraction Result
    public class DocumentDataExtractionResult
    {
        public bool IsSuccessful { get; set; }
        public string Status { get; set; } = default!; // Success, Failed, Partial
        public Dictionary<string, string> ExtractedData { get; set; } = new Dictionary<string, string>();
        public decimal ConfidenceScore { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime ProcessedAt { get; set; }
        
        // Common fields that might be extracted
        public string? FullName { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DateOfBirth { get; set; }
        public string? NationalId { get; set; }
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        public string? Gender { get; set; }
        public string? ExpiryDate { get; set; }
    }
}
