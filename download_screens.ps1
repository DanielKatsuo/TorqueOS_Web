$step8Path = "C:\Users\deton\.gemini\antigravity\brain\ff345f06-dbd2-414a-b645-9a7a8a604532\.system_generated\steps\8\output.txt"
$step38Path = "C:\Users\deton\.gemini\antigravity\brain\ff345f06-dbd2-414a-b645-9a7a8a604532\.system_generated\steps\38\output.txt"

$step8Json = Get-Content -Raw $step8Path | ConvertFrom-Json
$step38Json = Get-Content -Raw $step38Path | ConvertFrom-Json

# Find project TorqueOS (name starts with projects/6136272452921796048)
$torqueProj = $step8Json.projects | Where-Object { $_.name -eq "projects/6136272452921796048" }
$screenInstances = $torqueProj.screenInstances

$screens = $step38Json.screens

$outputDir = Join-Path (Get-Location) "stitch_screens"
if (!(Test-Path $outputDir)) {
    New-Item -ItemType Directory -Path $outputDir | Out-Null
}

foreach ($screen in $screens) {
    if ($null -eq $screen.htmlCode -or $null -eq $screen.htmlCode.downloadUrl) {
        Write-Host "Skipping screen $($screen.title) - no HTML download URL"
        continue
    }

    # Find matching screenInstance to get the label
    $instance = $screenInstances | Where-Object { $_.sourceScreen -eq $screen.name }
    $name = ""
    if ($instance -and $instance.label) {
        $name = $instance.label
    } else {
        $name = $screen.title
    }

    # Clean filename
    $safeName = $name -replace '[\\/:*?"<>|]', '_'
    $safeName = $safeName.Trim()
    $outputPath = Join-Path $outputDir "$safeName.html"

    Write-Host "Downloading '$name' from $($screen.htmlCode.downloadUrl) to '$outputPath'..."
    try {
        Invoke-WebRequest -Uri $screen.htmlCode.downloadUrl -OutFile $outputPath -UseBasicParsing
    } catch {
        Write-Error "Failed to download ${name}. Error: $_"
    }
}
Write-Host "Done downloading screens!"
