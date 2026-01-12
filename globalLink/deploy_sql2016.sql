IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FirstName] nvarchar(80) NOT NULL,
        [LastName] nvarchar(80) NOT NULL,
        [AvatarUrl] nvarchar(max) NULL,
        [IsBuyerEnabled] bit NOT NULL DEFAULT CAST(1 AS bit),
        [IsTravelerEnabled] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Status] nvarchar(32) NOT NULL DEFAULT N'Active',
        [ActiveMode] nvarchar(32) NULL DEFAULT N'Buyer',
        [CreatedAt] datetime2 NOT NULL,
        [LastLoginAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [TokenForResettingPass] nvarchar(max) NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AuditLogs] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(max) NULL,
        [Action] nvarchar(80) NOT NULL,
        [EntityName] nvarchar(120) NOT NULL,
        [EntityId] nvarchar(100) NOT NULL,
        [BeforeJson] nvarchar(max) NULL,
        [AfterJson] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_AuditLogs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [BuyerRequests] (
        [Id] uniqueidentifier NOT NULL,
        [BuyerId] nvarchar(450) NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [Description] nvarchar(max) NOT NULL,
        [Category] nvarchar(32) NOT NULL,
        [ItemValue] decimal(18,2) NOT NULL,
        [FromCountry] nvarchar(2) NOT NULL,
        [FromCity] nvarchar(max) NOT NULL,
        [ToCountry] nvarchar(2) NOT NULL,
        [ToCity] nvarchar(max) NOT NULL,
        [TargetArrivalDate] datetime2 NULL,
        [BudgetMax] decimal(18,2) NULL,
        [Urgency] nvarchar(max) NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [TotalPackages] int NULL,
        [EstimatedTotalWeightKg] decimal(9,2) NULL,
        [IsFragile] bit NULL,
        [BatteryType] nvarchar(32) NULL,
        [BuyerId1] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_BuyerRequests] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BuyerRequests_AspNetUsers_BuyerId] FOREIGN KEY ([BuyerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_BuyerRequests_AspNetUsers_BuyerId1] FOREIGN KEY ([BuyerId1]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Notifications] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [Type] nvarchar(50) NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [Body] nvarchar(1000) NOT NULL,
        [Message] nvarchar(1000) NOT NULL,
        [Data] nvarchar(2000) NOT NULL,
        [DataJson] nvarchar(max) NULL,
        [ActionUrl] nvarchar(500) NOT NULL,
        [IsRead] bit NOT NULL,
        [ReadAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [UserAddresses] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [Label] nvarchar(60) NOT NULL,
        [Country] nvarchar(2) NOT NULL,
        [City] nvarchar(120) NOT NULL,
        [Line1] nvarchar(200) NOT NULL,
        [Line2] nvarchar(200) NULL,
        [PostalCode] nvarchar(20) NULL,
        [Lat] decimal(10,8) NULL,
        [Lng] decimal(11,8) NULL,
        [IsDefault] bit NOT NULL DEFAULT CAST(0 AS bit),
        [Address] nvarchar(500) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_UserAddresses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserAddresses_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [UserIdentityDocs] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [DocumentType] nvarchar(64) NOT NULL,
        [DocumentNumber] nvarchar(64) NOT NULL,
        [FrontImageUrl] nvarchar(500) NOT NULL,
        [BackImageUrl] nvarchar(500) NULL,
        [Status] nvarchar(32) NOT NULL DEFAULT N'Pending',
        [IsVerified] bit NOT NULL DEFAULT CAST(0 AS bit),
        [VerifiedAt] datetime2 NULL,
        [Notes] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_UserIdentityDocs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserIdentityDocs_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [UserLanguages] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [LanguageCode] nvarchar(10) NOT NULL,
        [Fluency] nvarchar(32) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_UserLanguages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserLanguages_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Conversations] (
        [Id] uniqueidentifier NOT NULL,
        [RequestId] uniqueidentifier NOT NULL,
        [BuyerId] nvarchar(450) NOT NULL,
        [TravelerId] nvarchar(450) NOT NULL,
        [DeletedByBuyer] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedByTraveler] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedByBuyerAt] datetime2 NULL,
        [DeletedByTravelerAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Conversations] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Conversations_AspNetUsers_BuyerId] FOREIGN KEY ([BuyerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Conversations_AspNetUsers_TravelerId] FOREIGN KEY ([TravelerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Conversations_BuyerRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [BuyerRequests] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Packages] (
        [Id] uniqueidentifier NOT NULL,
        [RequestId] uniqueidentifier NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [Description] nvarchar(2000) NULL,
        [Quantity] int NOT NULL DEFAULT 1,
        [WeightKg] decimal(9,2) NULL,
        [LengthCm] decimal(9,2) NULL,
        [WidthCm] decimal(9,2) NULL,
        [HeightCm] decimal(9,2) NULL,
        [DeclaredValue] decimal(18,2) NULL,
        [Category] nvarchar(32) NULL,
        [IsFragile] bit NULL,
        [BatteryType] nvarchar(32) NULL,
        [Notes] nvarchar(max) NULL,
        [RequestId1] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Packages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Packages_BuyerRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [BuyerRequests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Packages_BuyerRequests_RequestId1] FOREIGN KEY ([RequestId1]) REFERENCES [BuyerRequests] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Ratings] (
        [Id] uniqueidentifier NOT NULL,
        [FromUserId] nvarchar(450) NOT NULL,
        [ToUserId] nvarchar(450) NOT NULL,
        [RoleContext] nvarchar(40) NOT NULL,
        [RequestId] uniqueidentifier NULL,
        [Score] int NOT NULL DEFAULT 5,
        [Communication] int NOT NULL DEFAULT 5,
        [ItemCondition] int NOT NULL DEFAULT 5,
        [Timeliness] int NOT NULL DEFAULT 5,
        [Professionalism] int NOT NULL DEFAULT 5,
        [Comment] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Ratings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Ratings_AspNetUsers_FromUserId] FOREIGN KEY ([FromUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Ratings_AspNetUsers_ToUserId] FOREIGN KEY ([ToUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Ratings_BuyerRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [BuyerRequests] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [RequestAttachments] (
        [Id] uniqueidentifier NOT NULL,
        [RequestId] uniqueidentifier NOT NULL,
        [Url] nvarchar(500) NOT NULL,
        [Caption] nvarchar(max) NULL,
        [FileName] nvarchar(255) NOT NULL,
        [FileType] nvarchar(50) NOT NULL,
        [FileSize] nvarchar(20) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_RequestAttachments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RequestAttachments_BuyerRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [BuyerRequests] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [TravelerTrips] (
        [Id] uniqueidentifier NOT NULL,
        [TravelerId] nvarchar(450) NOT NULL,
        [FromCountry] nvarchar(2) NOT NULL,
        [FromCity] nvarchar(max) NOT NULL,
        [ToCountry] nvarchar(2) NOT NULL,
        [ToCity] nvarchar(max) NOT NULL,
        [DepartureDate] datetime2 NOT NULL,
        [ReturnDate] datetime2 NULL,
        [CapacityKg] decimal(9,2) NOT NULL,
        [Notes] nvarchar(max) NULL,
        [Status] nvarchar(max) NOT NULL,
        [IsDeleted] bit NOT NULL,
        [ReceiveAddressId] uniqueidentifier NULL,
        [ReceiveWindowStartUtc] datetime2 NULL,
        [ReceiveWindowEndUtc] datetime2 NULL,
        [ReceiveByDeadlineUtc] datetime2 NULL,
        [MaxPackageWeightKg] decimal(9,2) NULL,
        [MaxLengthCm] decimal(9,2) NULL,
        [MaxWidthCm] decimal(9,2) NULL,
        [MaxHeightCm] decimal(9,2) NULL,
        [ReceiveAddressId1] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_TravelerTrips] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TravelerTrips_AspNetUsers_TravelerId] FOREIGN KEY ([TravelerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TravelerTrips_UserAddresses_ReceiveAddressId] FOREIGN KEY ([ReceiveAddressId]) REFERENCES [UserAddresses] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_TravelerTrips_UserAddresses_ReceiveAddressId1] FOREIGN KEY ([ReceiveAddressId1]) REFERENCES [UserAddresses] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Messages] (
        [Id] uniqueidentifier NOT NULL,
        [ConversationId] uniqueidentifier NOT NULL,
        [FromUserId] nvarchar(450) NOT NULL,
        [Body] nvarchar(4000) NOT NULL,
        [MessageType] nvarchar(20) NOT NULL DEFAULT N'Text',
        [AttachmentUrl] nvarchar(500) NULL,
        [FileUrl] nvarchar(max) NULL,
        [FileName] nvarchar(255) NOT NULL,
        [FileSize] nvarchar(20) NOT NULL,
        [IsRead] bit NOT NULL,
        [ReadAt] datetime2 NULL,
        [IsDeleted] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Messages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Messages_AspNetUsers_FromUserId] FOREIGN KEY ([FromUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Messages_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [Conversations] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Offers] (
        [Id] uniqueidentifier NOT NULL,
        [RequestId] uniqueidentifier NOT NULL,
        [TravelerId] nvarchar(450) NOT NULL,
        [TripId] uniqueidentifier NULL,
        [Price] decimal(18,2) NOT NULL,
        [Message] nvarchar(max) NULL,
        [Status] nvarchar(32) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Offers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Offers_AspNetUsers_TravelerId] FOREIGN KEY ([TravelerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Offers_BuyerRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [BuyerRequests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Offers_TravelerTrips_TripId] FOREIGN KEY ([TripId]) REFERENCES [TravelerTrips] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Matches] (
        [Id] uniqueidentifier NOT NULL,
        [RequestId] uniqueidentifier NOT NULL,
        [TravelerId] nvarchar(450) NOT NULL,
        [OfferId] uniqueidentifier NOT NULL,
        [Status] nvarchar(32) NOT NULL,
        [ReceiveOtpCode] nvarchar(8) NULL,
        [ReceiveOtpVerifiedAtUtc] datetime2 NULL,
        [DeliveryOtpCode] nvarchar(8) NULL,
        [DeliveryOtpVerifiedAtUtc] datetime2 NULL,
        [TravelerTripId] uniqueidentifier NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Matches] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Matches_AspNetUsers_TravelerId] FOREIGN KEY ([TravelerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Matches_BuyerRequests_RequestId] FOREIGN KEY ([RequestId]) REFERENCES [BuyerRequests] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Matches_Offers_OfferId] FOREIGN KEY ([OfferId]) REFERENCES [Offers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId] FOREIGN KEY ([TravelerTripId]) REFERENCES [TravelerTrips] ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [OfferCounters] (
        [Id] uniqueidentifier NOT NULL,
        [OfferId] uniqueidentifier NOT NULL,
        [ByUserId] nvarchar(450) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [Message] nvarchar(max) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_OfferCounters] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OfferCounters_AspNetUsers_ByUserId] FOREIGN KEY ([ByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OfferCounters_Offers_OfferId] FOREIGN KEY ([OfferId]) REFERENCES [Offers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [OfferMessages] (
        [Id] uniqueidentifier NOT NULL,
        [OfferId] uniqueidentifier NOT NULL,
        [FromUserId] nvarchar(450) NOT NULL,
        [Message] nvarchar(4000) NOT NULL,
        [IsRead] bit NOT NULL,
        [IsDeleted] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_OfferMessages] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_OfferMessages_AspNetUsers_FromUserId] FOREIGN KEY ([FromUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_OfferMessages_Offers_OfferId] FOREIGN KEY ([OfferId]) REFERENCES [Offers] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [DeliveryEvents] (
        [Id] uniqueidentifier NOT NULL,
        [MatchId] uniqueidentifier NOT NULL,
        [Type] nvarchar(40) NOT NULL,
        [CreatedAtUtc] datetime2 NOT NULL,
        [Message] nvarchar(1000) NULL,
        [LocationText] nvarchar(200) NULL,
        [EvidenceUrl] nvarchar(500) NULL,
        [Latitude] decimal(10,8) NULL,
        [Longitude] decimal(11,8) NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_DeliveryEvents] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DeliveryEvents_Matches_MatchId] FOREIGN KEY ([MatchId]) REFERENCES [Matches] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Disputes] (
        [Id] uniqueidentifier NOT NULL,
        [MatchId] uniqueidentifier NOT NULL,
        [RaisedByUserId] nvarchar(450) NOT NULL,
        [Reason] nvarchar(100) NOT NULL,
        [Details] nvarchar(2000) NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [EvidenceUrl] nvarchar(500) NOT NULL,
        [Status] nvarchar(32) NOT NULL DEFAULT N'Open',
        [Resolution] nvarchar(2000) NULL,
        [ResolvedAt] datetime2 NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Disputes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Disputes_AspNetUsers_RaisedByUserId] FOREIGN KEY ([RaisedByUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Disputes_Matches_MatchId] FOREIGN KEY ([MatchId]) REFERENCES [Matches] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [EscrowTransactions] (
        [Id] uniqueidentifier NOT NULL,
        [MatchId] uniqueidentifier NOT NULL,
        [BuyerId] nvarchar(450) NOT NULL,
        [TravelerId] nvarchar(450) NOT NULL,
        [AgreedPrice] decimal(18,2) NOT NULL,
        [PlatformFee] decimal(18,2) NOT NULL,
        [PaymentProcessor] nvarchar(50) NOT NULL DEFAULT N'Card',
        [PaymentIntentId] nvarchar(100) NULL,
        [PaymentMethodId] nvarchar(100) NULL,
        [Status] nvarchar(32) NOT NULL DEFAULT N'Initialized',
        [Notes] nvarchar(1000) NULL,
        [CompletedAt] datetime2 NULL,
        [ReleasedAt] datetime2 NULL,
        [RefundedAt] datetime2 NULL,
        [RefundReason] nvarchar(500) NULL,
        [MatchId1] uniqueidentifier NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_EscrowTransactions] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EscrowTransactions_AspNetUsers_BuyerId] FOREIGN KEY ([BuyerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EscrowTransactions_AspNetUsers_TravelerId] FOREIGN KEY ([TravelerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EscrowTransactions_Matches_MatchId] FOREIGN KEY ([MatchId]) REFERENCES [Matches] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_EscrowTransactions_Matches_MatchId1] FOREIGN KEY ([MatchId1]) REFERENCES [Matches] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE TABLE [Payouts] (
        [Id] uniqueidentifier NOT NULL,
        [EscrowTransactionId] uniqueidentifier NOT NULL,
        [TravelerId] nvarchar(450) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PayoutProcessorRef] nvarchar(100) NULL,
        [BankAccountId] nvarchar(100) NULL,
        [TransferId] nvarchar(100) NULL,
        [Status] nvarchar(32) NOT NULL DEFAULT N'Pending',
        [CompletedAt] datetime2 NULL,
        [ProcessedAt] datetime2 NULL,
        [FailureReason] nvarchar(500) NULL,
        [EscrowTransactionId1] uniqueidentifier NOT NULL,
        [TravelerId1] nvarchar(450) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_Payouts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payouts_AspNetUsers_TravelerId] FOREIGN KEY ([TravelerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payouts_AspNetUsers_TravelerId1] FOREIGN KEY ([TravelerId1]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Payouts_EscrowTransactions_EscrowTransactionId] FOREIGN KEY ([EscrowTransactionId]) REFERENCES [EscrowTransactions] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Payouts_EscrowTransactions_EscrowTransactionId1] FOREIGN KEY ([EscrowTransactionId1]) REFERENCES [EscrowTransactions] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_AspNetUsers_Email] ON [AspNetUsers] ([Email]) WHERE [Email] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_AuditLogs_EntityName_EntityId_CreatedAt] ON [AuditLogs] ([EntityName], [EntityId], [CreatedAt]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_BuyerRequests_BuyerId] ON [BuyerRequests] ([BuyerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_BuyerRequests_BuyerId1] ON [BuyerRequests] ([BuyerId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_BuyerRequests_Status_ToCountry_FromCountry_Category] ON [BuyerRequests] ([Status], [ToCountry], [FromCountry], [Category]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Conversations_BuyerId] ON [Conversations] ([BuyerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE UNIQUE INDEX [IX_Conversations_RequestId_BuyerId_TravelerId] ON [Conversations] ([RequestId], [BuyerId], [TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Conversations_TravelerId] ON [Conversations] ([TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_DeliveryEvents_MatchId_CreatedAtUtc] ON [DeliveryEvents] ([MatchId], [CreatedAtUtc]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Disputes_MatchId_Status] ON [Disputes] ([MatchId], [Status]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Disputes_RaisedByUserId] ON [Disputes] ([RaisedByUserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_EscrowTransactions_BuyerId] ON [EscrowTransactions] ([BuyerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_EscrowTransactions_MatchId] ON [EscrowTransactions] ([MatchId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_EscrowTransactions_MatchId1] ON [EscrowTransactions] ([MatchId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_EscrowTransactions_PaymentIntentId] ON [EscrowTransactions] ([PaymentIntentId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_EscrowTransactions_TravelerId] ON [EscrowTransactions] ([TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Matches_OfferId] ON [Matches] ([OfferId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE UNIQUE INDEX [IX_Matches_RequestId] ON [Matches] ([RequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Matches_TravelerId] ON [Matches] ([TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Matches_TravelerTripId] ON [Matches] ([TravelerTripId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Messages_ConversationId_CreatedAt] ON [Messages] ([ConversationId], [CreatedAt]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Messages_FromUserId] ON [Messages] ([FromUserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Notifications_UserId_IsRead_CreatedAt] ON [Notifications] ([UserId], [IsRead], [CreatedAt]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_OfferCounters_ByUserId] ON [OfferCounters] ([ByUserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_OfferCounters_OfferId] ON [OfferCounters] ([OfferId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_OfferMessages_FromUserId] ON [OfferMessages] ([FromUserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_OfferMessages_OfferId_CreatedAt] ON [OfferMessages] ([OfferId], [CreatedAt]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Offers_RequestId_TravelerId] ON [Offers] ([RequestId], [TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Offers_TravelerId] ON [Offers] ([TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Offers_TripId] ON [Offers] ([TripId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Packages_RequestId] ON [Packages] ([RequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Packages_RequestId1] ON [Packages] ([RequestId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Payouts_EscrowTransactionId] ON [Payouts] ([EscrowTransactionId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Payouts_EscrowTransactionId1] ON [Payouts] ([EscrowTransactionId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Payouts_TransferId] ON [Payouts] ([TransferId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Payouts_TravelerId] ON [Payouts] ([TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Payouts_TravelerId1] ON [Payouts] ([TravelerId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Ratings_FromUserId_ToUserId_RequestId] ON [Ratings] ([FromUserId], [ToUserId], [RequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Ratings_RequestId] ON [Ratings] ([RequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_Ratings_ToUserId] ON [Ratings] ([ToUserId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_RequestAttachments_RequestId] ON [RequestAttachments] ([RequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_TravelerTrips_FromCountry_ToCountry_DepartureDate] ON [TravelerTrips] ([FromCountry], [ToCountry], [DepartureDate]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_TravelerTrips_ReceiveAddressId] ON [TravelerTrips] ([ReceiveAddressId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_TravelerTrips_ReceiveAddressId1] ON [TravelerTrips] ([ReceiveAddressId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_TravelerTrips_ReceiveByDeadlineUtc] ON [TravelerTrips] ([ReceiveByDeadlineUtc]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_TravelerTrips_TravelerId] ON [TravelerTrips] ([TravelerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE INDEX [IX_UserAddresses_UserId_IsDefault] ON [UserAddresses] ([UserId], [IsDefault]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE UNIQUE INDEX [IX_UserIdentityDocs_UserId_DocumentType] ON [UserIdentityDocs] ([UserId], [DocumentType]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    CREATE UNIQUE INDEX [IX_UserLanguages_UserId_LanguageCode] ON [UserLanguages] ([UserId], [LanguageCode]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251005100944_InitialCreate')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251005100944_InitialCreate', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251008114531_IncreaseCountryLength')
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserAddresses]') AND [c].[name] = N'Country');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [UserAddresses] DROP CONSTRAINT [' + @var0 + '];');
    ALTER TABLE [UserAddresses] ALTER COLUMN [Country] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251008114531_IncreaseCountryLength')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251008114531_IncreaseCountryLength', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251008120626_updateUserAddressLabelNotRequired')
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserAddresses]') AND [c].[name] = N'Label');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [UserAddresses] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [UserAddresses] ALTER COLUMN [Label] nvarchar(60) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251008120626_updateUserAddressLabelNotRequired')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251008120626_updateUserAddressLabelNotRequired', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251008122425_updateUserAddressLineOneNull')
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserAddresses]') AND [c].[name] = N'Line1');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [UserAddresses] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [UserAddresses] ALTER COLUMN [Line1] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251008122425_updateUserAddressLineOneNull')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251008122425_updateUserAddressLineOneNull', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251011124206_updateUserIdentityDocMakeNotRequired')
BEGIN
    DROP INDEX [IX_UserIdentityDocs_UserId_DocumentType] ON [UserIdentityDocs];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251011124206_updateUserIdentityDocMakeNotRequired')
BEGIN
    DECLARE @var3 sysname;
    SELECT @var3 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserIdentityDocs]') AND [c].[name] = N'DocumentType');
    IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [UserIdentityDocs] DROP CONSTRAINT [' + @var3 + '];');
    ALTER TABLE [UserIdentityDocs] ALTER COLUMN [DocumentType] nvarchar(64) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251011124206_updateUserIdentityDocMakeNotRequired')
BEGIN
    DECLARE @var4 sysname;
    SELECT @var4 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserIdentityDocs]') AND [c].[name] = N'DocumentNumber');
    IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [UserIdentityDocs] DROP CONSTRAINT [' + @var4 + '];');
    ALTER TABLE [UserIdentityDocs] ALTER COLUMN [DocumentNumber] nvarchar(64) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251011124206_updateUserIdentityDocMakeNotRequired')
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_UserIdentityDocs_UserId_DocumentType] ON [UserIdentityDocs] ([UserId], [DocumentType]) WHERE [DocumentType] IS NOT NULL');
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251011124206_updateUserIdentityDocMakeNotRequired')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251011124206_updateUserIdentityDocMakeNotRequired', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018184259_testttt')
BEGIN
    ALTER TABLE [BuyerRequests] DROP CONSTRAINT [FK_BuyerRequests_AspNetUsers_BuyerId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018184259_testttt')
BEGIN
    DROP INDEX [IX_BuyerRequests_BuyerId1] ON [BuyerRequests];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018184259_testttt')
BEGIN
    DECLARE @var5 sysname;
    SELECT @var5 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BuyerRequests]') AND [c].[name] = N'BuyerId1');
    IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [BuyerRequests] DROP CONSTRAINT [' + @var5 + '];');
    ALTER TABLE [BuyerRequests] DROP COLUMN [BuyerId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018184259_testttt')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251018184259_testttt', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192200_IncreaseCountryFieldLength')
BEGIN
    DROP INDEX [IX_TravelerTrips_FromCountry_ToCountry_DepartureDate] ON [TravelerTrips];
    DECLARE @var6 sysname;
    SELECT @var6 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TravelerTrips]') AND [c].[name] = N'ToCountry');
    IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [TravelerTrips] DROP CONSTRAINT [' + @var6 + '];');
    ALTER TABLE [TravelerTrips] ALTER COLUMN [ToCountry] nvarchar(100) NOT NULL;
    CREATE INDEX [IX_TravelerTrips_FromCountry_ToCountry_DepartureDate] ON [TravelerTrips] ([FromCountry], [ToCountry], [DepartureDate]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192200_IncreaseCountryFieldLength')
BEGIN
    DROP INDEX [IX_TravelerTrips_FromCountry_ToCountry_DepartureDate] ON [TravelerTrips];
    DECLARE @var7 sysname;
    SELECT @var7 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TravelerTrips]') AND [c].[name] = N'FromCountry');
    IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [TravelerTrips] DROP CONSTRAINT [' + @var7 + '];');
    ALTER TABLE [TravelerTrips] ALTER COLUMN [FromCountry] nvarchar(100) NOT NULL;
    CREATE INDEX [IX_TravelerTrips_FromCountry_ToCountry_DepartureDate] ON [TravelerTrips] ([FromCountry], [ToCountry], [DepartureDate]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192200_IncreaseCountryFieldLength')
BEGIN
    DROP INDEX [IX_BuyerRequests_Status_ToCountry_FromCountry_Category] ON [BuyerRequests];
    DECLARE @var8 sysname;
    SELECT @var8 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BuyerRequests]') AND [c].[name] = N'ToCountry');
    IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [BuyerRequests] DROP CONSTRAINT [' + @var8 + '];');
    ALTER TABLE [BuyerRequests] ALTER COLUMN [ToCountry] nvarchar(100) NOT NULL;
    CREATE INDEX [IX_BuyerRequests_Status_ToCountry_FromCountry_Category] ON [BuyerRequests] ([Status], [ToCountry], [FromCountry], [Category]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192200_IncreaseCountryFieldLength')
BEGIN
    DROP INDEX [IX_BuyerRequests_Status_ToCountry_FromCountry_Category] ON [BuyerRequests];
    DECLARE @var9 sysname;
    SELECT @var9 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[BuyerRequests]') AND [c].[name] = N'FromCountry');
    IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [BuyerRequests] DROP CONSTRAINT [' + @var9 + '];');
    ALTER TABLE [BuyerRequests] ALTER COLUMN [FromCountry] nvarchar(100) NOT NULL;
    CREATE INDEX [IX_BuyerRequests_Status_ToCountry_FromCountry_Category] ON [BuyerRequests] ([Status], [ToCountry], [FromCountry], [Category]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192200_IncreaseCountryFieldLength')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251018192200_IncreaseCountryFieldLength', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192542_FixPackageForeignKey')
BEGIN
    ALTER TABLE [Packages] DROP CONSTRAINT [FK_Packages_BuyerRequests_RequestId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192542_FixPackageForeignKey')
BEGIN
    DROP INDEX [IX_Packages_RequestId1] ON [Packages];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192542_FixPackageForeignKey')
BEGIN
    DECLARE @var10 sysname;
    SELECT @var10 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Packages]') AND [c].[name] = N'RequestId1');
    IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [Packages] DROP CONSTRAINT [' + @var10 + '];');
    ALTER TABLE [Packages] DROP COLUMN [RequestId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251018192542_FixPackageForeignKey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251018192542_FixPackageForeignKey', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251026163744_AddStatusToOfferCounter')
BEGIN
    ALTER TABLE [OfferCounters] ADD [Status] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251026163744_AddStatusToOfferCounter')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251026163744_AddStatusToOfferCounter', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027122302_removeDeliveryEvent')
BEGIN
    DROP TABLE [DeliveryEvents];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027122302_removeDeliveryEvent')
BEGIN
    ALTER TABLE [Matches] ADD [CurrentLatitude] decimal(10,8) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027122302_removeDeliveryEvent')
BEGIN
    ALTER TABLE [Matches] ADD [CurrentLocation] nvarchar(255) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027122302_removeDeliveryEvent')
BEGIN
    ALTER TABLE [Matches] ADD [CurrentLongitude] decimal(11,8) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027122302_removeDeliveryEvent')
BEGIN
    ALTER TABLE [Matches] ADD [LastLocationUpdate] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027122302_removeDeliveryEvent')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251027122302_removeDeliveryEvent', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027163856_RemoveDeliveryOtp')
BEGIN
    DECLARE @var11 sysname;
    SELECT @var11 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'DeliveryOtpCode');
    IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var11 + '];');
    ALTER TABLE [Matches] DROP COLUMN [DeliveryOtpCode];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027163856_RemoveDeliveryOtp')
BEGIN
    DECLARE @var12 sysname;
    SELECT @var12 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'DeliveryOtpVerifiedAtUtc');
    IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var12 + '];');
    ALTER TABLE [Matches] DROP COLUMN [DeliveryOtpVerifiedAtUtc];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251027163856_RemoveDeliveryOtp')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251027163856_RemoveDeliveryOtp', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028115048_AddOtpGenerationTimeAndSecureFlow')
BEGIN
    ALTER TABLE [Matches] ADD [ReceiveOtpGeneratedAtUtc] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028115048_AddOtpGenerationTimeAndSecureFlow')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028115048_AddOtpGenerationTimeAndSecureFlow', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Matches] DROP CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    DROP INDEX [IX_Matches_RequestId] ON [Matches];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    DECLARE @var13 sysname;
    SELECT @var13 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Offers]') AND [c].[name] = N'TravelerId');
    IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [Offers] DROP CONSTRAINT [' + @var13 + '];');
    ALTER TABLE [Offers] ALTER COLUMN [TravelerId] nvarchar(450) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    DECLARE @var14 sysname;
    SELECT @var14 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Offers]') AND [c].[name] = N'RequestId');
    IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [Offers] DROP CONSTRAINT [' + @var14 + '];');
    ALTER TABLE [Offers] ALTER COLUMN [RequestId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Offers] ADD [BuyerId] nvarchar(450) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Offers] ADD [TravelerTripId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Offers] ADD [Type] nvarchar(32) NOT NULL DEFAULT N'TravelerOffer';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN

                    UPDATE Offers 
                    SET Type = 'TravelerOffer' 
                    WHERE Type = '' OR Type IS NULL
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    DECLARE @var15 sysname;
    SELECT @var15 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'RequestId');
    IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var15 + '];');
    ALTER TABLE [Matches] ALTER COLUMN [RequestId] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Matches] ADD [BuyerId] nvarchar(450) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN

                    UPDATE m
                    SET m.BuyerId = r.BuyerId
                    FROM Matches m
                    INNER JOIN BuyerRequests r ON m.RequestId = r.Id
                    WHERE m.RequestId IS NOT NULL
                
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    DECLARE @var16 sysname;
    SELECT @var16 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'BuyerId');
    IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var16 + '];');
    ALTER TABLE [Matches] ALTER COLUMN [BuyerId] nvarchar(450) NOT NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Matches] ADD [TravelerTripId1] uniqueidentifier NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    CREATE INDEX [IX_Offers_BuyerId] ON [Offers] ([BuyerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    CREATE INDEX [IX_Offers_TravelerTripId_BuyerId] ON [Offers] ([TravelerTripId], [BuyerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    CREATE INDEX [IX_Matches_BuyerId] ON [Matches] ([BuyerId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    CREATE INDEX [IX_Matches_RequestId] ON [Matches] ([RequestId]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    CREATE INDEX [IX_Matches_TravelerTripId1] ON [Matches] ([TravelerTripId1]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Matches] ADD CONSTRAINT [FK_Matches_AspNetUsers_BuyerId] FOREIGN KEY ([BuyerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Matches] ADD CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId] FOREIGN KEY ([TravelerTripId]) REFERENCES [TravelerTrips] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Matches] ADD CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId1] FOREIGN KEY ([TravelerTripId1]) REFERENCES [TravelerTrips] ([Id]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Offers] ADD CONSTRAINT [FK_Offers_AspNetUsers_BuyerId] FOREIGN KEY ([BuyerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    ALTER TABLE [Offers] ADD CONSTRAINT [FK_Offers_TravelerTrips_TravelerTripId] FOREIGN KEY ([TravelerTripId]) REFERENCES [TravelerTrips] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251028155947_BidirectionalOffersSupport')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251028155947_BidirectionalOffersSupport', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251029180003_someUpdatesOnOffer')
BEGIN
    ALTER TABLE [Offers] DROP CONSTRAINT [FK_Offers_TravelerTrips_TripId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251029180003_someUpdatesOnOffer')
BEGIN
    DROP INDEX [IX_Offers_TripId] ON [Offers];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251029180003_someUpdatesOnOffer')
BEGIN
    DECLARE @var17 sysname;
    SELECT @var17 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Offers]') AND [c].[name] = N'TripId');
    IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [Offers] DROP CONSTRAINT [' + @var17 + '];');
    ALTER TABLE [Offers] DROP COLUMN [TripId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251029180003_someUpdatesOnOffer')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251029180003_someUpdatesOnOffer', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251106124034_RemoveLocationFromMatch')
BEGIN
    DECLARE @var18 sysname;
    SELECT @var18 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'CurrentLatitude');
    IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var18 + '];');
    ALTER TABLE [Matches] DROP COLUMN [CurrentLatitude];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251106124034_RemoveLocationFromMatch')
BEGIN
    DECLARE @var19 sysname;
    SELECT @var19 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'CurrentLocation');
    IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var19 + '];');
    ALTER TABLE [Matches] DROP COLUMN [CurrentLocation];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251106124034_RemoveLocationFromMatch')
BEGIN
    DECLARE @var20 sysname;
    SELECT @var20 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'CurrentLongitude');
    IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var20 + '];');
    ALTER TABLE [Matches] DROP COLUMN [CurrentLongitude];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251106124034_RemoveLocationFromMatch')
BEGIN
    DECLARE @var21 sysname;
    SELECT @var21 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'LastLocationUpdate');
    IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var21 + '];');
    ALTER TABLE [Matches] DROP COLUMN [LastLocationUpdate];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251106124034_RemoveLocationFromMatch')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251106124034_RemoveLocationFromMatch', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251108103446_RemoveTripDimensionsAndReceiveWindowEnd')
BEGIN
    DECLARE @var22 sysname;
    SELECT @var22 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TravelerTrips]') AND [c].[name] = N'MaxHeightCm');
    IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [TravelerTrips] DROP CONSTRAINT [' + @var22 + '];');
    ALTER TABLE [TravelerTrips] DROP COLUMN [MaxHeightCm];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251108103446_RemoveTripDimensionsAndReceiveWindowEnd')
BEGIN
    DECLARE @var23 sysname;
    SELECT @var23 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TravelerTrips]') AND [c].[name] = N'MaxLengthCm');
    IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [TravelerTrips] DROP CONSTRAINT [' + @var23 + '];');
    ALTER TABLE [TravelerTrips] DROP COLUMN [MaxLengthCm];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251108103446_RemoveTripDimensionsAndReceiveWindowEnd')
BEGIN
    DECLARE @var24 sysname;
    SELECT @var24 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TravelerTrips]') AND [c].[name] = N'MaxWidthCm');
    IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [TravelerTrips] DROP CONSTRAINT [' + @var24 + '];');
    ALTER TABLE [TravelerTrips] DROP COLUMN [MaxWidthCm];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251108103446_RemoveTripDimensionsAndReceiveWindowEnd')
BEGIN
    DECLARE @var25 sysname;
    SELECT @var25 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TravelerTrips]') AND [c].[name] = N'ReceiveWindowEndUtc');
    IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [TravelerTrips] DROP CONSTRAINT [' + @var25 + '];');
    ALTER TABLE [TravelerTrips] DROP COLUMN [ReceiveWindowEndUtc];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251108103446_RemoveTripDimensionsAndReceiveWindowEnd')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251108103446_RemoveTripDimensionsAndReceiveWindowEnd', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123121930_AddImageUrlToBuyerRequest')
BEGIN
    ALTER TABLE [BuyerRequests] ADD [ImageUrl] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123121930_AddImageUrlToBuyerRequest')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251123121930_AddImageUrlToBuyerRequest', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123125128_AddPaymentMethodTable')
BEGIN
    CREATE TABLE [PaymentMethods] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [Type] nvarchar(32) NOT NULL,
        [CardholderName] nvarchar(100) NULL,
        [CardNumber] nvarchar(20) NULL,
        [ExpiryMonth] nvarchar(2) NULL,
        [ExpiryYear] nvarchar(4) NULL,
        [CVV] nvarchar(4) NULL,
        [CardBrand] nvarchar(32) NULL,
        [BankName] nvarchar(100) NULL,
        [AccountNumber] nvarchar(20) NULL,
        [AccountHolderName] nvarchar(100) NULL,
        [IsDefault] bit NOT NULL DEFAULT CAST(0 AS bit),
        [IsDeleted] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        CONSTRAINT [PK_PaymentMethods] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PaymentMethods_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123125128_AddPaymentMethodTable')
BEGIN
    CREATE INDEX [IX_PaymentMethods_UserId_IsDefault] ON [PaymentMethods] ([UserId], [IsDefault]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123125128_AddPaymentMethodTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251123125128_AddPaymentMethodTable', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123132039_AddOrderTrackingTimestampsToMatch')
BEGIN
    ALTER TABLE [Matches] ADD [CompletedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123132039_AddOrderTrackingTimestampsToMatch')
BEGIN
    ALTER TABLE [Matches] ADD [DeliveredAt] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123132039_AddOrderTrackingTimestampsToMatch')
BEGIN
    ALTER TABLE [Matches] ADD [ItemReceivedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123132039_AddOrderTrackingTimestampsToMatch')
BEGIN
    ALTER TABLE [Matches] ADD [PaidAt] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123132039_AddOrderTrackingTimestampsToMatch')
BEGIN
    ALTER TABLE [Matches] ADD [PlaneArrivedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123132039_AddOrderTrackingTimestampsToMatch')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251123132039_AddOrderTrackingTimestampsToMatch', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123171044_FixEscrowTransactionForeignKey')
BEGIN
    ALTER TABLE [EscrowTransactions] DROP CONSTRAINT [FK_EscrowTransactions_Matches_MatchId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123171044_FixEscrowTransactionForeignKey')
BEGIN
    DROP INDEX [IX_EscrowTransactions_MatchId1] ON [EscrowTransactions];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123171044_FixEscrowTransactionForeignKey')
BEGIN
    DECLARE @var26 sysname;
    SELECT @var26 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[EscrowTransactions]') AND [c].[name] = N'MatchId1');
    IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [EscrowTransactions] DROP CONSTRAINT [' + @var26 + '];');
    ALTER TABLE [EscrowTransactions] DROP COLUMN [MatchId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123171044_FixEscrowTransactionForeignKey')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251123171044_FixEscrowTransactionForeignKey', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var27 sysname;
    SELECT @var27 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'AccountHolderName');
    IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var27 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [AccountHolderName];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var28 sysname;
    SELECT @var28 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'AccountNumber');
    IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var28 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [AccountNumber];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var29 sysname;
    SELECT @var29 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'BankName');
    IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var29 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [BankName];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var30 sysname;
    SELECT @var30 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'CardBrand');
    IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var30 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [CardBrand];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var31 sysname;
    SELECT @var31 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'ExpiryMonth');
    IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var31 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [ExpiryMonth];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var32 sysname;
    SELECT @var32 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'ExpiryYear');
    IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var32 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [ExpiryYear];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var33 sysname;
    SELECT @var33 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'IsDeleted');
    IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var33 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [IsDeleted];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var34 sysname;
    SELECT @var34 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'Type');
    IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var34 + '];');
    ALTER TABLE [PaymentMethods] DROP COLUMN [Type];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    EXEC sp_rename N'[PaymentMethods].[CardholderName]', N'CardHolderName', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    EXEC sp_rename N'[PaymentMethods].[CVV]', N'Cvv', N'COLUMN';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var35 sysname;
    SELECT @var35 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'CardHolderName');
    IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var35 + '];');
    ALTER TABLE [PaymentMethods] ALTER COLUMN [CardHolderName] nvarchar(100) NOT NULL;
    ALTER TABLE [PaymentMethods] ADD DEFAULT N'' FOR [CardHolderName];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var36 sysname;
    SELECT @var36 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'CardNumber');
    IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var36 + '];');
    ALTER TABLE [PaymentMethods] ALTER COLUMN [CardNumber] nvarchar(16) NOT NULL;
    ALTER TABLE [PaymentMethods] ADD DEFAULT N'' FOR [CardNumber];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    DECLARE @var37 sysname;
    SELECT @var37 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PaymentMethods]') AND [c].[name] = N'Cvv');
    IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [PaymentMethods] DROP CONSTRAINT [' + @var37 + '];');
    ALTER TABLE [PaymentMethods] ALTER COLUMN [Cvv] nvarchar(3) NOT NULL;
    ALTER TABLE [PaymentMethods] ADD DEFAULT N'' FOR [Cvv];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    ALTER TABLE [PaymentMethods] ADD [ExpirationMonth] nvarchar(2) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    ALTER TABLE [PaymentMethods] ADD [ExpirationYear] nvarchar(4) NOT NULL DEFAULT N'';
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123174309_SimplifyPaymentMethodForCardsOnly')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251123174309_SimplifyPaymentMethodForCardsOnly', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    ALTER TABLE [Payouts] DROP CONSTRAINT [FK_Payouts_AspNetUsers_TravelerId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    ALTER TABLE [Payouts] DROP CONSTRAINT [FK_Payouts_EscrowTransactions_EscrowTransactionId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    DROP INDEX [IX_Payouts_EscrowTransactionId1] ON [Payouts];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    DROP INDEX [IX_Payouts_TravelerId1] ON [Payouts];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    DECLARE @var38 sysname;
    SELECT @var38 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Payouts]') AND [c].[name] = N'EscrowTransactionId1');
    IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [Payouts] DROP CONSTRAINT [' + @var38 + '];');
    ALTER TABLE [Payouts] DROP COLUMN [EscrowTransactionId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    DECLARE @var39 sysname;
    SELECT @var39 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Payouts]') AND [c].[name] = N'TravelerId1');
    IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [Payouts] DROP CONSTRAINT [' + @var39 + '];');
    ALTER TABLE [Payouts] DROP COLUMN [TravelerId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251123183426_FixPayoutForeignKeys')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251123183426_FixPayoutForeignKeys', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251129221513_FixTravelerTripIdColumn')
BEGIN
    ALTER TABLE [Matches] DROP CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251129221513_FixTravelerTripIdColumn')
BEGIN
    DROP INDEX [IX_Matches_TravelerTripId] ON [Matches];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251129221513_FixTravelerTripIdColumn')
BEGIN
    DECLARE @var40 sysname;
    SELECT @var40 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Matches]') AND [c].[name] = N'TravelerTripId');
    IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [Matches] DROP CONSTRAINT [' + @var40 + '];');
    ALTER TABLE [Matches] DROP COLUMN [TravelerTripId];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251129221513_FixTravelerTripIdColumn')
BEGIN
    ALTER TABLE [Matches] DROP CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId1];
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251129221513_FixTravelerTripIdColumn')
BEGIN
    ALTER TABLE [Matches] ADD CONSTRAINT [FK_Matches_TravelerTrips_TravelerTripId1] FOREIGN KEY ([TravelerTripId1]) REFERENCES [TravelerTrips] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251129221513_FixTravelerTripIdColumn')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251129221513_FixTravelerTripIdColumn', N'6.0.0');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251231194409_AddStoredFilesTable')
BEGIN
    CREATE TABLE [StoredFiles] (
        [Id] uniqueidentifier NOT NULL,
        [Bucket] nvarchar(32) NOT NULL,
        [FileName] nvarchar(260) NOT NULL,
        [ContentType] nvarchar(100) NOT NULL,
        [Bytes] varbinary(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_StoredFiles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251231194409_AddStoredFilesTable')
BEGIN
    CREATE INDEX [IX_StoredFiles_Bucket] ON [StoredFiles] ([Bucket]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251231194409_AddStoredFilesTable')
BEGIN
    CREATE UNIQUE INDEX [IX_StoredFiles_Bucket_FileName] ON [StoredFiles] ([Bucket], [FileName]);
END;
GO

IF NOT EXISTS(SELECT * FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20251231194409_AddStoredFilesTable')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20251231194409_AddStoredFilesTable', N'6.0.0');
END;
GO

COMMIT;
GO

