# Provisio 📈
**Personal Algorithmic Trading & Portfolio Management Engine**

Provisio is a distributed microservices application designed to automate long-term investment analysis. It uses technical indicators (RSI, SMA) to generate Buy/Hold/Sell signals for a personal brokerage account.

Built on **.NET 10 (Preview)** using **.NET Aspire** for orchestration.

---

## 🏗 Architecture

The solution follows a clean 3-tier microservices architecture:

* **Provisio.AppHost:** The .NET Aspire orchestrator that ties everything together.
* **Provisio.WebAPI ("The Brain"):**
    * Connects to Market Data sources.
    * Calculates indicators using `Skender.Stock.Indicators`.
    * Manages the PostgreSQL database via Entity Framework Core.
    * Exposes endpoints via Scalar UI.
* **Provisio.WebUI ("The Face"):**
    * A **Blazor Server** application.
    * Consumes the API to render a real-time signal dashboard.
* **Database:**
    * **PostgreSQL** running in a Docker container.

---

## 🛠 Hardware & Setup Context
**Development Environment:** Windows 11 ARM64 VM (Parallels) on Apple Silicon Mac (M4).

Because nested virtualization is not supported, this project uses a **Bridge Architecture**:
1.  **Docker Host:** Runs natively on macOS.
2.  **Visual Studio:** Runs inside the Windows VM.
3.  **The Bridge:** `socat` (Mac) + `netsh` (Windows) allows the VM to talk to the Mac's Docker engine.

## 🚀 The "Restart Protocol" (How to Run)

Since the database is hosted manually to bypass Aspire's container check on this specific hardware, follow this sequence after a reboot:

### 1. Mac Side (The Host)
1.  Ensure **Docker Desktop** is running.
2.  Ensure the **`socat` bridge** is running (Automatic via Launch Agent, or check with `lsof -i :2375`).
3.  Start the Database Container:
    ```bash
    docker start postgres-manual
    ```
    *(If the container is missing, see "Disaster Recovery" below).*

### 2. Windows Side (The VM)
1.  Open **Visual Studio 2026**.
2.  Set **`Provisio.AppHost`** as the Startup Project.
3.  Press **F5**.

---

## 🧪 Testing & Usage

### The Dashboard
* **URL:** `https://localhost:xxxx` (Check Aspire Dashboard for the 'webui' link)
* **Action:** Enter a ticker (e.g., `MSFT`, `AAPL`) and click **Analyze**.
* **Logic:**
    * **Buy:** RSI < 40 AND Price > SMA 200.
    * **Sell:** RSI > 70.
    * **Hold:** Neutral conditions.

### The API (Scalar UI)
* **URL:** `https://localhost:xxxx/scalar/v1` (Check Aspire Dashboard for the 'webapi' link)
* **Endpoints:**
    * `POST /Analysis/analyze/{ticker}`: Triggers calculation.
    * `GET /Analysis/history`: Returns raw JSON of past signals.

## ⚠️ Disaster Recovery (Nuclear Reset)

If the database schema gets out of sync or corrupted, run these commands to wipe and reset the infrastructure.

**1. Mac Terminal (Destroy DB):**
```bash
docker rm -f postgres-manual