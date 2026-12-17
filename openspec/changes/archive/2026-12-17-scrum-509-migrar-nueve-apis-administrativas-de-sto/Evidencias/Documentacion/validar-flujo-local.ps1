$ErrorActionPreference='Stop'
$taskRoot509=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../../../..'))
$parserTokens509=$null
$parserErrors509=$null
$ast509=[System.Management.Automation.Language.Parser]::ParseFile((Join-Path $taskRoot509 'Tools/jira-open/opsxj.ps1'),[ref]$parserTokens509,[ref]$parserErrors509)
if($parserErrors509.Count){throw 'OPSXJ_PARSE_FAILED'}
$definitions509=@($ast509.EndBlock.Statements | Where-Object {$_ -is [System.Management.Automation.Language.FunctionDefinitionAst]} | ForEach-Object {$_.Extent.Text})
$toolRoot509=Join-Path $taskRoot509 'Tools/jira-open'
$literalToolRoot509="'"+$toolRoot509.Replace("'","''")+"'"
. ([ScriptBlock]::Create(($definitions509 -join "`n").Replace('$PSScriptRoot',$literalToolRoot509)))
. (Join-Path $taskRoot509 'Tools/jira-open/documentation-local.ps1')
$findings509=@(Test-DocumentacionLocalCambio -RepoRoot $taskRoot509 -ChangeName 'scrum-509-migrar-nueve-apis-administrativas-de-sto' -IssueKey 'SCRUM-509')
if($findings509.Count -gt 0){throw ($findings509 -join "`n")}
'SCRUM509_OFFICIAL_DOCUMENTATION_GATE_PASSED'
