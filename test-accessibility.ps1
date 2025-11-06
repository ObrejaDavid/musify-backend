# Test Script for Musify Accessibility API
# PowerShell script for testing accessibility features

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Musify Accessibility API Test Suite" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""

# Configuration
$baseUrl = "http://localhost:5000/api"
$accessibilityUrl = "$baseUrl/Accessibility"

# Function to display test results
function Show-TestResult {
    param($testName, $success, $data)
    
    if ($success) {
        Write-Host "[✓] $testName" -ForegroundColor Green
        if ($data) {
            Write-Host $data -ForegroundColor White
        }
    } else {
        Write-Host "[✗] $testName" -ForegroundColor Red
        if ($data) {
            Write-Host $data -ForegroundColor Red
        }
    }
    Write-Host ""
}

# Test 1: Health Check
Write-Host "Test 1: Health Check" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$accessibilityUrl/health" -Method GET
    $output = $response | ConvertTo-Json -Depth 5
    Show-TestResult "Health Check" $true $output
} catch {
    Show-TestResult "Health Check" $false $_.Exception.Message
}

# Test 2: Get Available Voices
Write-Host "Test 2: Get Available Voices" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$accessibilityUrl/voices" -Method GET
    $output = "Found $($response.count) voices:`n" + ($response.voices -join "`n")
    Show-TestResult "Get Available Voices" $true $output
} catch {
    Show-TestResult "Get Available Voices" $false $_.Exception.Message
}

# Test 3: Text-to-Speech
Write-Host "Test 3: Text-to-Speech Conversion" -ForegroundColor Yellow
try {
    $ttsBody = @{
        text = "Welcome to Musify. This is a test of the accessibility text-to-speech feature."
        rate = 100
        volume = 80
    } | ConvertTo-Json

    $outputPath = "accessibility_test_speech.wav"
    Invoke-RestMethod -Uri "$accessibilityUrl/text-to-speech" `
        -Method POST `
        -ContentType "application/json" `
        -Body $ttsBody `
        -OutFile $outputPath
    
    if (Test-Path $outputPath) {
        Show-TestResult "Text-to-Speech Conversion" $true "Audio saved to: $outputPath"
        
        # Ask if user wants to play the audio
        $play = Read-Host "Play the audio? (Y/N)"
        if ($play -eq "Y" -or $play -eq "y") {
            Start-Process $outputPath
        }
    }
} catch {
    Show-TestResult "Text-to-Speech Conversion" $false $_.Exception.Message
}

# Test 4: Generate ARIA Labels - Song
Write-Host "Test 4: Generate ARIA Labels for Song" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$accessibilityUrl/aria-labels?content=Bohemian Rhapsody&contentType=song" -Method GET
    $output = $response | ConvertTo-Json -Depth 3
    Show-TestResult "ARIA Labels for Song" $true $output
} catch {
    Show-TestResult "ARIA Labels for Song" $false $_.Exception.Message
}

# Test 5: Generate ARIA Labels - Playlist
Write-Host "Test 5: Generate ARIA Labels for Playlist" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$accessibilityUrl/aria-labels?content=Rock Classics&contentType=playlist" -Method GET
    $output = $response | ConvertTo-Json -Depth 3
    Show-TestResult "ARIA Labels for Playlist" $true $output
} catch {
    Show-TestResult "ARIA Labels for Playlist" $false $_.Exception.Message
}

# Test 6: Generate ARIA Labels - Album
Write-Host "Test 6: Generate ARIA Labels for Album" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$accessibilityUrl/aria-labels?content=Abbey Road&contentType=album" -Method GET
    $output = $response | ConvertTo-Json -Depth 3
    Show-TestResult "ARIA Labels for Album" $true $output
} catch {
    Show-TestResult "ARIA Labels for Album" $false $_.Exception.Message
}

# Test 7: Generate ARIA Labels - Button
Write-Host "Test 7: Generate ARIA Labels for Button" -ForegroundColor Yellow
try {
    $response = Invoke-RestMethod -Uri "$accessibilityUrl/aria-labels?content=Play&contentType=button" -Method GET
    $output = $response | ConvertTo-Json -Depth 3
    Show-TestResult "ARIA Labels for Button" $true $output
} catch {
    Show-TestResult "ARIA Labels for Button" $false $_.Exception.Message
}

# Test 8: Test with different TTS settings
Write-Host "Test 8: Text-to-Speech with Custom Settings" -ForegroundColor Yellow
try {
    $voices = (Invoke-RestMethod -Uri "$accessibilityUrl/voices" -Method GET).voices
    
    if ($voices.Count -gt 0) {
        $ttsBody = @{
            text = "Testing with custom voice, rate, and volume settings"
            voice = $voices[0]
            rate = 120
            volume = 90
        } | ConvertTo-Json

        $outputPath = "accessibility_test_custom.wav"
        Invoke-RestMethod -Uri "$accessibilityUrl/text-to-speech" `
            -Method POST `
            -ContentType "application/json" `
            -Body $ttsBody `
            -OutFile $outputPath
        
        if (Test-Path $outputPath) {
            Show-TestResult "Custom TTS Settings" $true "Audio with voice '$($voices[0])' saved to: $outputPath"
        }
    }
} catch {
    Show-TestResult "Custom TTS Settings" $false $_.Exception.Message
}

# Summary
Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Test Suite Completed!" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Note: To test user-specific settings (GET/PUT/DELETE /settings)," -ForegroundColor Yellow
Write-Host "you need to authenticate and provide a Bearer token." -ForegroundColor Yellow
Write-Host ""
Write-Host "For Windows Narrator testing:" -ForegroundColor Cyan
Write-Host "1. Press Win + Ctrl + Enter to start Narrator" -ForegroundColor White
Write-Host "2. Run the API endpoints and Narrator will read the responses" -ForegroundColor White
Write-Host "3. Play the generated WAV files - Narrator will provide context" -ForegroundColor White
