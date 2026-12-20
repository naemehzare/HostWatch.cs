# 🖥️ HostWatch — Real-Time System Anomaly Monitor

A lightweight Windows desktop application (C# / WinForms) that monitors system metrics in real time and detects anomalies using an adaptive statistical model.

## ✨ Features

- 📊 **Live monitoring** of 5 system metrics:
  - CPU usage (%)
  - RAM usage (%)
  - Disk usage (%)
  - Network receive (KiB/s)
  - Network send (KiB/s)
- 🧠 **Adaptive anomaly detection** using a robust median/MAD-based distance model (no external ML libraries)
- 🎯 **Per-metric bands** (±15% around the learned baseline) with anomaly events
- 💾 **Model persistence** (SHA-256 verified binary file) — the model survives restarts
- 📝 **CSV session logging** for offline analysis
- 🌐 **Persian (RTL) UI** with live plot, metric tiles, and event journal
- ⚡ **Zero dependencies** — builds with the built-in .NET Framework C# compiler (`csc.exe`)

## 🧠 How the Detection Works

1. Every 5 seconds, 5 raw metrics are sampled.
2. A 15-dimensional feature vector is built from:
   - Current values (5)
   - Differences from the previous sample (5)
   - Differences from the trailing 6-sample average (5)
3. The first 1440 samples (≈2 hours) are used for training:
   - **Center**: median of the first 75% of samples
   - **Scale**: `max(floor, 1.4826 × MAD)` per axis (robust z-score)
   - **Limit**: 95th percentile of the distance on the remaining 25%
4. After training, each new sample gets a distance score:
   - Score > Limit → **pending** (1–2 consecutive)
   - Score > Limit for 3+ consecutive samples → **anomaly**
   - Otherwise → **normal**
5. Independently, each metric has a ±15% band around its learned baseline; crossing the band triggers a per-metric event.

## 📋 Prerequisites

- Windows 7 or later
- .NET Framework 4.0+ (built into Windows)
- PowerShell (for `build.ps1`)

## 🚀 Build & Run

### Build

```powershell
.\build.ps1
```

This uses the built-in `csc.exe` to compile `HostWatch.exe` — no Visual Studio or .NET SDK required.

### Run

```powershell
.\HostWatch.exe
```

> On first run, the model trains for ~2 hours (1440 samples × 5s). You can keep using your PC normally. The trained model is saved to `%LOCALAPPDATA%\HostWatch\model-v2.bin` and reused on next runs.

## 🗂️ Project Structure

| File | Purpose |
|------|---------|
| `HostWatch.cs` | Main WinForms UI, sampling loop, event handling |
| `Detector.cs` | Anomaly detection model (training, scoring, save/restore) |
| `MetricTile.cs` | Custom-drawn metric card with sparkline |
| `MetricBand.cs` | ±15% band logic for per-metric events |
| `build.ps1` | Build script using `csc.exe` |

## 📁 Data & Logs

- **Model**: `%LOCALAPPDATA%\HostWatch\model-v2.bin`
- **Session logs**: `%LOCALAPPDATA%\HostWatch\sessions\*.csv`

CSV columns: `timestamp, phase, cpu_pct, ram_pct, disk_pct, rx_Bps, tx_Bps, score, threshold, status, band_entries`

## ⚠️ Notes

- The first ~2 hours are a **training phase**; anomaly detection starts after that.
- Network metrics are log-transformed (`ln(1 + bytes/s)`) to handle heavy tails.
- The model is validated with SHA-256 on load; a corrupted file is rejected and retraining starts.
- The UI is in Persian (RTL).

## 📄 License

MIT
