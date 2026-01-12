namespace globalLink.vModels
{
    public class registerResult
    {
        public string name { get; set; } = default!;
        public string email { get; set; } = default!;
        public string token { get; set; } = default!;
        public DateTime? ExpiresOn { get; set; }
        public string Message { get; set; } = default!;
        public bool IsAuthenticated { get; set; }
        public string Token { get; set; } = default!;
    }
}
