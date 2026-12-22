namespace MiApp.Models.Models.DocumentProcessing.IntegracionAlmacenamientoContextoSolicitud;

public sealed class StorageProcessingOptions
{
    public bool Enabled { get; set; } // Explicit rollout gate; false bypasses all new storage work.
    public int ReconciliationBatchSize { get; set; } = 50;
    public Dictionary<string, string> BaseScopes { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed record StorageProcessingScope(string Alias, string ScopeKey);
public sealed record StorageProcessingIdentity(StorageProcessingScope Scope, string Cabinet, long DocumentId);
public sealed record StorageProcessingCanonicalKey(string Digest, string CanonicalBase64);
public sealed record StorageProcessingFile(int Ordinal, string LogicalFileId, string FileHash, ulong SizeBytes);
public sealed record StorageProcessingManifestDescriptor(StorageProcessingCanonicalKey Content, IReadOnlyList<StorageProcessingFile> Files);
public sealed record StorageProcessingEffectivePolicy(bool Enabled, bool Paused, string? ProfileKey, string? ProfileVersion, ulong? MaxBytes, int? MaxPages, long BaseRevision, long CabinetRevision)
{
    public bool CanDispatch => Enabled && !Paused;
    /// <summary>OFFICE en nuevas políticas Office; null conserva exactamente el JSON OCR histórico.</summary>
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? ProcessorType { get; init; }
}

public sealed class StorageProcessingException(string code, Exception? cause = null) : Exception(code, cause)
{
    public string Code { get; } = code;
}

public sealed class StorageProcessingPolicy
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ScopeKey { get; set; } = string.Empty;
    public string Cabinet { get; set; } = string.Empty;
    public string PolicyKey { get; set; } = string.Empty;
    public string Mode { get; set; } = string.Empty;
    public string? ProfileKey { get; set; }
    public ulong? MaxBytes { get; set; }
    public int? MaxPages { get; set; }
    public bool Paused { get; set; }
    public long Revision { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int UpdatedBy { get; set; }
    public string RequestId { get; set; } = string.Empty;
}

public sealed class StorageProcessingPolicyAudit
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public long PolicyId { get; set; }
    public long Revision { get; set; }
    public string Snapshot { get; set; } = string.Empty;
    public int ActorId { get; set; }
    public string RequestId { get; set; } = string.Empty;
}

public sealed class StorageProcessingManifest
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ScopeKey { get; set; } = string.Empty;
    public string Cabinet { get; set; } = string.Empty;
    public long DocumentId { get; set; }
    public string ManifestKey { get; set; } = string.Empty;
    public string ContentVersion { get; set; } = string.Empty;
    public string CanonicalManifest { get; set; } = string.Empty;
    public string ConfirmationToken { get; set; } = string.Empty;
}

public sealed class StorageProcessingManifestFile
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public long ManifestId { get; set; }
    public int Ordinal { get; set; }
    public string LogicalFileId { get; set; } = string.Empty;
    public string FileHash { get; set; } = string.Empty;
    public ulong SizeBytes { get; set; }
}

public sealed class StorageProcessingIntent
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ScopeKey { get; set; } = string.Empty;
    public string Cabinet { get; set; } = string.Empty;
    public long DocumentId { get; set; }
    public string AdmissionKey { get; set; } = string.Empty;
    public string AdmissionIdentity { get; set; } = string.Empty;
    public string? DedupeKey { get; set; }
    public string? CanonicalIdentity { get; set; }
    public long? ManifestId { get; set; }
    public string? ContentVersion { get; set; }
    public string Operation { get; set; } = string.Empty;
    public string ProfileKey { get; set; } = string.Empty;
    public string ProfileVersion { get; set; } = string.Empty;
    public string ExtractorVersion { get; set; } = string.Empty;
    public string PolicySnapshot { get; set; } = string.Empty;
    public string RequestId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public long Revision { get; set; }
    public int Attempts { get; set; }
    public string? LeaseOwner { get; set; }
    public DateTime? LeaseUntil { get; set; }
    public DateTime? NextAttemptAt { get; set; }
    public string? LastErrorCode { get; set; }
    public long? DuplicateOfId { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public sealed class StorageProcessingExtractionLink
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public long IntentId { get; set; }
    public long ManifestFileId { get; set; }
    public long DocprocJobId { get; set; }
    public long? DocprocArtifactId { get; set; }
    public string LinkKey { get; set; } = string.Empty;
    public string CanonicalIdentity { get; set; } = string.Empty;
}

public sealed class StorageProcessingRetentionReference
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public long ExtractionLinkId { get; set; }
    public string ReferenceKey { get; set; } = string.Empty;
    public string Consumer { get; set; } = string.Empty;
    public string ExternalReference { get; set; } = string.Empty;
    public DateTime? ReleasedAt { get; set; }
    public int? ReleasedBy { get; set; }
    public string? ReleaseRequestId { get; set; }
}
