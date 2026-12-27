# ChatGPT Smooth
A native Windows startup animation and launcher for the ChatGPT desktop application.

![ChatGPT Smooth preview](preview.png)

## Features
- Procedural animated aurora, flowing ribbons, rings, and other styles.
- Crisp foreground logo, subtle animated background glyphs, and smooth intro/outro.
- Six visual styles and eight palettes, varied at launch.
- A short splash screen (approximately 2.9 seconds), then opens the installed ChatGPT desktop app.
- Local-only rendering; no browser cookies, credentials, network calls or analytics.

## Quick start
1. Download [ChatGPT Smooth v1.0 for Windows](https://github.com/Twilightchaser/chatgpt-smooth/releases/download/v1.0.0/ChatGPT-Smooth-v1.0-Windows.zip) and extract it. The ZIP includes compiled software and source.
2. Run **ChatGPT-Smooth.exe** for the current ChatGPT/Work app, or **Classic-Smooth.cmd** for the Classic desktop app.
3. **Preview-Smooth.cmd** plays the animation without opening ChatGPT. Click or press Space to skip.

Requires Windows and the corresponding official ChatGPT desktop app installed for the launch step. The splash preview can run without it. The executable is unsigned. This is an unofficial launcher, not a replacement for ChatGPT; the logo and names belong to their respective owners.

## Build
Run `powershell -File build.ps1`. Compiles the native C# WinForms source using the installed .NET Framework compiler. No extra SDK is necessary. Built with AI-assisted development.

## Source
The source is published for inspection and building the tool. No additional open-source license is specified for this project.
