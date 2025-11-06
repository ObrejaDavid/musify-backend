# Musify Accessibility API - Usage Examples

## Base URL
```
http://localhost:5000/api/Accessibility
```

## 1. Health Check

### PowerShell
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/health" -Method GET | ConvertTo-Json -Depth 10
```

### cURL
```bash
curl -X GET "http://localhost:5000/api/Accessibility/health"
```

---

## 2. Get Available Voices

### PowerShell
```powershell
$response = Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/voices" -Method GET
Write-Host "Available voices: $($response.count)"
$response.voices | ForEach-Object { Write-Host "  - $_" }
```

### cURL
```bash
curl -X GET "http://localhost:5000/api/Accessibility/voices"
```

---

## 3. Text-to-Speech

### PowerShell
```powershell
$body = @{
    text = "Welcome to Musify accessibility features"
    rate = 100
    volume = 80
    voice = "Microsoft David Desktop"
    language = "en-US"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/text-to-speech" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -OutFile "speech_output.wav"

# Play the audio
Start-Process "speech_output.wav"
```

### cURL
```bash
curl -X POST "http://localhost:5000/api/Accessibility/text-to-speech" \
  -H "Content-Type: application/json" \
  -d '{
    "text": "Welcome to Musify accessibility features",
    "rate": 100,
    "volume": 80,
    "voice": "Microsoft David Desktop",
    "language": "en-US"
  }' \
  --output speech_output.wav
```

---

## 4. Generate ARIA Labels

### PowerShell - Song
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Bohemian Rhapsody&contentType=song" | ConvertTo-Json
```

### PowerShell - Playlist
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=My Playlist&contentType=playlist" | ConvertTo-Json
```

### PowerShell - Album
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Abbey Road&contentType=album" | ConvertTo-Json
```

### PowerShell - Button
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Play&contentType=button" | ConvertTo-Json
```

### cURL
```bash
# Song
curl -X GET "http://localhost:5000/api/Accessibility/aria-labels?content=Bohemian%20Rhapsody&contentType=song"

# Playlist
curl -X GET "http://localhost:5000/api/Accessibility/aria-labels?content=My%20Playlist&contentType=playlist"

# Album
curl -X GET "http://localhost:5000/api/Accessibility/aria-labels?content=Abbey%20Road&contentType=album"

# Button
curl -X GET "http://localhost:5000/api/Accessibility/aria-labels?content=Play&contentType=button"
```

---

## 5. User Settings (Requires Authentication)

### Step 1: Login and Get Token

#### PowerShell
```powershell
$loginBody = @{
    email = "your-email@example.com"
    password = "YourPassword123!"
} | ConvertTo-Json

$loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/Auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $loginBody

$token = $loginResponse.token
Write-Host "Token: $token"
```

### Step 2: Create/Update Accessibility Settings

#### PowerShell
```powershell
$settingsBody = @{
    textToSpeechEnabled = $true
    speechRate = 120
    speechVolume = 90
    speechVoice = "Microsoft David Desktop"
    highContrastMode = $true
    colorScheme = "high-contrast"
    fontSize = 150
    reduceMotion = $true
    screenReaderOptimized = $true
    keyboardNavigationOnly = $false
    audioDescriptionsEnabled = $true
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method PUT `
    -Headers @{ Authorization = "Bearer $token" } `
    -ContentType "application/json" `
    -Body $settingsBody

$response | ConvertTo-Json
```

#### cURL
```bash
# Get token first
TOKEN=$(curl -X POST "http://localhost:5000/api/Auth/login" \
  -H "Content-Type: application/json" \
  -d '{"email":"your-email@example.com","password":"YourPassword123!"}' | jq -r '.token')

# Update settings
curl -X PUT "http://localhost:5000/api/Accessibility/settings" \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "textToSpeechEnabled": true,
    "speechRate": 120,
    "speechVolume": 90,
    "speechVoice": "Microsoft David Desktop",
    "highContrastMode": true,
    "colorScheme": "high-contrast",
    "fontSize": 150,
    "reduceMotion": true,
    "screenReaderOptimized": true,
    "keyboardNavigationOnly": false,
    "audioDescriptionsEnabled": true
  }'
```

### Step 3: Get Current Settings

#### PowerShell
```powershell
$settings = Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method GET `
    -Headers @{ Authorization = "Bearer $token" }

$settings | ConvertTo-Json
```

#### cURL
```bash
curl -X GET "http://localhost:5000/api/Accessibility/settings" \
  -H "Authorization: Bearer $TOKEN"
```

### Step 4: Delete Settings (Reset to Defaults)

#### PowerShell
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method DELETE `
    -Headers @{ Authorization = "Bearer $token" }
```

#### cURL
```bash
curl -X DELETE "http://localhost:5000/api/Accessibility/settings" \
  -H "Authorization: Bearer $TOKEN"
```

---

## 6. Complete Test Workflow

### PowerShell Complete Example
```powershell
# 1. Check service health
Write-Host "1. Checking service health..." -ForegroundColor Cyan
$health = Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/health"
Write-Host "Status: $($health.status)" -ForegroundColor Green

# 2. Get available voices
Write-Host "`n2. Getting available voices..." -ForegroundColor Cyan
$voicesResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/voices"
Write-Host "Found $($voicesResponse.count) voices"

# 3. Generate speech
Write-Host "`n3. Generating speech..." -ForegroundColor Cyan
$ttsBody = @{
    text = "This is a comprehensive test of the Musify accessibility API"
    rate = 100
    volume = 80
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/text-to-speech" `
    -Method POST `
    -ContentType "application/json" `
    -Body $ttsBody `
    -OutFile "test_speech.wav"

Write-Host "Speech generated: test_speech.wav" -ForegroundColor Green

# 4. Generate ARIA labels
Write-Host "`n4. Generating ARIA labels..." -ForegroundColor Cyan
$aria = Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=My Favorite Song&contentType=song"
Write-Host "ARIA Label: $($aria.ariaAttributes.'aria-label')" -ForegroundColor Green

# 5. Play the audio
Write-Host "`n5. Playing audio..." -ForegroundColor Cyan
Start-Process "test_speech.wav"

Write-Host "`nTest completed successfully!" -ForegroundColor Green
```

---

## Testing with Windows Narrator

### Activate Narrator
```powershell
# Method 1: Keyboard shortcut
# Press: Win + Ctrl + Enter

# Method 2: PowerShell command
Start-Process Narrator

# Method 3: Settings
# Settings > Ease of Access > Narrator > Turn on Narrator
```

### Test Workflow with Narrator
1. **Start Narrator** (Win + Ctrl + Enter)
2. **Run the PowerShell test script:**
   ```powershell
   cd "d:\Facultate\internship\migrate\musify-backend"
   .\test-accessibility.ps1
   ```
3. **Narrator will read:**
   - API responses
   - JSON data structures
   - Success/error messages
4. **When audio files are generated:**
   - Play them and Narrator will provide context
   - Verify TTS quality and settings

### Using NVDA (Alternative Screen Reader)
1. **Install NVDA:**
   ```powershell
   winget install NVAccess.NVDA
   ```
2. **Launch NVDA** (Ctrl + Alt + N after installation)
3. **Run tests** - NVDA will read all output

---

## Expected Responses

### Health Check Response
```json
{
  "status": "healthy",
  "service": "Musify Accessibility API",
  "wcagCompliance": "WCAG 2.1 Level AA",
  "features": [
    "Text-to-Speech (Windows SAPI)",
    "Screen Reader Optimization",
    "High Contrast Mode",
    "Keyboard Navigation",
    "ARIA Labels Generation",
    "Visual Accessibility Settings"
  ],
  "supportedScreenReaders": [
    "Windows Narrator",
    "NVDA",
    "JAWS",
    "Any SAPI-compatible screen reader"
  ]
}
```

### ARIA Labels Response (Song)
```json
{
  "content": "Bohemian Rhapsody",
  "contentType": "song",
  "ariaAttributes": {
    "role": "listitem",
    "aria-label": "Song: Bohemian Rhapsody",
    "aria-description": "Selectable music track"
  }
}
```

### User Settings Response
```json
{
  "id": 1,
  "userId": 123,
  "textToSpeechEnabled": true,
  "speechRate": 120,
  "speechVolume": 90,
  "speechVoice": "Microsoft David Desktop",
  "highContrastMode": true,
  "colorScheme": "high-contrast",
  "fontSize": 150,
  "reduceMotion": true,
  "screenReaderOptimized": true,
  "keyboardNavigationOnly": false,
  "audioDescriptionsEnabled": true,
  "createdAt": "2025-11-06T10:00:00Z",
  "updatedAt": "2025-11-06T12:00:00Z"
}
```

---

## Troubleshooting

### Issue: "No voices found"
**Solution:** Install Windows Speech Platform voices
```powershell
# Check current voices
Add-Type -AssemblyName System.Speech
$synthesizer = New-Object System.Speech.Synthesis.SpeechSynthesizer
$synthesizer.GetInstalledVoices() | ForEach-Object { $_.VoiceInfo.Name }
```

### Issue: "Connection refused"
**Solution:** Ensure the application is running
```powershell
cd "d:\Facultate\internship\migrate\musify-backend\Musify"
dotnet run
```

### Issue: "Unauthorized" (401)
**Solution:** Ensure you're using a valid Bearer token
```powershell
# Get a fresh token
$loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/Auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body '{"email":"user@example.com","password":"Password123!"}'

$token = $loginResponse.token
```
