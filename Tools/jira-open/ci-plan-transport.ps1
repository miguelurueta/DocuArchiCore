param(
    [Parameter(Mandatory = $true)][ValidateSet('Encode', 'Decode')][string]$Mode,
    [string]$InputPath = '',
    [string]$Transport = ''
)

$ErrorActionPreference = 'Stop'

# Transport only: the full JSON artifact and the consumer's plan validation stay unchanged.
# gzip: identifies compressed bytes; an unprefixed payload retains the existing Base64 contract.
if ($Mode -eq 'Encode') {
    if (-not (Test-Path -LiteralPath $InputPath -PathType Leaf)) { throw 'OPSXJ_PLAN_TRANSPORT_INPUT_MISSING' }
    $bytes = [IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $InputPath).Path)
    $buffer = [IO.MemoryStream]::new()
    try {
        $gzip = [IO.Compression.GZipStream]::new($buffer, [IO.Compression.CompressionMode]::Compress, $true)
        try { $gzip.Write($bytes, 0, $bytes.Length) }
        finally { $gzip.Dispose() }
        $encoded = 'gzip:' + [Convert]::ToBase64String($buffer.ToArray())
        # Reserve half the GitHub job-output allowance for the other existing outputs.
        if ([Text.Encoding]::Unicode.GetByteCount($encoded) -gt 524288) { throw 'OPSXJ_PLAN_TRANSPORT_OUTPUT_TOO_LARGE' }
        Write-Output $encoded
    }
    finally { $buffer.Dispose() }
    return
}

try {
    if ($Transport.StartsWith('gzip:', [StringComparison]::Ordinal)) {
        $compressed = [IO.MemoryStream]::new([Convert]::FromBase64String($Transport.Substring(5)))
        $buffer = [IO.MemoryStream]::new()
        try {
            $gzip = [IO.Compression.GZipStream]::new($compressed, [IO.Compression.CompressionMode]::Decompress)
            try { $gzip.CopyTo($buffer) }
            finally { $gzip.Dispose() }
            $bytes = $buffer.ToArray()
        }
        finally { $compressed.Dispose(); $buffer.Dispose() }
    }
    else { $bytes = [Convert]::FromBase64String($Transport) }
    Write-Output ([Text.UTF8Encoding]::new($false, $true).GetString($bytes))
}
catch { throw 'OPSXJ_PLAN_TRANSPORT_INVALID' }
