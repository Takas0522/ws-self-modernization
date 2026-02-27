<#
.SYNOPSIS
    dotnet build を実行し、ビルドエラーを構造化出力するヘルパースクリプト

.DESCRIPTION
    指定されたプロジェクトに対して dotnet build を実行し、
    エラーと警告を分類して構造化出力します。

.PARAMETER ProjectPath
    プロジェクトまたはソリューションのパス

.PARAMETER MaxRetries
    最大リトライ回数（デフォルト: 15）

.PARAMETER NoRestore
    パッケージ復元をスキップするかどうか

.EXAMPLE
    .\build-loop.ps1 -ProjectPath "src/TodoApp.sln"
    .\build-loop.ps1 -ProjectPath "src/TodoApp" -MaxRetries 10 -NoRestore
#>

param(
    [Parameter(Mandatory = $true)]
    [string]$ProjectPath,

    [int]$MaxRetries = 15,

    [switch]$NoRestore
)

$attempt = 0
$buildSuccess = $false
$restoreArg = if ($NoRestore) { "--no-restore" } else { "" }

while ($attempt -lt $MaxRetries -and -not $buildSuccess) {
    $attempt++
    Write-Host "`n===== ビルド実行 (試行 $attempt/$MaxRetries) =====" -ForegroundColor Cyan

    # ビルド実行
    $buildOutput = dotnet build $ProjectPath $restoreArg --verbosity normal 2>&1
    $exitCode = $LASTEXITCODE

    # 結果出力
    Write-Host $buildOutput

    if ($exitCode -eq 0) {
        Write-Host "`n✅ ビルド成功 (試行 $attempt 回目)" -ForegroundColor Green
        $buildSuccess = $true
    }
    else {
        # エラーと警告を抽出
        $errors = $buildOutput | Select-String -Pattern ": error " | ForEach-Object { $_.Line.Trim() }
        $warnings = $buildOutput | Select-String -Pattern ": warning " | ForEach-Object { $_.Line.Trim() }

        $errorCount = ($errors | Measure-Object).Count
        $warningCount = ($warnings | Measure-Object).Count

        Write-Host "`n❌ ビルド失敗 (試行 $attempt/$MaxRetries)" -ForegroundColor Red
        Write-Host "  エラー: $errorCount 件, 警告: $warningCount 件" -ForegroundColor Yellow

        if ($errors) {
            Write-Host "`n--- ビルドエラー一覧 ---" -ForegroundColor Red
            $errorCodes = @{}
            foreach ($err in $errors) {
                # エラーコードを抽出して分類
                if ($err -match "(CS\d{4}|NU\d{4}|MSB\d{4})") {
                    $code = $Matches[1]
                    if (-not $errorCodes.ContainsKey($code)) {
                        $errorCodes[$code] = 0
                    }
                    $errorCodes[$code]++
                }
                Write-Host "  $err" -ForegroundColor DarkRed
            }

            if ($errorCodes.Count -gt 0) {
                Write-Host "`n--- エラーコード別集計 ---" -ForegroundColor Yellow
                foreach ($entry in $errorCodes.GetEnumerator() | Sort-Object -Property Value -Descending) {
                    Write-Host "  $($entry.Key): $($entry.Value) 件"
                }
            }
        }

        if ($attempt -lt $MaxRetries) {
            Write-Host "`n⏳ 修正後に再実行してください..." -ForegroundColor Yellow
            break
        }
        else {
            Write-Host "`n⚠️ 最大リトライ回数 ($MaxRetries) に到達しました" -ForegroundColor Red
        }
    }
}

# サマリー出力
Write-Host "`n===== ビルド実行サマリー =====" -ForegroundColor Cyan
Write-Host "  プロジェクト: $ProjectPath"
Write-Host "  試行回数: $attempt/$MaxRetries"
Write-Host "  結果: $(if ($buildSuccess) { '✅ ビルド成功' } else { '❌ ビルド失敗' })"
