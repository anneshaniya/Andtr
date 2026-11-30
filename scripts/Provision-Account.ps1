param(
    [Parameter(Mandatory=$true)][string]$Email,
    [Parameter(Mandatory=$true)][string]$DisplayName,
    [ValidateSet('Employee','Customer')][string]$Role = 'Customer',
    [switch]$Demo
)
$ErrorActionPreference = 'Stop'
$taskRoot = Split-Path -Parent $PSScriptRoot
if (-not $env:ConnectionStrings__DefaultConnection) {
    $env:ConnectionStrings__DefaultConnection = 'Server=(localdb)\MSSQLLocalDB;Database=ANDtr_Group06;Trusted_Connection=True;TrustServerCertificate=True'
}
$taskPassword = Read-Host 'New password (12+ characters, upper/lower/digit/symbol)' -AsSecureString
try {
    $env:Provision__Email = $Email
    $env:Provision__Name = $DisplayName
    $env:Provision__Role = $Role
    $env:Provision__Password = [System.Net.NetworkCredential]::new('', $taskPassword).Password
    $taskArgs = @('run','--project', (Join-Path $taskRoot 'src/ANDtr.Web'), '--', '--provision')
    if ($Demo) { $taskArgs += '--demo' }
    & dotnet @taskArgs
    if ($LASTEXITCODE -ne 0) { throw 'Account provisioning failed. Review the error above.' }
} finally {
    Remove-Item Env:\Provision__Password -ErrorAction SilentlyContinue
    Remove-Item Env:\Provision__Email -ErrorAction SilentlyContinue
    Remove-Item Env:\Provision__Name -ErrorAction SilentlyContinue
    Remove-Item Env:\Provision__Role -ErrorAction SilentlyContinue
}
