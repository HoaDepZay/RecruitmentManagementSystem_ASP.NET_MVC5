$ErrorActionPreference = 'Stop'
$auditRepoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..\..\..'))
$auditOutput = Join-Path ([IO.Path]::GetTempPath()) ('rms-admin-audit-' + [Guid]::NewGuid().ToString('N'))
$auditProject = Join-Path $PSScriptRoot 'AdminAudit.csproj'
$auditPreviousRoot = $env:RMS_AUDIT_REPOSITORY_ROOT
try {
    $env:RMS_AUDIT_REPOSITORY_ROOT = $auditRepoRoot
    & dotnet restore $auditProject --ignore-failed-sources -p:NuGetAudit=false --disable-parallel -m:1 -v:minimal
    if ($LASTEXITCODE -ne 0) { throw 'Audit restore failed.' }
    & dotnet build $auditProject --no-restore -m:1 -p:UseSharedCompilation=false -p:UseAppHost=false "-p:OutputPath=$auditOutput\" -v:minimal
    if ($LASTEXITCODE -ne 0) { throw 'Audit build failed.' }
    & dotnet (Join-Path $auditOutput 'AdminAudit.dll')
    if ($LASTEXITCODE -ne 0) { throw 'Audit harness execution failed; inspect ERROR cases.' }
    & node (Join-Path $PSScriptRoot 'check-handlers.mjs') $auditOutput
    if ($LASTEXITCODE -ne 0) { throw 'Handler syntax inspection failed to execute.' }
    Write-Output "Audit finished. Product FAIL cases are findings, not a successful regression run. Results: $auditOutput"
} finally {
    $env:RMS_AUDIT_REPOSITORY_ROOT = $auditPreviousRoot
}
