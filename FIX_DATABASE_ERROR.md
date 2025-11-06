# Fix: Database Table Missing Error

## Problem
The error `Invalid object name 'UserAccessibilitySettings'` indicates the database table doesn't exist yet.

## Solution

You have **2 options** to fix this:

---

## Option 1: Run SQL Script Directly (RECOMMENDED - Fast)

### Step 1: Open SQL Server Management Studio (SSMS) or Azure Data Studio

### Step 2: Connect to your database
- Server: `localhost` or your SQL Server instance
- Database: `MusifyDB` (or whatever your database is named)

### Step 3: Open and execute the SQL script
1. Open the file: `d:\Facultate\internship\migrate\musify-backend\CREATE_ACCESSIBILITY_TABLE.sql`
2. Click **Execute** or press `F5`
3. You should see: "UserAccessibilitySettings table created successfully"

### Step 4: Verify
```sql
-- Run this to verify the table was created:
SELECT * FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME = 'UserAccessibilitySettings'
```

### Step 5: Refresh the Angular app
- Go back to your browser
- Refresh the accessibility settings page
- It should now work!

---

## Option 2: Use Entity Framework Migration (Requires Stopping Backend)

### Step 1: Stop the backend API
**In Visual Studio:**
- Click the red Stop button, or
- Close the console window

**Or kill the process:**
```powershell
# Find the process
Get-Process | Where-Object {$_.ProcessName -like "*Musify*"}

# Kill it (replace XXXXX with the PID from above)
Stop-Process -Id XXXXX -Force
```

### Step 2: Create and apply migration
```powershell
cd d:\Facultate\internship\migrate\musify-backend\Infrastructure

# Create migration
dotnet ef migrations add AddAccessibilitySettings --startup-project ..\Musify

# Apply migration
dotnet ef database update --startup-project ..\Musify
```

### Step 3: Restart the backend
```powershell
cd d:\Facultate\internship\migrate\musify-backend\Musify
dotnet run
```

---

## Verify the Fix

### Test 1: Check Health Endpoint
```powershell
Invoke-RestMethod -Uri "https://localhost:7149/api/Accessibility/health" | ConvertTo-Json
```
Should return status "healthy"

### Test 2: Get Settings (will return empty/defaults first time)
```powershell
# You need a valid JWT token - get it from browser localStorage after login
$token = "YOUR_JWT_TOKEN_HERE"

Invoke-RestMethod -Uri "https://localhost:7149/api/Accessibility/settings" `
  -Headers @{ Authorization = "Bearer $token" } | ConvertTo-Json
```

### Test 3: In the Angular App
1. Navigate to: `http://localhost:4200/accessibility`
2. Configure some settings
3. Click "Save Settings"
4. Should see: "Settings saved successfully"
5. Refresh the page
6. Settings should persist

---

## Quick SQL Script (Copy-Paste)

If you prefer, here's a minimal version you can copy-paste into SSMS:

```sql
USE [MusifyDB]
GO

CREATE TABLE [dbo].[UserAccessibilitySettings] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UserId] INT NOT NULL,
    [TextToSpeechEnabled] BIT NOT NULL DEFAULT 0,
    [SpeechRate] INT NOT NULL DEFAULT 100,
    [SpeechVolume] INT NOT NULL DEFAULT 80,
    [SpeechVoice] NVARCHAR(200) NOT NULL DEFAULT 'Microsoft David Desktop',
    [HighContrastMode] BIT NOT NULL DEFAULT 0,
    [ColorScheme] NVARCHAR(50) NOT NULL DEFAULT 'default',
    [FontSize] INT NOT NULL DEFAULT 100,
    [ReduceMotion] BIT NOT NULL DEFAULT 0,
    [ScreenReaderOptimized] BIT NOT NULL DEFAULT 0,
    [KeyboardNavigationOnly] BIT NOT NULL DEFAULT 0,
    [AudioDescriptionsEnabled] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedAt] DATETIME2(7) NOT NULL DEFAULT GETUTCDATE(),
    
    CONSTRAINT [FK_UserAccessibilitySettings_Users_UserId] 
        FOREIGN KEY ([UserId]) 
        REFERENCES [dbo].[Users]([Id]) 
        ON DELETE CASCADE,
    
    CONSTRAINT [UQ_UserAccessibilitySettings_UserId] 
        UNIQUE ([UserId])
);

CREATE NONCLUSTERED INDEX [IX_UserAccessibilitySettings_UserId] 
ON [dbo].[UserAccessibilitySettings] ([UserId]);
GO
```

---

## Troubleshooting

### Issue: "Cannot find database 'MusifyDB'"
**Solution:** Find your actual database name:
```sql
SELECT name FROM sys.databases
```
Update the `USE [YourDatabaseName]` line accordingly

### Issue: "Cannot find table 'Users'"
**Solution:** The Users table must exist first. Check:
```sql
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users'
```
If it doesn't exist, you need to run the main database migrations first.

### Issue: Still getting 500 error after creating table
**Solution:** Restart the backend API to reload the DbContext:
1. Stop the API (Ctrl+C or close console)
2. Run: `cd d:\Facultate\internship\migrate\musify-backend\Musify; dotnet run`

### Issue: "The table already exists"
**Solution:** Good! Just refresh your Angular app and it should work now.

---

## Expected Behavior After Fix

✅ No more 500 errors  
✅ Settings page loads without errors  
✅ Can save settings successfully  
✅ Settings persist after refresh  
✅ Backend API responds correctly  

---

## Still Having Issues?

Check the browser console:
```
F12 → Console tab
Look for any red errors
```

Check backend logs:
```
Look at the terminal where 'dotnet run' is running
Look for any SQL errors or exceptions
```

Test the endpoint directly:
```powershell
# Health check (no auth needed)
Invoke-RestMethod -Uri "https://localhost:7149/api/Accessibility/health"

# Should return:
# {
#   "status": "healthy",
#   "service": "Musify Accessibility API",
#   ...
# }
```

---

**Once the table is created, everything should work perfectly!** 🎉
