# Quick Start Guide - Musify Accessibility Features

## 🚀 Pornire Rapidă (5 minute)

### Pasul 1: Pornire Aplicație
```powershell
# Navighează la directorul proiectului
cd "d:\Facultate\internship\migrate\musify-backend\Musify"

# Pornește aplicația
dotnet run
```

**Output așteptat:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
```

### Pasul 2: Testare Rapidă
Deschide un nou terminal PowerShell și rulează:

```powershell
cd "d:\Facultate\internship\migrate\musify-backend"
.\test-accessibility.ps1
```

### Pasul 3: Activează Windows Narrator
```
Tastează: Win + Ctrl + Enter
```

### Pasul 4: Testează Text-to-Speech
```powershell
# Generează audio
$body = @{ text = "Welcome to Musify accessibility" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/text-to-speech" `
    -Method POST -ContentType "application/json" -Body $body `
    -OutFile "test.wav"

# Redă audio
Start-Process "test.wav"
```

Narrator va citi comenzile și output-ul! 🎉

---

## 📋 Checklist Testare Accesibilitate

### ✅ Test 1: Health Check (30 secunde)
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/health" | ConvertTo-Json
```
**Verifică:** Status = "healthy", features list

### ✅ Test 2: Voces Disponibile (30 secunde)
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/voices"
```
**Verifică:** Lista de voci Windows SAPI

### ✅ Test 3: Text-to-Speech (1 minut)
```powershell
$body = @{ text = "Testing text to speech"; rate = 100; volume = 80 } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/text-to-speech" `
    -Method POST -ContentType "application/json" -Body $body -OutFile "speech.wav"
Start-Process "speech.wav"
```
**Verifică:** Fișier audio generat și redabil

### ✅ Test 4: ARIA Labels (30 secunde)
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=My Song&contentType=song" | ConvertTo-Json
```
**Verifică:** ARIA attributes (role, aria-label, aria-description)

### ✅ Test 5: Windows Narrator Integration (2 minute)
1. Pornește Narrator (Win + Ctrl + Enter)
2. Rulează oricare din testele de mai sus
3. **Verifică:** Narrator citește JSON responses
4. Redă fișier audio generat
5. **Verifică:** Narrator oferă context pentru audio

---

## 🎯 Test Scenarios Principale

### Scenario A: Developer Testing (fără autentificare)
```powershell
# 1. Health check
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/health"

# 2. Generează speech
$body = @{ text = "Test message" } | ConvertTo-Json
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/text-to-speech" `
    -Method POST -ContentType "application/json" -Body $body -OutFile "test.wav"

# 3. Generează ARIA labels
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Example&contentType=button"
```

### Scenario B: User Settings (cu autentificare)
```powershell
# 1. Login (ajustează credentials)
$loginBody = @{ email = "test@example.com"; password = "Test123!" } | ConvertTo-Json
$token = (Invoke-RestMethod -Uri "http://localhost:5000/api/Auth/login" `
    -Method POST -ContentType "application/json" -Body $loginBody).token

# 2. Setează preferințe accesibilitate
$settingsBody = @{
    textToSpeechEnabled = $true
    speechRate = 120
    highContrastMode = $true
    fontSize = 150
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method PUT -Headers @{ Authorization = "Bearer $token" } `
    -ContentType "application/json" -Body $settingsBody

# 3. Obține setări
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method GET -Headers @{ Authorization = "Bearer $token" }
```

---

## 🔧 Troubleshooting Rapid

### Problemă: "Connection refused"
**Soluție:**
```powershell
# Verifică dacă aplicația rulează
netstat -ano | findstr :5000

# Dacă nu rulează, pornește-o
cd "d:\Facultate\internship\migrate\musify-backend\Musify"
dotnet run
```

### Problemă: "No voices found"
**Soluție:** Verifică vocile instalate
```powershell
Add-Type -AssemblyName System.Speech
(New-Object System.Speech.Synthesis.SpeechSynthesizer).GetInstalledVoices() | 
    ForEach-Object { $_.VoiceInfo.Name }
```

### Problemă: Migration not applied
**Soluție:**
```powershell
cd "d:\Facultate\internship\migrate\musify-backend\Infrastructure"
dotnet ef database update --startup-project ../Musify
```

---

## 📚 Link-uri Rapide Documentație

| Documentație | Descriere |
|--------------|-----------|
| [ACCESSIBILITY_README.md](ACCESSIBILITY_README.md) | Documentație completă (600+ linii) |
| [ACCESSIBILITY_EXAMPLES.md](ACCESSIBILITY_EXAMPLES.md) | Exemple detailed PowerShell/cURL |
| [ACCESSIBILITY_SUMMARY.md](ACCESSIBILITY_SUMMARY.md) | Rezumat tehnic proiect |
| [test-accessibility.ps1](test-accessibility.ps1) | Script automat testare |

---

## 🎓 Pentru Evaluare Internship

### Demonstrare Completă (10 minute)

```powershell
# Deschide 2 terminale PowerShell

# Terminal 1: Pornește aplicația
cd "d:\Facultate\internship\migrate\musify-backend\Musify"
dotnet run

# Terminal 2: Rulează teste
cd "d:\Facultate\internship\migrate\musify-backend"

# Activează Windows Narrator
# Apasă: Win + Ctrl + Enter

# Rulează test suite
.\test-accessibility.ps1

# Rezultat: Toate testele trec, audio files generate, Narrator citește output
```

### Puncte Cheie de Demonstrat

1. ✅ **API Accesibilitate Windows:** System.Speech.Synthesis
2. ✅ **Conformitate WCAG 2.1 Level AA**
3. ✅ **WAI-ARIA 1.2:** Generare automată labels
4. ✅ **Integrare Windows Narrator:** Test live
5. ✅ **Clean Architecture:** 4 layers separate
6. ✅ **RESTful API:** 7 endpoints documentate
7. ✅ **Persistență Date:** EF Core + SQL Server
8. ✅ **Testare Automată:** PowerShell script

---

## 🌟 Features Highlight

### Text-to-Speech
- ✅ Conversie text în audio WAV
- ✅ Configurare voce, viteză, volum
- ✅ Integrare Windows SAPI
- ✅ Compatibilitate screen readers

### Visual Accessibility
- ✅ High contrast mode
- ✅ Font scaling (100-200%)
- ✅ Color schemes (default, dark, high-contrast)
- ✅ Reduce motion

### Screen Reader Support
- ✅ ARIA labels generation
- ✅ Keyboard navigation
- ✅ Audio descriptions
- ✅ Windows Narrator integration

---

## 📞 Support

Pentru întrebări sau probleme:
1. Verifică [ACCESSIBILITY_README.md](ACCESSIBILITY_README.md) - secțiunea Troubleshooting
2. Rulează testele automate: `.\test-accessibility.ps1`
3. Verifică conformitate WCAG: endpoint `/health`

---

**🎯 Timp Total Setup & Test: ~5-10 minute**

**✨ Succes la testare!**
