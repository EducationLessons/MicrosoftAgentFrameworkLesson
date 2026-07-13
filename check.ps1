try {
	$asm = [System.Reflection.Assembly]::LoadFrom("$env:USERPROFILE\.nuget\packages\openai\2.11.0\lib\net10.0\OpenAI.dll")
	$types = $asm.GetExportedTypes()
} catch [System.Reflection.ReflectionTypeLoadException] {
	$types = $_.Exception.Types | Where-Object { $_ -ne $null }
}
$candidates = $types | Where-Object { $_.Name -like '*Client*' -or $_.Name -like '*Extensions*' }
foreach ($t in $candidates) {
	try {
		$methods = $t.GetMethods() | Where-Object { $_.Name -like '*Response*' }
	} catch { continue }
	if ($methods) {
		Write-Host "Type: $($t.FullName)"
		$methods | ForEach-Object { Write-Host "  $($_.Name)" }
	}
}
