$ErrorActionPreference = 'Continue'
$log = 'D:\OPENCODE\RP500\04_analysis_scripts\usbdesc\install_driver.log'
"=== $(Get-Date -Format o) ===" | Out-File -FilePath $log -Encoding utf8
"whoami: $(whoami)" | Out-File -FilePath $log -Append -Encoding utf8
"--- pnputil add-driver ---" | Out-File -FilePath $log -Append -Encoding utf8
& pnputil.exe /add-driver 'D:\OPENCODE\RP500\04_analysis_scripts\usbdesc\rp500dfu.inf' /install 2>&1 |
    Out-File -FilePath $log -Append -Encoding utf8
"--- scan devices ---" | Out-File -FilePath $log -Append -Encoding utf8
& pnputil.exe /scan-devices 2>&1 | Out-File -FilePath $log -Append -Encoding utf8
"--- device state ---" | Out-File -FilePath $log -Append -Encoding utf8
$id = 'USB\VID_FFFF&PID_FFFE\6&38DD3522&0&7'
Get-PnpDevice -InstanceId $id -ErrorAction SilentlyContinue |
    Select-Object Status, Class, FriendlyName, InstanceId, Problem |
    Format-List | Out-String | Out-File -FilePath $log -Append -Encoding utf8
"--- driver binding ---" | Out-File -FilePath $log -Append -Encoding utf8
foreach ($k in 'DEVPKEY_Device_Service','DEVPKEY_Device_DriverInfPath','DEVPKEY_Device_DriverDesc') {
    try {
        $p = Get-PnpDeviceProperty -InstanceId $id -KeyName $k -ErrorAction Stop
        "$k = $($p.Data)" | Out-File -FilePath $log -Append -Encoding utf8
    } catch {
        "$k = <none>" | Out-File -FilePath $log -Append -Encoding utf8
    }
}
"=== done ===" | Out-File -FilePath $log -Append -Encoding utf8
