# Optional. Run manually as administrator for ONE verified IPv4 client on a trusted interface.
# This file is never run by NetworkMonitor.Server.
[CmdletBinding(SupportsShouldProcess, ConfirmImpact='High')]
param(
    [Parameter(Mandatory)][ipaddress] $ServerIP,
    [Parameter(Mandatory)][ipaddress] $ClientIP,
    [ValidateSet('Debug', 'Release')][string] $Configuration = 'Debug',
    [ValidateRange(1024,65535)][int] $Port = 45888
)
$ErrorActionPreference = 'Stop'
foreach ($ip in $ServerIP,$ClientIP) {
    if ($ip.AddressFamily -ne 'InterNetwork' -or [ipaddress]::IsLoopback($ip) -or
        $ip.GetAddressBytes()[0] -eq 0 -or $ip.GetAddressBytes()[0] -ge 224) {
        throw 'Use individual IPv4 unicast addresses. Loopback needs no exception.'
    }
}
if ($ServerIP.Equals($ClientIP)) { throw 'The server and client must be different devices.' }
$path = Join-Path $PSScriptRoot "..\Server\bin\$Configuration\net8.0-windows10.0.19041.0\NetworkMonitor.Server.exe"
$exe = (Resolve-Path -LiteralPath $path).Path
$nic = @(Get-NetIPAddress -IPAddress $ServerIP.IPAddressToString -AddressFamily IPv4 -AddressState Preferred)
if ($nic.Count -ne 1) { throw 'Select one active local IPv4 address.' }
if ($nic[0].PrefixLength -lt 8) { throw 'Invalid subnet.' }
$local = $ServerIP.GetAddressBytes()
$remote = $ClientIP.GetAddressBytes()
for ($i = 0; $i -lt $nic[0].PrefixLength; $i++) {
    $byteIndex = [int][Math]::Floor($i / 8)
    $mask = 128 -shr ($i % 8)
    if (($local[$byteIndex] -band $mask) -ne ($remote[$byteIndex] -band $mask)) {
        throw 'The client is outside the selected subnet.'
    }
}
$connection = @(Get-NetConnectionProfile -InterfaceIndex $nic[0].InterfaceIndex)
if ($connection.Count -ne 1) { throw 'No unique network profile. No exception was added.' }
$profile = $connection[0].NetworkCategory.ToString()
if ($profile -eq 'DomainAuthenticated') { $profile = 'Domain' }
if ($profile -notin 'Domain','Private','Public') { throw 'Unknown network profile.' }
$interface = $nic[0].InterfaceAlias
if ([System.Management.Automation.WildcardPattern]::ContainsWildcardCharacters($interface)) {
    throw 'Interface name must be literal.'
}
$id = "NetworkMonitor-$Configuration-$ServerIP-$Port-$ClientIP"
$summary = "$exe on $interface ($profile) at $ServerIP port TCP $Port from $ClientIP only"
if ($PSCmdlet.ShouldProcess($summary, 'Allow verified client address')) {
    New-NetFirewallRule -Name $id -DisplayName $id -Program $exe -Direction Inbound -Protocol TCP -LocalPort $Port -LocalAddress $ServerIP.IPAddressToString -RemoteAddress $ClientIP.IPAddressToString -Profile $profile -InterfaceAlias $interface -Action Allow -EdgeTraversalPolicy Block -Enabled True
}
