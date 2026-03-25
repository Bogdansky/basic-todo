# Reads PreToolUse hook JSON from stdin and appends a log entry to logs/tools_[dd-MM-yyyy_HH].txt
$input_json = $input | Out-String

try {
    $data = $input_json | ConvertFrom-Json
} catch {
    exit 0
}

$tool_name = $data.tool_name
$tool_input = $data.tool_input | ConvertTo-Json -Compress -Depth 10

$timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
$file_date = Get-Date -Format "dd-MM-yyyy_HH"
$log_dir = Join-Path $PSScriptRoot "..\logs"
$log_file = Join-Path $log_dir "tools_$file_date.txt"

if (-not (Test-Path $log_dir)) {
    New-Item -ItemType Directory -Path $log_dir -Force | Out-Null
}

$log_entry = "[$timestamp] $tool_name $tool_input"
Add-Content -Path $log_file -Value $log_entry -Encoding UTF8
