using System;
using System.Collections.Generic;
using globalLink.DataAndContext.ModelsForIdentity;

namespace globalLink.DataAndContext.ModelsForProject
{
    public class Message : Entity
    {
        public Guid ConversationId { get; set; }
        public string FromUserId { get; set; } = default!;
        public string Body { get; set; } = default!;
        public string MessageType { get; set; } = "Text"; // Text/Image/File
        public string? AttachmentUrl { get; set; }
        public string? FileUrl { get; set; }
        public string FileName { get; set; } = default!; // For services compatibility
        public string FileSize { get; set; } = default!; // For services compatibility
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        
        // Navigation properties
        public Conversation Conversation { get; set; } = default!;
        public ApplicationUser FromUser { get; set; } = default!;
    }
}
