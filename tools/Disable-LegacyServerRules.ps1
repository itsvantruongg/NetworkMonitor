# Only disable the old Debug target's Windows-generated inbound public exceptions.
# Does not open ports, change firewall profiles, or touch installed/custom builds.
[CmdletBinding(SupportsShouldProcess)]
param()
$ErrorActionPreference = 'Stop'
$legacy = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\Server\bin\Debug\net8.0-windows\NetworkMonitor.Server.exe'))
$matchesFound = 0
$rules = Get-NetFirewallRule -PolicyStore ActiveStore -Direction Inbound -Enabled True -Action Allow |
    Where-Object {
        $_.DisplayName -eq 'NetworkMonitor.Server' -and $_.Profile -eq 'Public' -and
        $_.PolicyStoreSourceType -eq 'Local' -and $_.Name -match '^(TCP|UDP) Query User\{[0-9A-F-]+\}'
    }
foreach ($rule in $rules) {
    $app = $rule | Get-NetFirewallApplicationFilter
    $port = $rule | Get-NetFirewallPortFilter
    $scope = $rule | Get-NetFirewallAddressFilter
    if ($app.Program -ne $legacy -or $port.Protocol -notin 'TCP', 'UDP' -or
        $port.LocalPort -ne 'Any' -or $scope.RemoteAddress -ne 'Any') { continue }
    $matchesFound++
    if ($PSCmdlet.ShouldProcess($rule.Name, 'Disable obsolete public inbound exception')) {
        Disable-NetFirewallRule -PolicyStore PersistentStore -Name $rule.Name -ErrorAction Stop
        $check = Get-NetFirewallRule -PolicyStore ActiveStore -Name $rule.Name
        if ($check.Enabled -ne 'False') { throw "Rule still enabled: $($rule.Name)" }
        Write-Output "Disabled $($rule.Name)"
    }
}
Write-Output "Matching enabled legacy rules: $matchesFound"
