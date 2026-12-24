# Snip Recorder: Free Screen Recorder and Snipping Tool for Windows

Snip Recorder is a lightweight screen recorder and screenshot tool for Windows, built with C#, .NET 10 and WinUI 3. Select any area of your screen, record it as an MP4 with system sound and microphone, trim it on a video editor timeline, and save it.

## Features

- **Region screen recording** to MP4 (H.264) at 30 or 60 fps
- **Screenshot snipping** that copies to the clipboard and saves as PNG
- **Visible selection border**, both while selecting and while recording
- **Quality presets:** Standard (6 Mbps), High (14 Mbps) and Ultra (28 Mbps)
- **Video trimmer** with thumbnail timeline, drag handles and playhead
- **System audio and microphone** recording, switchable while you record
- **Custom global keyboard shortcut** (default `Ctrl+Alt+S`)
- **Default save folder**, or choose a location each time
- **Eight color themes** with a dark interface

## Requirements

- Windows 10 version 2004 or later, or Windows 11 (x64)
- Visual Studio 2026 with the **.NET desktop** and **WinUI application development** workloads
- Microsoft Visual C++ Redistributable (x64)

## Build and run

```bash
git clone https://github.com/InterCentury/Snip-Recorder.git
```

Then double-click `build.cmd`, or open `SnipRecorder.slnx` in Visual Studio, choose **x64** and press **F5**. NuGet packages restore automatically.

To show your own logo, put `logo.png` beside `SnipRecorder.csproj`.

## How to record your screen

1. Click **New snip** or press `Ctrl+Alt+S`.
2. Pick **Screenshot** or **Video**, then drag over the area you want.
3. For video, click **Start**. Click **Stop** or press the shortcut to finish.
4. Drag the timeline handles to trim the clip.
5. Click **Save**, or **Save as** to pick another location.

Minimize the window to keep the shortcut active.

## FAQ

**Can it record only part of the screen?**
Yes. Drag to select any region, or click **Full screen**.

**Does the recording border appear in the video?**
No. The border and the app window are excluded from capture.

**How do I change the screenshot shortcut?**
Open the **More** tab, then under **Shortcut** click **Change** and press a new key combination. Letters and numbers need Ctrl, Alt or Win.

**Does it support multiple monitors?**
It currently records the primary monitor only.

## Built with

[WinUI 3](https://learn.microsoft.com/windows/apps/winui/winui3/) and [ScreenRecorderLib](https://github.com/sskodje/ScreenRecorderLib).
