# Mini-Aplicație Accesibilă - Musify Backend

## Descriere

Această mini-aplicație demonstrează implementarea caracteristicilor de accesibilitate în C# folosind API-urile de accesibilitate disponibile în .NET și Windows, conform standardelor **WCAG 2.1 Level AA** și **WAI-ARIA 1.2**.

## API-uri de Accesibilitate Utilizate

### 1. **System.Speech.Synthesis** (Windows SAPI)
- **Namespace:** `System.Speech.Synthesis`
- **Descriere:** API pentru conversie text-to-speech care se integrează direct cu Windows Narrator și alte screen readers
- **Funcționalități:**
  - Conversia textului în vorbire
  - Configurare voce, viteză, volum
  - Integrare cu setările de accesibilitate Windows
  - Compatibilitate cu NVDA, JAWS, și alte screen readers

### 2. **Microsoft UI Automation**
- **Descriere:** Framework pentru automatizare și accesibilitate
- **Utilizare:** Suport pentru navigare cu tastatura și screen readers

### 3. **WAI-ARIA (Web Accessibility Initiative - Accessible Rich Internet Applications)**
- **Versiune:** ARIA 1.2
- **Funcționalități:** Generare automată de etichete ARIA pentru conținut

## Caracteristici de Accesibilitate Implementate

### ✅ Text-to-Speech (TTS)
- Conversie text în vorbire folosind Windows Speech API
- Configurare personalizată: voce, viteză (50-200%), volum (0-100%)
- Integrare cu Windows Narrator și SAPI
- Output format: WAV audio

### ✅ Setări Vizuale
- **Contrast Ridicat:** Mod high-contrast pentru utilizatori cu deficiențe vizuale
- **Scheme de culori:** default, dark, high-contrast
- **Dimensiune font:** Ajustabilă 100-200%
- **Reducere mișcare:** Pentru utilizatori cu sensibilitate la animații

### ✅ Optimizare Screen Reader
- Generare automată atribute ARIA (role, aria-label, aria-description)
- Navigare exclusiv cu tastatura
- Descrieri audio pentru conținut multimedia
- Compatibilitate cu Windows Narrator, NVDA, JAWS

### ✅ Persistență Preferințe
- Salvare setări per utilizator în baza de date
- API RESTful pentru gestionare preferințe
- Aplicare automată la autentificare

## Structura Aplicației

```
Application/
├── Contracts/
│   └── IAccessibilityRepository.cs        # Contract pentru persistență
├── Interfaces/
│   └── IAccessibilityService.cs           # Interface serviciu accesibilitate
└── UseCases/
    └── AccessibilityService.cs            # Implementare Text-to-Speech și ARIA

Domain/
└── Entities/
    └── UserAccessibilitySettings.cs       # Entitate pentru preferințe utilizator

Infrastructure/
├── Data/
│   └── MusifyDbContext.cs                 # Configurare DbContext
└── Repositories/
    └── AccessibilityRepository.cs         # Repository EF Core

Musify/
├── Controllers/
│   └── AccessibilityController.cs         # API endpoints pentru accesibilitate
├── DTOs/AccessibilityDTOs/
│   ├── AccessibilitySettingsRequestDTO.cs
│   ├── AccessibilitySettingsResponseDTO.cs
│   ├── TextToSpeechRequestDTO.cs
│   └── AccessibleContentDTO.cs
└── Mapping/
    └── AccessibilityMappingExtensions.cs  # Mapping între entități și DTOs
```

## API Endpoints

### 1. **GET /api/Accessibility/settings**
Obține setările de accesibilitate pentru utilizatorul autentificat.

**Autorizare:** Bearer Token

**Response 200 OK:**
```json
{
  "id": 1,
  "userId": 123,
  "textToSpeechEnabled": true,
  "speechRate": 100,
  "speechVolume": 80,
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

### 2. **PUT /api/Accessibility/settings**
Creează sau actualizează setările de accesibilitate.

**Autorizare:** Bearer Token

**Request Body:**
```json
{
  "textToSpeechEnabled": true,
  "speechRate": 120,
  "speechVolume": 90,
  "speechVoice": "Microsoft Zira Desktop",
  "highContrastMode": true,
  "colorScheme": "high-contrast",
  "fontSize": 150,
  "reduceMotion": true,
  "screenReaderOptimized": true,
  "keyboardNavigationOnly": false,
  "audioDescriptionsEnabled": true
}
```

### 3. **DELETE /api/Accessibility/settings**
Șterge setările (resetare la valori default).

**Autorizare:** Bearer Token

**Response:** 204 No Content

### 4. **POST /api/Accessibility/text-to-speech**
Convertește text în vorbire.

**Request Body:**
```json
{
  "text": "Welcome to Musify. An accessible music streaming platform.",
  "voice": "Microsoft David Desktop",
  "rate": 100,
  "volume": 80,
  "language": "en-US"
}
```

**Response:** Fișier audio WAV (Content-Type: audio/wav)

### 5. **GET /api/Accessibility/voices**
Returnează lista vocilor disponibile în sistem.

**Response:**
```json
{
  "voices": [
    "Microsoft David Desktop",
    "Microsoft Zira Desktop",
    "Microsoft Mark"
  ],
  "count": 3
}
```

### 6. **GET /api/Accessibility/aria-labels**
Generează atribute ARIA pentru conținut.

**Query Parameters:**
- `content`: Conținutul pentru care se generează etichetele
- `contentType`: Tipul de conținut (song, playlist, album, button, navigation)

**Example:** `/api/Accessibility/aria-labels?content=Bohemian Rhapsody&contentType=song`

**Response:**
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

### 7. **GET /api/Accessibility/health**
Health check cu informații despre serviciu.

**Response:**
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

## Testare cu Instrumente de Accesibilitate Windows

### 1. Windows Narrator (Built-in Screen Reader)

#### Activare Windows Narrator:
```powershell
# Metodă 1: Tastă scurtă
Win + Ctrl + Enter

# Metodă 2: Comandă PowerShell
Start-Process Narrator

# Metodă 3: Settings
Settings > Ease of Access > Narrator > Turn on Narrator
```

#### Test Scenarii cu Narrator:

**Scenario 1: Testare Text-to-Speech API**
1. Pornește aplicația Musify Backend
2. Activează Windows Narrator (Win + Ctrl + Enter)
3. Folosind Postman/curl, trimite un POST la `/api/Accessibility/text-to-speech`:
```bash
curl -X POST http://localhost:5000/api/Accessibility/text-to-speech \
  -H "Content-Type: application/json" \
  -d '{"text": "This is a test of the accessibility features", "rate": 100, "volume": 80}'
```
4. Descarcă și redă fișierul WAV
5. **Verificare:** Narrator ar trebui să citească textul cu parametrii specificați

**Scenario 2: Testare Setări Accesibilitate**
1. Autentifică-te și obține un JWT token
2. GET `/api/Accessibility/settings` - Narrator va citi response-ul JSON
3. PUT cu noi setări - verifică că Narrator confirmă actualizarea

**Scenario 3: Testare ARIA Labels**
```bash
curl "http://localhost:5000/api/Accessibility/aria-labels?content=MyPlaylist&contentType=playlist"
```
Narrator va citi atributele ARIA generate pentru integrare frontend.

### 2. Inspect.exe (Windows SDK Accessibility Tool)

#### Instalare:
```powershell
# Part of Windows SDK
# Download: https://developer.microsoft.com/en-us/windows/downloads/windows-sdk/
```

#### Utilizare:
1. Lansează **Inspect.exe** din Windows SDK
2. Activează `Accessibility Insights for Windows`
3. Pornește aplicația și testează endpoints
4. **Verifică:**
   - Structural navigation (ARIA roles)
   - Accessible names și descriptions
   - Keyboard accessibility

### 3. AccChecker (Accessibility Checker)

#### Instalare:
```powershell
# Part of Windows SDK - Accessibility Tools
```

#### Testare:
```powershell
# Verifică conformitate WCAG
AccChecker.exe /process Musify.exe
```

### 4. NVDA (NonVisual Desktop Access) - Free Screen Reader

#### Instalare:
```powershell
# Download from: https://www.nvaccess.org/download/
# Sau folosind winget:
winget install NVAccess.NVDA
```

#### Testare cu NVDA:
1. Pornește NVDA (Ctrl + Alt + N)
2. Testează API endpoints
3. NVDA va citi conținutul folosind Windows SAPI
4. Verifică compatibilitatea cu TTS API

### 5. Narrator Developer Mode

#### Activare:
```powershell
Settings > Ease of Access > Narrator > Developer Mode
```

#### Verificări:
- Events logging pentru ARIA attributes
- UI Automation tree inspection
- Focus tracking

## Testare Manuală - Pas cu Pas

### Setup Inițial

```powershell
# 1. Navighează la directorul proiectului
cd d:\Facultate\internship\migrate\musify-backend

# 2. Restore dependencies
dotnet restore

# 3. Build proiectul
dotnet build

# 4. Creează migrarea pentru tabelul de accesibilitate
cd Infrastructure
dotnet ef migrations add AddAccessibilitySettings --startup-project ../Musify

# 5. Aplică migrarea
dotnet ef database update --startup-project ../Musify

# 6. Rulează aplicația
cd ../Musify
dotnet run
```

### Test Suite Complet

#### Test 1: Verificare Health Endpoint
```powershell
# Comandă PowerShell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/health" -Method GET | ConvertTo-Json -Depth 10
```

**Așteptat:** Status healthy cu lista de features

#### Test 2: Liste Voces Disponibile
```powershell
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/voices" -Method GET | ConvertTo-Json
```

**Așteptat:** Lista vocilor Windows SAPI instalate

#### Test 3: Text-to-Speech
```powershell
# Creează body JSON
$body = @{
    text = "Musify is an accessible music platform compliant with WCAG 2.1 Level AA standards"
    rate = 100
    volume = 80
    voice = "Microsoft David Desktop"
} | ConvertTo-Json

# Trimite request și salvează audio
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/text-to-speech" `
    -Method POST `
    -ContentType "application/json" `
    -Body $body `
    -OutFile "speech_output.wav"

# Redă audio
Start-Process "speech_output.wav"
```

**Cu Windows Narrator activ:** Narrator va citi textul generat

#### Test 4: Generare ARIA Labels
```powershell
# Pentru un song
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Bohemian Rhapsody&contentType=song" | ConvertTo-Json

# Pentru un playlist
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Rock Classics&contentType=playlist" | ConvertTo-Json

# Pentru un button
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/aria-labels?content=Play&contentType=button" | ConvertTo-Json
```

#### Test 5: Setări Utilizator (cu autentificare)
```powershell
# 1. Autentifică-te și obține token (ajustează credentials)
$loginBody = @{
    email = "test@example.com"
    password = "TestPass123!"
} | ConvertTo-Json

$loginResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/Auth/login" `
    -Method POST `
    -ContentType "application/json" `
    -Body $loginBody

$token = $loginResponse.token

# 2. Creează setări accesibilitate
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

Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method PUT `
    -Headers @{ Authorization = "Bearer $token" } `
    -ContentType "application/json" `
    -Body $settingsBody | ConvertTo-Json

# 3. Obține setările
Invoke-RestMethod -Uri "http://localhost:5000/api/Accessibility/settings" `
    -Method GET `
    -Headers @{ Authorization = "Bearer $token" } | ConvertTo-Json
```

## Conformitate WCAG 2.1 Level AA

### Criterii Îndeplinite:

| Criteriu WCAG | Level | Implementare |
|---------------|-------|--------------|
| 1.1.1 Non-text Content | A | ARIA labels pentru toate elementele |
| 1.3.1 Info and Relationships | A | Structură semantică cu ARIA roles |
| 1.4.3 Contrast (Minimum) | AA | High contrast mode |
| 1.4.4 Resize text | AA | Font scaling 100-200% |
| 1.4.12 Text Spacing | AA | Configurabil prin API |
| 2.1.1 Keyboard | A | Keyboard navigation only mode |
| 2.2.2 Pause, Stop, Hide | A | Reduce motion setting |
| 2.4.1 Bypass Blocks | A | ARIA landmarks |
| 2.4.4 Link Purpose | A | Descriptive ARIA labels |
| 3.1.1 Language of Page | A | Language specification în TTS |
| 4.1.2 Name, Role, Value | A | Complete ARIA attributes |
| 4.1.3 Status Messages | AA | ARIA live regions support |

## Tehnologii și Standarde

- **Framework:** ASP.NET Core 8.0
- **Limbaj:** C# 12
- **API Accesibilitate:** System.Speech.Synthesis (Windows SAPI)
- **Standarde:** WCAG 2.1 Level AA, WAI-ARIA 1.2
- **Bază de Date:** SQL Server cu Entity Framework Core
- **Arhitectură:** Clean Architecture (Domain, Application, Infrastructure, Presentation)

## Beneficii pentru Utilizatori cu Dizabilități

### 👁️ Deficiențe Vizuale
- Text-to-Speech pentru citirea conținutului
- High contrast mode
- Font scaling
- Screen reader optimization

### 🦻 Deficiențe Auditive
- Transcrieri text pentru conținut audio
- Visual feedback în locul audio

### 🧠 Deficiențe Cognitive
- Layout simplificat
- Reduce motion pentru sensibilitate la animații
- Clear ARIA labels

### ⌨️ Mobilitate Redusă
- Keyboard-only navigation
- Voice control compatibility (prin SAPI)

## Referințe și Resurse

- [WCAG 2.1 Guidelines](https://www.w3.org/WAI/WCAG21/quickref/)
- [WAI-ARIA 1.2 Specification](https://www.w3.org/TR/wai-aria-1.2/)
- [System.Speech.Synthesis Documentation](https://learn.microsoft.com/en-us/dotnet/api/system.speech.synthesis)
- [Windows Narrator Guide](https://support.microsoft.com/en-us/windows/complete-guide-to-narrator)
- [Accessibility Insights](https://accessibilityinsights.io/)

## Licență

Acest proiect demonstrativ este creat în scop educațional pentru demonstrarea implementării caracteristicilor de accesibilitate în aplicații .NET.

---

**Dezvoltat de:** Obreja David  
**Data:** Noiembrie 2025  
**Scop:** Proiect internship - Implementare API accesibilitate
