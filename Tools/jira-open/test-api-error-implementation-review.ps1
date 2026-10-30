$ErrorActionPreference = 'Stop'
$tokens = $null; $parseErrors = $null
$ast = [Management.Automation.Language.Parser]::ParseFile((Join-Path $PSScriptRoot 'opsxj.ps1'), [ref]$tokens, [ref]$parseErrors)
if ($parseErrors.Count) { throw ($parseErrors | Out-String) }
foreach ($name in @('Get-ApiErrorEvidenceHash','Test-ApiErrorEvidenceFile','Test-ApiErrorImplementationReview','Test-LegibilidadCodigoImplementado','Assert-ArchitectureReviewGate')) {
    $node = $ast.Find({param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -eq $name}, $true)
    if (!$node) { throw "Missing $name" }
    . ([scriptblock]::Create($node.Extent.Text))
}
$root = Join-Path ([IO.Path]::GetTempPath()) ('opsxj-api-evidence-' + [guid]::NewGuid())
[void](New-Item -ItemType Directory -Path $root)
$script:cases = 0
function Check($label, $review, $expected) {
    $errors = @(Test-ApiErrorImplementationReview -RepoRoot $root -Review $review)
    if (($errors.Count -eq 0) -ne $expected) { throw "$label : $($errors -join '; ')" }
    $script:cases++
}
function Fresh { $script:valid | ConvertTo-Json -Depth 12 | ConvertFrom-Json }
# Local stubs exercise the actual publication gate without Git, Jira or GitHub.
function Get-ArchitectureReviewGateMode { 'enforced' }
function Invoke-GitAtRepoRoot { 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa' }
function Test-ArchitectureReviewHasBlockingFindings { $false }
function Write-OpsxjLog {}
try {
    [IO.File]::WriteAllBytes((Join-Path $root 'known.txt'), [Text.Encoding]::ASCII.GetBytes('abc'))
    if ((Get-ApiErrorEvidenceHash (Join-Path $root 'known.txt')) -ne 'BA7816BF8F01CFEA414140DE5DAE2223B00361A396177A9CB410FF61F20015AD') {
        throw 'SHA256 known vector mismatch'
    }
    $script:cases++
    Set-Content (Join-Path $root 'code.cs') 'controlled failure mapping'
    Set-Content (Join-Path $root 'test.cs') 'HTTP response assertion'
    Set-Content (Join-Path $root 'result.txt') 'test execution passed'
    $refs = @{}
    foreach ($pair in @(@('code','code.cs'),@('test','test.cs'),@('result','result.txt'))) {
        $refs[$pair[0]] = @{path=$pair[1]; sha256=(Get-ApiErrorEvidenceHash (Join-Path $root $pair[1]))}
    }
    $script:valid = @{skill='backend-architecture-review'; reviewedAtUtc=[DateTime]::UtcNow.ToString('o'); commitSha='aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa'; status='passed'; findings=@(); apiErrorReview=@{
        scope='existing_api_errors'; reason='Change error handling for POST /api/sample'; requirements=@(1..8 | ForEach-Object {
            @{id=('ERR-{0:00}' -f $_); status='passed'; explanation='Observed assertions described by reviewer'; code=$refs.code; test=$refs.test; result=$refs.result; testCommand='dotnet test --filter ApiErrors'; testOutcome='passed'}
        })
    }}
    Check 'valid existing' (Fresh) $true
    Check 'missing declaration' @{} $false
    Check 'non API with reason' @{apiErrorReview=@{scope='not_applicable';reason='Docs only'}} $true
    Check 'unexplained exemption' @{apiErrorReview=@{scope='not_applicable'}} $false
    Check 'unknown scope' @{apiErrorReview=@{scope='legacy';reason='legacy'}} $false
    $r=Fresh; $r.apiErrorReview.requirements=$r.apiErrorReview.requirements[0..6]; Check 'missing requirement' $r $false
    $r=Fresh; $r.apiErrorReview.requirements[7].id='ERR-01'; Check 'duplicate' $r $false
    foreach ($field in @('code','test','result')) {
        $r=Fresh; $r.apiErrorReview.requirements[0].$field.path='absent'; Check "missing $field" $r $false
        $r=Fresh; $r.apiErrorReview.requirements[0].$field.sha256=('0'*64); Check "stale $field" $r $false
    }
    $r=Fresh; $r.apiErrorReview.requirements[0].testOutcome='failed'; Check 'failed tests' $r $false
    $r=Fresh; $r.apiErrorReview.requirements[0].testCommand=''; Check 'no command' $r $false
    $r=Fresh; $r.apiErrorReview.requirements[0].explanation=''; Check 'no assessment' $r $false
    $r=Fresh; $r.apiErrorReview.scope='new_api'; $r.apiErrorReview.requirements[6].status='not_applicable'; Check 'new compatibility exemption' $r $true
    $r.apiErrorReview.scope='existing_api_errors'; Check 'existing cannot skip compatibility' $r $false
    $dir=Join-Path $root 'openspec/changes/sample'
    [void](New-Item -ItemType Directory -Path $dir -Force)
    $r=Fresh; $r | ConvertTo-Json -Depth 12 | Set-Content (Join-Path $dir 'architecture-review.json')
    Assert-ArchitectureReviewGate -RepoRoot $root -ChangeName sample -IssueKey TEST -Mode test -FlowName publish
    $script:cases++
    $r.PSObject.Properties.Remove('apiErrorReview')
    $r | ConvertTo-Json -Depth 12 | Set-Content (Join-Path $dir 'architecture-review.json')
    $blocked=$false
    try { Assert-ArchitectureReviewGate -RepoRoot $root -ChangeName sample -IssueKey TEST -Mode test -FlowName publish }
    catch { if ($_.Exception.Message -notmatch 'apiErrorReview is required') { throw }; $blocked=$true }
    if (!$blocked) { throw 'Publication gate did not reject missing implementation evidence' }
    $script:cases++
    Write-Output "PASS API implementation evidence: $script:cases cases, including publication gate (local stubs)."
} finally {
    # Only the unique temporary fixture created above is removed.
    if ([IO.Path]::GetFullPath($root).StartsWith([IO.Path]::GetFullPath([IO.Path]::GetTempPath())) -and
        (Split-Path $root -Leaf) -like 'opsxj-api-evidence-*') { Remove-Item -LiteralPath $root -Recurse -Force }
}
