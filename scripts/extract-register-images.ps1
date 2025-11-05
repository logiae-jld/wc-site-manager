param(
    [string]$RepoRoot = ".",
    [string]$OldFolder = "Old",
    [string]$TargetImages = "FTPSM4\Resources\Images",
    [string]$CsprojPath = "FTPSM4\FTPSM4.csproj"
)

# Ensure target folder exists
$targetFull = Join-Path $RepoRoot $TargetImages
New-Item -Path $targetFull -ItemType Directory -Force | Out-Null

# Find register.resx files (and similar)
$resxFiles = Get-ChildItem -Path (Join-Path $RepoRoot $OldFolder) -Filter "register.resx" -Recurse -ErrorAction SilentlyContinue
if ($resxFiles.Count -eq 0) {
    # fallback: any resx whose filename contains "register"
    $resxFiles = Get-ChildItem -Path (Join-Path $RepoRoot $OldFolder) -Filter "*.resx" -Recurse | Where-Object { $_.Name -match "register" }
}

if ($resxFiles.Count -eq 0) {
    Write-Host "No register.resx found under '$OldFolder'. If resources are stored as files, run a manual copy from the WinForms project Resources folder."
    exit 1
}

Add-Type -AssemblyName System.Drawing -ErrorAction SilentlyContinue

foreach ($resx in $resxFiles) {
    Write-Host "Reading resources from $($resx.FullName)..."
    try {
        $reader = New-Object System.Resources.ResXResourceReader($resx.FullName)
    } catch {
        Write-Warning ("Failed to open {0}: {1}" -f $resx.FullName, $_)
        continue
    }

    $enumerator = $reader.GetEnumerator()
    while ($enumerator.MoveNext()) {
        $key = $enumerator.Key
        $value = $enumerator.Value
        if ($null -eq $key) { continue }

        # sanitize filename
        $sanitized = ($key -replace '[\\/:*?"<>| ]', '_').Trim()
        $outPath = $null

        try {
            if ($value -is [System.Byte[]]) {
                # raw bytes (maybe already in correct format); try to detect extension by header
                $bytes = $value
                $ext = "bin"
                if ($bytes.Length -ge 8) {
                    $hdr = [System.BitConverter]::ToString($bytes,0,8)
                    if ($hdr.StartsWith("89-50-4E-47")) { $ext = "png" }
                    elseif ($hdr.StartsWith("47-49-46-38")) { $ext = "gif" }
                    elseif ($hdr.StartsWith("FF-D8-FF")) { $ext = "jpg" }
                    elseif ($hdr.StartsWith("42-4D")) { $ext = "bmp" }
                    elseif ($hdr.StartsWith("00-00-01-00") -or $hdr.StartsWith("00-00-02-00")) { $ext = "ico"}
                }
                $outPath = Join-Path $targetFull ($sanitized + "." + $ext)
                [IO.File]::WriteAllBytes($outPath, $bytes)
                Write-Host "Wrote $outPath"
            }
            elseif ($value -is [System.Drawing.Bitmap]) {
                $outPath = Join-Path $targetFull ($sanitized + ".png")
                $value.Save($outPath, [System.Drawing.Imaging.ImageFormat]::Png)
                Write-Host "Saved bitmap $outPath"
            }
            elseif ($value -is [System.Drawing.Icon]) {
                $outPath = Join-Path $targetFull ($sanitized + ".ico")
                $fs = [IO.File]::Open($outPath, [IO.FileMode]::Create)
                $value.Save($fs)
                $fs.Close()
                Write-Host "Saved icon $outPath"
            }
            elseif ($value -is [System.IO.MemoryStream]) {
                $outPath = Join-Path $targetFull ($sanitized + ".png")
                $bytes = $value.ToArray()
                [IO.File]::WriteAllBytes($outPath, $bytes)
                Write-Host "Saved stream $outPath"
            }
            else {
                # Unknown type: try to serialize or skip
                Write-Host "Skipping resource $sanitized (type $($value.GetType().FullName))"
            }
        } catch {
            # Use explicit formatting so the parser does not confuse $sanitized: $_ with a scope/operator
            Write-Warning ("Failed to write resource {0}: {1}" -f ${sanitized}, $_)
        }
    }

    $reader.Close()
}

# Ensure MAUI project includes Resources/Images as MauiImage (wildcard). Modify csproj if necessary.
$csprojFull = Join-Path $RepoRoot $CsprojPath
if (Test-Path $csprojFull) {
    $text = Get-Content $csprojFull -Raw
    if ($text -notmatch '<MauiImage\s+Include\s*=\s*"(Resources\\\\Images\\\\\*\*\\\\\*\.\*)"\s*\/>') {
        # Insert an ItemGroup before the closing Project tag
        $insertion = "`n  <ItemGroup>`n    <MauiImage Include=`"Resources\\Images\\**\\*.*`" />`n  </ItemGroup>`n"
        $newText = $text -replace '</Project>',$insertion + '</Project>'
        Set-Content -Path $csprojFull -Value $newText -Encoding UTF8
        Write-Host "Updated $CsprojPath to include Resources\\Images as MauiImage."
    } else {
        Write-Host "$CsprojPath already contains a MauiImage include for Resources\\Images."
    }
} else {
    Write-Warning "Project file $CsprojPath not found — remember to verify MAUI image include in your .csproj."
}

Write-Host "DONE. Open the MAUI project in Visual Studio, confirm files are under Resources/Images and Build Action is MauiImage, then __Clean__ and __Rebuild__."