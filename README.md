# 🤖 Agentic Mesh v2.0
### Semantic Kernel + AI Agent Service + Full-Stack Web Interface

An enterprise-grade AI Agent implementation showcasing the pinnacle of **Semantic Kernel** orchestration and multi-agent collaboration, as envisioned in the **Microsoft Agent Framework (MAF)**.

---

## 🌟 Executive Summary
This project demonstrates a unified AI architecture that abstracts Large Language Model (LLM) providers (Azure OpenAI, Gemini, OpenRouter) and exposes advanced agentic capabilities through a high-fidelity, interactive glassmorphism Web UI.

## 🚀 Key Features
### � Advanced Orchestration
- **Collaboration Hub**: A specialized panel for multi-agent "Design Sprints" using **System Architect**, **UI Designer**, and **Product Owner** agents.
- **Reflexion Pattern**: Integrated **Self-Correction Service** that reviews and improves agent responses in real-time.
- **Multi-Provider Mesh**: Seamlessly switch between **Azure OpenAI**, **Google Gemini**, and **OpenRouter**.
- **Agentic Workflows**: Simulated **MAF Graph Engine** supporting collaborative workflows (Researcher -> Analyst -> Reviewer).

### 🔧 High-Utility Plugin Mesh
- **🌐 Web Discovery**: Real-time information retrieval (Search/News).
- **🐙 DevOps Automation**: GitHub integration for PRs and Repo management.
- **📂 Secure Sandbox**: Restricted file system access for local automation.
- **📋 Goal Decomposition**: Advanced Task Planner for multi-step reasoning.
- **🧮 Compute**: High-precision calculation and unit conversions.

### 🍱 Premium User Experience
- **🎭 Glassmorphism UI**: High-fidelity dark mode with dynamic "orb" aesthetics.
- **🎙️ Voice Interface**: Native **Speech-to-Text (STT)** and **Text-to-Speech (TTS)** integration.
- **👁️ Thought Panels**: Live visualization of the agent's internal "Inner Monologue."
- **🖼️ Code Preview**: Real-time rendering of generated HTML/CSS artifacts.

---

## 📂 Project Architecture
```text
.
├── web-agent/
│   ├── AgentApi/         # ASP.NET Core 8.0 Backend
│   │   ├── Controllers/  # Chat & Workflow Endpoints
│   │   ├── Plugins/      # SK Function Plugins (C#)
│   │   └── Program.cs    # Kernel & Mesh Configuration
│   └── client/           # Vite + Vanilla JS Frontend
│       ├── index.html    # UI Structure (Glassmorphism)
│       └── main.js       # Voice, Chat & Preview Logic
├── AGENT_COMPARISON.md   # SK vs AutoGen vs MAF Analysis
├── AgentBot.csproj       # Legacy Console Foundation
└── README.md             # Project Homepage
```

---

## 🛠️ Quick Start

### 1. Setup Backend
```bash
cd web-agent/AgentApi
# Update appsettings.json with your AIProvider and Keys
dotnet run
```

### 2. Launch UI
```bash
cd web-agent/client
npm install
npm run dev
```

## 📖 In-Depth Analysis
Read the **[Agent Ecosystem Comparison](./AGENT_COMPARISON.md)** for a deep dive into why this project uses a unified Semantic Kernel approach as the foundation for the Microsoft Agent Framework convergence.

---
**Developed by Thanh Vu**  
*Building the future of Autonomous Agentic Systems.*
