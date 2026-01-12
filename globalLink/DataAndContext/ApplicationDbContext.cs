using globalLink.DataAndContext.ModelsForIdentity;
using globalLink.DataAndContext.ModelsForProject;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace globalLink.DataAndContext
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<UserIdentityDoc> UserIdentityDocs => Set<UserIdentityDoc>();
        public DbSet<UserAddress> UserAddresses => Set<UserAddress>();
        public DbSet<UserLanguage> UserLanguages => Set<UserLanguage>();
        public DbSet<Rating> Ratings => Set<Rating>();
        public DbSet<BuyerRequest> BuyerRequests => Set<BuyerRequest>();
        public DbSet<RequestAttachment> RequestAttachments => Set<RequestAttachment>();
        public DbSet<TravelerTrip> TravelerTrips => Set<TravelerTrip>();
        public DbSet<Offer> Offers => Set<Offer>();
        public DbSet<OfferCounter> OfferCounters => Set<OfferCounter>();
        public DbSet<Match> Matches => Set<Match>();
        public DbSet<EscrowTransaction> EscrowTransactions => Set<EscrowTransaction>();
        public DbSet<Payout> Payouts => Set<Payout>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<Notification> Notifications => Set<Notification>();
        public DbSet<Dispute> Disputes => Set<Dispute>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        // NEW
        public DbSet<Package> Packages => Set<Package>();
        public DbSet<OfferMessage> OfferMessages => Set<OfferMessage>();
        public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
        public DbSet<StoredFile> StoredFiles => Set<StoredFile>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            // ---- ApplicationUser (unchanged)
            b.Entity<ApplicationUser>(e =>
            {
                e.Property(x => x.FirstName).HasMaxLength(80).IsRequired();
                e.Property(x => x.LastName).HasMaxLength(80).IsRequired();
                e.Property(x => x.Status).HasMaxLength(32).HasDefaultValue("Active");
                e.Property(x => x.ActiveMode).HasMaxLength(32).HasDefaultValue("Buyer");
                e.Property(x => x.IsBuyerEnabled).HasDefaultValue(true);
                e.Property(x => x.IsTravelerEnabled).HasDefaultValue(false);
                e.HasIndex(x => x.Email).IsUnique();
            });

            // ---- UserIdentityDoc (UPDATED: added IsVerified property)
            b.Entity<UserIdentityDoc>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.DocumentType).HasMaxLength(64).IsRequired(false);
                e.Property(x => x.DocumentNumber).HasMaxLength(64).IsRequired(false);
                e.Property(x => x.FrontImageUrl).HasMaxLength(500).IsRequired();
                e.Property(x => x.BackImageUrl).HasMaxLength(500);
                e.Property(x => x.Status).HasMaxLength(32).HasDefaultValue("Pending");
                e.Property(x => x.IsVerified).HasDefaultValue(false);
                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.UserId, x.DocumentType }).IsUnique();
            });

            // ---- UserAddress (UPDATED: added IsDefault property)
            b.Entity<UserAddress>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Label).HasMaxLength(60).IsRequired(false);
                e.Property(x => x.Country).HasMaxLength(100).IsRequired();
                e.Property(x => x.City).HasMaxLength(120).IsRequired();
                e.Property(x => x.Line1).HasMaxLength(200).IsRequired(false);
                e.Property(x => x.Line2).HasMaxLength(200);
                e.Property(x => x.PostalCode).HasMaxLength(20);
                e.Property(x => x.Lat).HasColumnType("decimal(10,8)");
                e.Property(x => x.Lng).HasColumnType("decimal(11,8)");
                e.Property(x => x.Address).HasMaxLength(500).IsRequired();
                e.Property(x => x.IsDefault).HasDefaultValue(false);
                e.HasOne<ApplicationUser>()
                 .WithMany(u => u.Addresses)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.UserId, x.IsDefault });
            });

            // ---- UserLanguage (UPDATED: made Fluency required)
            b.Entity<UserLanguage>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.LanguageCode).HasMaxLength(10).IsRequired();
                e.Property(x => x.Fluency).HasMaxLength(32).IsRequired();
                e.HasOne<ApplicationUser>()
                 .WithMany(u => u.Languages)
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.UserId, x.LanguageCode }).IsUnique();
            });

            // ---- BuyerRequest (UPDATED: new summary fields)
            b.Entity<BuyerRequest>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).HasMaxLength(150).IsRequired();
                e.Property(x => x.Category).HasMaxLength(32).IsRequired();
                e.Property(x => x.FromCountry).HasMaxLength(100).IsRequired();
                e.Property(x => x.ToCountry).HasMaxLength(100).IsRequired();
                e.Property(x => x.ItemValue).HasColumnType("decimal(18,2)");
                e.Property(x => x.BudgetMax).HasColumnType("decimal(18,2)");
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);

                // NEW summary fields
                e.Property(x => x.EstimatedTotalWeightKg).HasColumnType("decimal(9,2)");
                e.Property(x => x.BatteryType).HasMaxLength(32);
                e.Property(x => x.TotalPackages);
                e.Property(x => x.IsFragile);

                // Configure the relationship properly to avoid duplicate foreign keys
                e.HasOne(x => x.Buyer)
                 .WithMany()
                 .HasForeignKey(x => x.BuyerId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.Status, x.ToCountry, x.FromCountry, x.Category });
                e.HasQueryFilter(x => !x.IsDeleted);
            });

            // ---- RequestAttachment (UPDATED: added new properties)
            b.Entity<RequestAttachment>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Url).HasMaxLength(500).IsRequired();
                e.Property(x => x.FileName).HasMaxLength(255).IsRequired();
                e.Property(x => x.FileType).HasMaxLength(50).IsRequired();
                e.Property(x => x.FileSize).HasMaxLength(20).IsRequired();
                e.HasOne<BuyerRequest>()
                 .WithMany(r => r.Attachments)
                 .HasForeignKey(x => x.RequestId)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Package (NEW)
            b.Entity<Package>(e =>
            {
                e.HasKey(x => x.Id);

                e.Property(x => x.RequestId).IsRequired();
                e.Property(x => x.Title).HasMaxLength(150).IsRequired();
                e.Property(x => x.Description).HasMaxLength(2000);
                e.Property(x => x.Quantity).HasDefaultValue(1);

                e.Property(x => x.WeightKg).HasColumnType("decimal(9,2)");
                e.Property(x => x.LengthCm).HasColumnType("decimal(9,2)");
                e.Property(x => x.WidthCm).HasColumnType("decimal(9,2)");
                e.Property(x => x.HeightCm).HasColumnType("decimal(9,2)");
                e.Property(x => x.DeclaredValue).HasColumnType("decimal(18,2)");
                e.Property(x => x.Category).HasMaxLength(32);
                e.Property(x => x.BatteryType).HasMaxLength(32);

                e.HasOne(x => x.Request)
                 .WithMany(r => r.Packages)
                 .HasForeignKey(x => x.RequestId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => x.RequestId);
            });

            // ---- TravelerTrip (UPDATED: receive address + windows + limits)
            b.Entity<TravelerTrip>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.FromCountry).HasMaxLength(100).IsRequired();
                e.Property(x => x.ToCountry).HasMaxLength(100).IsRequired();
                e.Property(x => x.CapacityKg).HasColumnType("decimal(9,2)");

                // NEW limits
                e.Property(x => x.MaxPackageWeightKg).HasColumnType("decimal(9,2)");

                // NEW windows/deadline
                e.Property(x => x.ReceiveWindowStartUtc);
                e.Property(x => x.ReceiveByDeadlineUtc);

                // NEW receive address FK
                e.HasOne<UserAddress>()
                 .WithMany()
                 .HasForeignKey(x => x.ReceiveAddressId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<ApplicationUser>("Traveler")
                 .WithMany()
                 .HasForeignKey(x => x.TravelerId)
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.FromCountry, x.ToCountry, x.DepartureDate });
                e.HasIndex(x => x.ReceiveByDeadlineUtc);
                e.HasQueryFilter(x => !x.IsDeleted);
            });

            // ---- Offer (UPDATED: supports both traveler and buyer offers)
            b.Entity<Offer>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Price).HasColumnType("decimal(18,2)");
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
                e.Property(x => x.Type).HasConversion<string>().HasMaxLength(32);

                // Traveler offers on buyer requests
                e.HasOne<BuyerRequest>("Request").WithMany(r => r.Offers).HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);
                e.HasOne<ApplicationUser>("Traveler").WithMany().HasForeignKey(x => x.TravelerId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

                // Trip reference (used by both offer types)
                // - For traveler offers: optional link to their trip
                // - For buyer offers: required link to trip being offered on
                e.HasOne<TravelerTrip>("Trip").WithMany(t => t.Offers).HasForeignKey(x => x.TravelerTripId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

                // Buyer offers
                e.HasOne<ApplicationUser>("Buyer").WithMany().HasForeignKey(x => x.BuyerId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

                // Either RequestId+TravelerId OR TravelerTripId+BuyerId must be set (enforced in code)
                e.HasIndex(x => new { x.RequestId, x.TravelerId }).IsUnique(false);
                e.HasIndex(x => new { x.TravelerTripId, x.BuyerId }).IsUnique(false);
            });

            // ---- OfferCounter (unchanged)
            b.Entity<OfferCounter>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Price).HasColumnType("decimal(18,2)");
                e.HasOne<Offer>("Offer").WithMany(o => o.Counters).HasForeignKey(x => x.OfferId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("ByUser").WithMany().HasForeignKey(x => x.ByUserId).OnDelete(DeleteBehavior.Restrict);
            });

            // ---- Match (UPDATED: supports both traveler and buyer offer flows)
            b.Entity<Match>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);

                e.Property(x => x.ReceiveOtpCode).HasMaxLength(8);

                // Map TravelerTripId property to TravelerTripId1 column FIRST
                // This ensures the property maps to the correct column before relationship configuration
                e.Property(x => x.TravelerTripId)
                    .HasColumnName("TravelerTripId1");

                // Relationships - Either Request OR TravelerTrip is set (enforced in code)
                e.HasOne<BuyerRequest>("Request").WithMany(r => r.Matches).HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict).IsRequired(false);

                // Configure TravelerTrip relationship
                // Since TravelerTripId property is mapped to TravelerTripId1 column above,
                // using the property here will use the mapped column
                e.HasOne<TravelerTrip>("Trip")
                    .WithMany(t => t.Matches)  // Configure the inverse navigation property
                    .HasForeignKey(x => x.TravelerTripId)  // Property is mapped to TravelerTripId1 column
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                e.HasOne<ApplicationUser>("Buyer").WithMany().HasForeignKey(x => x.BuyerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("Traveler").WithMany().HasForeignKey(x => x.TravelerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<Offer>("Offer").WithMany().HasForeignKey(x => x.OfferId).OnDelete(DeleteBehavior.Restrict);

                // Note: Removed unique constraint on RequestId since it's now nullable
                e.HasIndex(x => new { x.RequestId }).IsUnique(false);
                e.HasIndex(x => x.TravelerTripId).IsUnique(false);
            });


            // ---- EscrowTransaction (UPDATED: added new properties)
            b.Entity<EscrowTransaction>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.AgreedPrice).HasColumnType("decimal(18,2)");
                e.Property(x => x.PlatformFee).HasColumnType("decimal(18,2)");
                e.Property(x => x.PaymentProcessor).HasMaxLength(50).HasDefaultValue("Card");
                e.Property(x => x.PaymentIntentId).HasMaxLength(100);
                e.Property(x => x.PaymentMethodId).HasMaxLength(100);
                e.Property(x => x.Status).HasMaxLength(32).HasDefaultValue("Initialized");
                e.Property(x => x.Notes).HasMaxLength(1000);
                e.Property(x => x.ReleasedAt);
                e.Property(x => x.RefundedAt);
                e.Property(x => x.RefundReason).HasMaxLength(500);
                e.HasOne(x => x.Match).WithMany(m => m.EscrowTransactions).HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Buyer).WithMany().HasForeignKey(x => x.BuyerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Traveler).WithMany().HasForeignKey(x => x.TravelerId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => x.PaymentIntentId).IsUnique(false);
            });

            // ---- Payout (UPDATED: added new properties)
            b.Entity<Payout>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Amount).HasColumnType("decimal(18,2)");
                e.Property(x => x.PayoutProcessorRef).HasMaxLength(100);
                e.Property(x => x.BankAccountId).HasMaxLength(100);
                e.Property(x => x.TransferId).HasMaxLength(100);
                e.Property(x => x.Status).HasMaxLength(32).HasDefaultValue("Pending");
                e.Property(x => x.CompletedAt);
                e.Property(x => x.ProcessedAt);
                e.Property(x => x.FailureReason).HasMaxLength(500);
                e.HasOne(x => x.EscrowTransaction).WithMany().HasForeignKey(x => x.EscrowTransactionId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Traveler).WithMany().HasForeignKey(x => x.TravelerId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => x.TransferId).IsUnique(false);
            });

            // ---- Conversation (UPDATED: Individual deletion fields)
            b.Entity<Conversation>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.DeletedByBuyer).HasDefaultValue(false);
                e.Property(x => x.DeletedByTraveler).HasDefaultValue(false);

                e.HasOne<BuyerRequest>("Request").WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("Buyer").WithMany().HasForeignKey(x => x.BuyerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("Traveler").WithMany().HasForeignKey(x => x.TravelerId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.RequestId, x.BuyerId, x.TravelerId }).IsUnique();
            });

            // ---- Message (UPDATED: added new properties)
            b.Entity<Message>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Body).HasMaxLength(4000).IsRequired();
                e.Property(x => x.MessageType).HasMaxLength(20).HasDefaultValue("Text");
                e.Property(x => x.AttachmentUrl).HasMaxLength(500);
                e.Property(x => x.FileName).HasMaxLength(255);
                e.Property(x => x.FileSize).HasMaxLength(20);
                e.HasOne<Conversation>("Conversation").WithMany(c => c.Messages).HasForeignKey(x => x.ConversationId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("FromUser").WithMany().HasForeignKey(x => x.FromUserId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.ConversationId, x.CreatedAt });
                e.HasQueryFilter(x => !x.IsDeleted);
            });

            // ---- Rating (UPDATED: added Score property constraints)
            b.Entity<Rating>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.RoleContext).HasMaxLength(40).IsRequired();
                e.Property(x => x.Score).HasDefaultValue(5); // 1-5 rating
                e.Property(x => x.Communication).HasDefaultValue(5);
                e.Property(x => x.ItemCondition).HasDefaultValue(5);
                e.Property(x => x.Timeliness).HasDefaultValue(5);
                e.Property(x => x.Professionalism).HasDefaultValue(5);
                e.HasOne<ApplicationUser>("FromUser").WithMany().HasForeignKey(x => x.FromUserId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("ToUser").WithMany().HasForeignKey(x => x.ToUserId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<BuyerRequest>("Request").WithMany().HasForeignKey(x => x.RequestId).OnDelete(DeleteBehavior.SetNull);
                e.HasIndex(x => new { x.FromUserId, x.ToUserId, x.RequestId }).IsUnique(false);
            });

            // ---- Notification (UPDATED: added new properties)
            b.Entity<Notification>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Type).HasMaxLength(50);
                e.Property(x => x.Title).HasMaxLength(150);
                e.Property(x => x.Body).HasMaxLength(1000);
                e.Property(x => x.Message).HasMaxLength(1000);
                e.Property(x => x.Data).HasMaxLength(2000);
                e.Property(x => x.ActionUrl).HasMaxLength(500);
                e.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.UserId, x.IsRead, x.CreatedAt });
            });

            // ---- Dispute (UPDATED: added new properties)
            b.Entity<Dispute>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Reason).HasMaxLength(100);
                e.Property(x => x.Details).HasMaxLength(2000);
                e.Property(x => x.Description).HasMaxLength(2000);
                e.Property(x => x.EvidenceUrl).HasMaxLength(500);
                e.Property(x => x.Status).HasMaxLength(32).HasDefaultValue("Open");
                e.Property(x => x.Resolution).HasMaxLength(2000);
                e.HasOne<Match>("Match").WithMany(m => m.Disputes).HasForeignKey(x => x.MatchId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("RaisedByUser").WithMany().HasForeignKey(x => x.RaisedByUserId).OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.MatchId, x.Status });
            });

            // ---- AuditLog (unchanged)
            b.Entity<AuditLog>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Action).HasMaxLength(80);
                e.Property(x => x.EntityName).HasMaxLength(120);
                e.Property(x => x.EntityId).HasMaxLength(100);
                e.HasIndex(x => new { x.EntityName, x.EntityId, x.CreatedAt });
            });

            // ---- OfferMessage (NEW)
            b.Entity<OfferMessage>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Message).HasMaxLength(4000).IsRequired();
                e.HasOne<Offer>("Offer")
                 .WithMany()
                 .HasForeignKey(x => x.OfferId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasOne<ApplicationUser>("FromUser")
                 .WithMany()
                 .HasForeignKey(x => x.FromUserId)
                 .OnDelete(DeleteBehavior.Restrict);
                e.HasIndex(x => new { x.OfferId, x.CreatedAt });
                e.HasQueryFilter(x => !x.IsDeleted);
            });

            // ---- PaymentMethod (NEW) - Simulated payment methods for graduation project
            b.Entity<PaymentMethod>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.CardNumber).HasMaxLength(16).IsRequired();
                e.Property(x => x.CardHolderName).HasMaxLength(100).IsRequired();
                e.Property(x => x.ExpirationMonth).HasMaxLength(2).IsRequired();
                e.Property(x => x.ExpirationYear).HasMaxLength(4).IsRequired();
                e.Property(x => x.Cvv).HasMaxLength(3).IsRequired();
                e.Property(x => x.IsDefault).HasDefaultValue(false);
                e.HasOne(pm => pm.User)
                 .WithMany()
                 .HasForeignKey(x => x.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => new { x.UserId, x.IsDefault });
            });

            // ---- StoredFile (NEW) - Database storage for Images and Attachments
            b.Entity<StoredFile>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Bucket).HasMaxLength(32).IsRequired(); // "Images" or "Attachments"
                e.Property(x => x.FileName).HasMaxLength(260).IsRequired(); // e.g., "{guid}.jpg"
                e.Property(x => x.ContentType).HasMaxLength(100).IsRequired(); // e.g., "image/jpeg"
                e.Property(x => x.Bytes).IsRequired(); // VARBINARY(MAX)
                e.Property(x => x.CreatedAt).IsRequired();

                // Unique constraint: Bucket + FileName must be unique
                e.HasIndex(x => new { x.Bucket, x.FileName }).IsUnique();

                // Index on Bucket for faster queries when serving files
                e.HasIndex(x => x.Bucket);
            });
        }
    }
}
