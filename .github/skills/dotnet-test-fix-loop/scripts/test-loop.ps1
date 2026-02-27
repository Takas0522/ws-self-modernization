<#
.SYNOPSIS
    dotnet test を実行し、失敗テストを構造化出力するヘルパースクリプト

.DESCRIPTION
    指定されたプロジェクトに対して dotnet test を実行し、
    結果を TRX ファイルに保存した上で、失敗テストの情報を構造化して出力します。

.PARAMETER ProjectPath
    テストプロジェクトまたはソリューションのパス

.PARAMETER ResultsDirectory
    テスト結果の出力先ディレクトリ（デフォルト: ./TestResults）

.PARAMETER MaxRetries
    最大リトライ回数（デフォルト: 10）

.EXAMPLE
    .\test-loop.ps1 -ProjectPath "src/TodoApp.Tests" -MaxRetries 5
#>

param(
    [Parameter(Mandatory = $true)]
    [string]$ProjectPath,

    [string]$ResultsDirectory = "./TestResults",

    [int]$MaxRetries = 10
)

$attempt = 0
$allPassed = $false

while ($attempt -lt $MaxRetries -and -not $allPassed) {
    $attempt++
    Write-Host "`n===== テスト実行 (試行 $attempt/$MaxRetries) =====" -ForegroundColor Cyan

    $trxFile = "TestResults_$attempt.trx"

    # テスト実行
    $testOutput = dotnet test $ProjectPath `
        --logger "trx;LogFileName=$trxFile" `
        --results-directory $ResultsDirectory `
        --verbosity normal 2>&1

    $exitCode = $LASTEXITCODE

    # 結果出力
    Write-Host $testOutput

    if ($exitCode -eq 0) {
        Write-Host "`n✅ 全テスト成功 (試行 $attempt 回目)" -ForegroundColor Green
        $allPassed = $true
    }
    else {
        Write-Host "`n❌ テスト失敗あり (試行 $attempt/$MaxRetries)" -ForegroundColor Red

        # TRX ファイルから失敗テスト情報を抽出
        $trxPath = Join-Path $ResultsDirectory $trxFile
        if (Test-Path $trxPath) {
            [xml]$trx = Get-Content $trxPath
            $ns = @{ t = "http://microsoft.com/schemas/VisualStudio/TeamTest/2010" }
            $failed = Select-Xml -Xml $trx -XPath "//t:UnitTestResult[@outcome='Failed']" -Namespace $ns

            if ($failed) {
                Write-Host "`n--- 失敗テスト一覧 ---" -ForegroundColor Yellow
                foreach ($result in $failed) {
                    $testName = $result.Node.testName
                    $message = $result.Node.Output.ErrorInfo.Message
                    Write-Host "  ❌ $testName" -ForegroundColor Red
                    if ($message) {
                        $shortMsg = ($message -split "`n")[0]
                        Write-Host "     → $shortMsg" -ForegroundColor DarkGray
                    }
                }
            }
        }

        if ($attempt -lt $MaxRetries) {
            Write-Host "`n⏳ 修正後に再実行してください..." -ForegroundColor Yellow
            # スクリプトを手動で使う場合はここで中断
            # 自動ループの場合は呼び出し元が修正を実施する
            break
        }
        else {
            Write-Host "`n⚠️ 最大リトライ回数 ($MaxRetries) に到達しました" -ForegroundColor Red
        }
    }
}

# サマリー出力
Write-Host "`n===== テスト実行サマリー =====" -ForegroundColor Cyan
Write-Host "  試行回数: $attempt/$MaxRetries"
Write-Host "  結果: $(if ($allPassed) { '✅ 全件成功' } else { '❌ 失敗あり' })"
Write-Host "  結果ディレクトリ: $ResultsDirectory"
