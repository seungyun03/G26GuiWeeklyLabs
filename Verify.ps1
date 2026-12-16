$ErrorActionPreference = 'Stop'
$resultDir = Join-Path $PSScriptRoot 'TestResults'
$null = New-Item -ItemType Directory -Path $resultDir -Force
foreach ($project in (Get-ChildItem $PSScriptRoot -Recurse -Filter *.csproj)) {
    & dotnet build $project.FullName -c Release --nologo -v quiet
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $($project.Name)" }
    $exe = Join-Path $project.DirectoryName "bin\Release\net10.0-windows\$($project.BaseName).exe"
    $report = Join-Path $resultDir "$($project.BaseName).json"
    $proc = Start-Process -FilePath $exe -ArgumentList @('--self-test', '--report', ('"' + $report + '"')) -WindowStyle Hidden -PassThru -Wait
    if ($proc.ExitCode -ne 0) { throw "Test failed: $($project.Name)" }
    $data = Get-Content $report -Raw | ConvertFrom-Json
    if (-not $data.success) { throw "Failed report: $report" }
    Write-Output "$($project.BaseName): $($data.passed.Count) checks passed"
}
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) { throw 'MSBuild and MFC tools are required.' }
foreach ($folder in @('Week03-MFC', 'Week05-MFC')) {
    $project = Join-Path $PSScriptRoot "$folder\G26W03MFC\G26W03MFC.vcxproj"
    & $msbuild $project /p:Configuration=Release /p:Platform=x64 /verbosity:quiet /nologo
    if ($LASTEXITCODE -ne 0) { throw "Build failed: $folder" }
    $exe = Get-ChildItem (Join-Path $PSScriptRoot $folder) -Recurse -Filter G26W03MFC.exe | Select-Object -First 1
    $proc = Start-Process -FilePath $exe.FullName -ArgumentList '--self-test' -WorkingDirectory $exe.DirectoryName -WindowStyle Hidden -PassThru -Wait
    if ($proc.ExitCode -ne 0) { throw "Test failed: $folder" }
    $report = Join-Path $exe.DirectoryName 'test-result.json'
    $data = Get-Content $report -Raw | ConvertFrom-Json
    if (-not $data.success) { throw "Failed report: $report" }
    Copy-Item $report (Join-Path $resultDir "$folder.json")
    Write-Output "$folder`: $($data.assertions) checks passed"
}
