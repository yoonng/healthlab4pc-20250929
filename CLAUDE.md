# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Development Commands

This is a C# Windows Forms application targeting .NET Framework 4.8. Use Visual Studio or MSBuild to build:

```bash
# Build the solution (from root directory)
msbuild TheHealthLab4PC.sln /p:Configuration=Debug
msbuild TheHealthLab4PC.sln /p:Configuration=Release

# Restore NuGet packages if needed
nuget restore TheHealthLab4PC.sln
```

## Architecture Overview

TheHealthLab4PC is a Windows Forms application for health lab equipment interface, organized as follows:

### Core Components
- **MainForm.cs**: Primary application form managing multiple screen flows and API interactions
- **AllpleAPI.cs**: Main API client for communicating with health lab servers (both test and production environments)
- **Quantum.cs**: Hardware interface class for quantum analyzer equipment using Windows API calls

### Directory Structure
- **Pages/**: Screen-specific form classes following a numbering convention (Screen02, Screen03, Screen041-044, Screen051-052, Screen06, Screen071-0723, etc.)
- **Parser/**: Result parsing system for analyzing ZIP files containing HTML reports
  - `ResultParser.cs`: Main parser using AngleSharp for HTML processing
  - Supporting classes: `Doc.cs`, `DocField.cs`, `Result.cs`, `ResultData.cs`, etc.
- **Resources/**: Application resources and assets

### Key Dependencies
- **JasonLib.dll**: Custom library for logging and utility functions (Logger, Tools classes)
- **Newtonsoft.Json**: JSON serialization/deserialization
- **AngleSharp**: HTML parsing for result processing
- **Microsoft.Web.WebView2**: Modern web browser control
- **JTPosSeqDmDll.dll**: Hardware interface for card reader functionality

### Application Flow
1. MainForm initializes with various screen forms
2. Screen navigation follows numbered sequence (02 → 03 → 041-044 → 051-052 → 06 → 071-0723)
3. API calls handled through AllpleAPI with test/production mode switching
4. Result processing via Parser namespace for ZIP file analysis
5. Hardware integration through Quantum class and external DLLs

### Configuration
- INI-based configuration through JasonLib Tools class
- Server settings (API_HOST, TESTMODE) stored in configuration
- Test server: http://weecaretest.wingsnet.co.kr
- Production server configurable via INI settings

### Custom Controls
- **RoundedTextBox**: Custom text input control with rounded borders
- **SuppleItem/VitaminItem**: Specialized UI components for supplement/vitamin display