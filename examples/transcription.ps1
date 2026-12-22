$utf8 = New-Object System.Text.UTF8Encoding($false, $true)
$reader = New-Object System.IO.StreamReader([Console]::OpenStandardInput(), $utf8)
$text = $reader.ReadToEnd()
if (-not [string]::IsNullOrWhiteSpace($text)) {
    $text = [char]::ConvertFromUtf32(0x1F399) + [char]0xFE0F + ' ' + $text
}
$bytes = $utf8.GetBytes($text)
[Console]::OpenStandardOutput().Write($bytes, 0, $bytes.Length)
