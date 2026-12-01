[CmdletBinding()]
param(
	[string]$StringsCsPath,
	[string]$StringsResxPath
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$repoRoot = $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($StringsCsPath))
{
	$StringsCsPath = Join-Path $repoRoot 'src\Strings.cs'
}
if ([string]::IsNullOrWhiteSpace($StringsResxPath))
{
	$StringsResxPath = Join-Path $repoRoot 'src\Strings.resx'
}

$StringsCsPath = [IO.Path]::GetFullPath($StringsCsPath)
$StringsResxPath = [IO.Path]::GetFullPath($StringsResxPath)

if (-not (Test-Path -LiteralPath $StringsCsPath -PathType Leaf))
{
	throw "Strings source file not found: $StringsCsPath"
}
if (-not (Test-Path -LiteralPath $StringsResxPath -PathType Leaf))
{
	throw "Strings resource file not found: $StringsResxPath"
}

$text = [IO.File]::ReadAllText($StringsCsPath, [Text.Encoding]::UTF8)
$newline = if ($text.Contains("`r`n")) { "`r`n" } else { "`n" }

$xml = [Xml.XmlDocument]::new()
$xml.PreserveWhitespace = $true
$xml.Load($StringsResxPath)

$values = @{}
foreach ($data in $xml.DocumentElement.SelectNodes('./data'))
{
	$name = $data.GetAttribute('name')
	$valueNode = $data.SelectSingleNode('./value')
	if (-not [string]::IsNullOrEmpty($name) -and $null -ne $valueNode)
	{
		$values[$name] = $valueNode.InnerText
	}
}

$lines = $text -split "`r?`n"
$propertyPattern = '^[\t ]*public static string ([A-Za-z_][A-Za-z0-9_]*) => Get\(\);'
$propertyIndexes = [Collections.Generic.List[int]]::new()
for ($i = 0; $i -lt $lines.Count; $i++)
{
	if ($lines[$i] -match $propertyPattern)
	{
		$propertyIndexes.Add($i)
	}
}
if ($propertyIndexes.Count -eq 0)
{
	throw 'No public static string properties found in Strings.cs.'
}

$result = [Collections.Generic.List[string]]::new()
$documented = 0
$firstPropertyIndex = $propertyIndexes[0]
$lastPropertyIndex = $propertyIndexes[$propertyIndexes.Count - 1]

for ($i = 0; $i -lt $lines.Count; $i++)
{
	if ($lines[$i] -match '^[\t ]*/// <summary>')
	{
		$summaryEndIndex = $i
		while ($summaryEndIndex -lt $lines.Count -and -not $lines[$summaryEndIndex].Contains('</summary>'))
		{
			$summaryEndIndex++
		}

		$nextIndex = $summaryEndIndex + 1
		if ($nextIndex -lt $lines.Count -and $lines[$nextIndex] -match $propertyPattern)
		{
			$i = $summaryEndIndex
			continue
		}
	}

	if ($lines[$i] -match $propertyPattern)
	{
		$name = $Matches[1]
		if (-not $values.ContainsKey($name))
		{
			throw "Missing Strings.resx value for property '$name'."
		}

		$value = [string]$values[$name]
		$value = $value.Replace('&', '&amp;').Replace('<', '&lt;').Replace('>', '&gt;')
		$parts = $value -split "`r`n|`r|`n"
		$indent = $lines[$i] -replace 'public static.*$', ''

		if ($parts.Count -eq 1)
		{
			$result.Add($indent + '/// <summary>"' + $parts[0] + '"</summary>')
		}
		else
		{
			$result.Add($indent + '/// <summary>"' + $parts[0])
			for ($partIndex = 1; $partIndex -lt $parts.Count; $partIndex++)
			{
				if ($partIndex -eq $parts.Count - 1)
				{
					$result.Add($indent + '/// ' + $parts[$partIndex] + '"</summary>')
				}
				else
				{
					$result.Add($indent + '/// ' + $parts[$partIndex])
				}
			}
		}
		$documented++
	}

	$result.Add($lines[$i])
}

[IO.File]::WriteAllText(
	$StringsCsPath,
	($result -join $newline),
	(New-Object Text.UTF8Encoding($false)))

Write-Host "Synchronized $documented summary lines in '$StringsCsPath'."
