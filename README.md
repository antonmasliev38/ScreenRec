# ScreenRecorder

A comprehensive, feature-rich screen recording application for Windows that empowers users to capture, edit, and share high-quality screen recordings, screenshots, and multimedia content with professional-grade capabilities.

## Overview

ScreenRecorder is a powerful desktop application built with WPF (.NET Framework) that provides an intuitive interface for capturing screen activity, audio, webcam feeds, and interactive elements. Whether you're creating tutorials, documenting software workflows, recording gameplay, or producing professional presentations, ScreenRecorder offers the tools and flexibility you need to create polished content.

## Key Features

### 📸 Screenshot Capabilities
- **Instant Screenshots**: Capture full screen, specific windows, or custom regions with a single click
- **Multiple Formats**: Save screenshots in various image formats (PNG, JPG, etc.)
- **Clipboard Integration**: Automatically copy screenshots to clipboard for quick sharing
- **Image Editor**: Built-in editor for annotating and enhancing captured images
- **Upload Support**: Direct upload to image hosting services like Imgur

### 🎬 Video Recording
- **Multiple Formats**: Record in AVI, GIF, or MP4 formats to suit your needs
- **Flexible Capture Modes**: 
  - Full screen recording
  - Window-specific recording
  - Custom region selection
  - Multi-monitor support
- **Frame Rate Control**: Adjustable frame rates for optimal quality and file size balance
- **Video Quality Settings**: Fine-tune encoding parameters for your specific requirements
- **FFmpeg Integration**: Leverages FFmpeg for advanced video encoding and processing

### 🎙️ Audio Recording
- **Dual Audio Sources**: Simultaneously record from microphone and system audio (speaker output)
- **Audio Mixing**: Blend microphone input with system audio in real-time
- **Multiple Audio Devices**: Support for various audio input/output devices
- **Quality Control**: Configurable audio bitrate and format settings
- **Audio-Only Mode**: Record audio independently without video

### 🖱️ Interactive Elements
- **Mouse Cursor Capture**: Optionally include or exclude mouse cursor in recordings
- **Click Indicators**: Visual indicators for mouse clicks during recording
- **Keystroke Display**: Show keyboard input on screen (useful for tutorials)
- **Customizable Overlays**: Configure appearance, colors, and positioning of interactive elements

### 📹 Webcam Integration
- **Webcam Overlay**: Include webcam feed as an overlay on your screen recordings
- **Positioning Control**: Adjust webcam position and size within the recording
- **Multiple Webcam Support**: Choose from available webcam devices

### ⌨️ Hotkeys & Automation
- **Configurable Hotkeys**: Set custom keyboard shortcuts for quick access to recording functions
- **Global Hotkeys**: Use hotkeys even when the application is minimized
- **Command-Line Interface**: Automate recordings via command-line (Beta feature)
- **Scheduled Recording**: Set delays and recording durations programmatically

### 🌍 Internationalization
- **Multi-Language Support**: Interface available in multiple languages
- **Localized Experience**: Full translation of menus, dialogs, and settings

### 🎨 User Interface
- **Modern WPF Design**: Clean, intuitive user interface built with ModernUI
- **Dark Theme Support**: Eye-friendly dark mode option
- **Customizable Appearance**: Adjust accent colors and visual preferences
- **System Tray Integration**: Minimize to system tray for unobtrusive operation

### 📤 Sharing & Export
- **Recent Files**: Quick access to recently recorded files
- **File Naming**: Customizable file naming patterns with timestamps
- **Output Management**: Organize and manage your recordings efficiently
- **Upload Integration**: Direct upload to various platforms (Imgur, YouTube, etc.)

## System Requirements

### Minimum Requirements
- **Operating System**: Windows 7 or later
- **.NET Framework**: Version 4.7.2 or higher
- **RAM**: 2 GB minimum (4 GB recommended)
- **Storage**: 100 MB for application installation
- **Additional**: FFmpeg (can be downloaded automatically or installed separately)

### Recommended Requirements
- **Operating System**: Windows 10 or later
- **RAM**: 8 GB or more for high-quality recordings
- **Storage**: SSD with sufficient space for video files
- **Graphics**: Hardware acceleration support for better performance

## Building from Source

### Prerequisites

Before building ScreenRecorder, ensure you have the following installed:

- **.NET Framework 4.7.2** or higher
- **Visual Studio 2019** or later (Community, Professional, or Enterprise edition)
  - Alternatively, you can use **MSBuild tools** for command-line builds
- **NuGet Package Manager** (included with Visual Studio)

### Build Instructions

#### Method 1: Using Visual Studio (Recommended for Development)

1. **Clone or Download** the repository to your local machine

2. **Open the Solution**:
   - Launch Visual Studio
   - Navigate to `File → Open → Project/Solution`
   - Select `src/ScreenRecorder.sln`

3. **Restore NuGet Packages**:
   - Right-click on the solution in Solution Explorer
   - Select `Restore NuGet Packages`
   - Wait for all packages to download and restore

4. **Build the Solution**:
   - Go to `Build → Build Solution` (or press `Ctrl+Shift+B`)
   - Alternatively, use `Build → Rebuild Solution` for a clean build

5. **Locate Output Files**:
   - Main application: `src/ScreenRecorder/bin/Release/ScreenRecorder.exe`
   - Console application: `src/ScreenRecorder.Console/bin/Release/ScreenRecorder.Console.exe`

#### Method 2: Using MSBuild (Command Line)

This method is ideal for automated builds, CI/CD pipelines, or when you prefer command-line tools.

1. **Open PowerShell or Command Prompt** and navigate to the source directory:
   ```powershell
   cd src
   ```

2. **Restore Packages and Build (Release Configuration)**:
   ```powershell
   msbuild ScreenRecorder.sln /t:Restore,Build /p:Configuration=Release
   ```

3. **For Debug Build** (includes debugging symbols and additional logging):
   ```powershell
   msbuild ScreenRecorder.sln /t:Restore,Build /p:Configuration=Debug
   ```

4. **Clean Build** (removes previous build artifacts before building):
   ```powershell
   msbuild ScreenRecorder.sln /t:Clean,Build /p:Configuration=Release
   ```

### Build Output Locations

After a successful build, you can find the compiled applications at:

- **Main Application (GUI)**:
  - Release: `src/ScreenRecorder/bin/Release/`
  - Debug: `src/ScreenRecorder/bin/Debug/`

- **Console Application**:
  - Release: `src/ScreenRecorder.Console/bin/Release/`
  - Debug: `src/ScreenRecorder.Console/bin/Debug/`

### Project Structure

The solution consists of multiple projects organized by functionality:

- **ScreenRecorder**: Main WPF application with user interface
- **ScreenRecorder.Console**: Command-line interface for automation
- **ScreenRecorder.Base**: Core interfaces and base classes
- **ScreenRecorder.Core**: Core business logic and view models
- **ScreenRecorder.FFmpeg**: FFmpeg integration and video processing
- **ScreenRecorder.Audio**: Audio capture and processing
- **ScreenRecorder.Hotkeys**: Global hotkey management
- **ScreenRecorder.Loc**: Localization and language support
- **ScreenRecorder.Windows**: Windows-specific implementations
- **Screna**: Screen capture library

### Troubleshooting Build Issues

- **NuGet Package Restore Fails**: Ensure you have an active internet connection and NuGet package sources are configured correctly
- **Missing References**: Try cleaning the solution (`Build → Clean Solution`) and rebuilding
- **Framework Version Errors**: Verify that .NET Framework 4.7.2 or higher is installed on your system
- **MSBuild Not Found**: Ensure Visual Studio Build Tools or full Visual Studio is installed, or add MSBuild to your system PATH

## Usage

### Getting Started

1. **Launch the Application**: Run `ScreenRecorder.exe` from the build output directory
2. **Configure Settings**: Access settings to configure audio devices, video quality, hotkeys, and preferences
3. **Select Capture Mode**: Choose between screenshot, video recording, or audio-only modes
4. **Start Recording**: Use the record button or configured hotkey to begin capturing
5. **Stop and Save**: Stop recording and save your file with a custom name

### Command-Line Usage (Beta)

The console application provides programmatic control over recordings:

```powershell
# Start a recording with specific options
ScreenRecorder.Console.exe start --output "recording.mp4" --framerate 30 --mic 0 --speaker 0

# Record for a specific duration
ScreenRecorder.Console.exe start --length 60 --output "60sec.mp4"

# Include mouse clicks and keystrokes
ScreenRecorder.Console.exe start --clicks --keys --output "tutorial.mp4"
```

## Contributing

Contributions are welcome! Whether you're fixing bugs, adding features, improving documentation, or translating the interface, your contributions help make ScreenRecorder better for everyone.

## License

Please refer to the [LICENSE.md](LICENSE.md) file for detailed licensing information.

## Acknowledgments

ScreenRecorder utilizes several excellent open-source libraries and tools, including:
- FFmpeg for video encoding
- NAudio for audio processing
- ModernUI.WPF for the user interface
- Various other community-contributed packages

---

**Note**: This application is actively maintained and developed. For the latest features, bug fixes, and updates, please ensure you're using the most recent version from the repository.
