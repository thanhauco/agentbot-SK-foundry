# Semantic Kernel Agent Web Intelligence

A full-stack implementation of the Agent bot with a premium web UI.

## Components

1.  **AgentApi (Backend)**: ASP.NET Core Web API 8.0 orchestrating Semantic Kernel agents and plugins.
2.  **Client (Frontend)**: Vite-powered vanilla JS application with a high-fidelity glassmorphism design.

## How to Run

### 1. Start the Backend (API)
1.  Navigate to `web-agent/AgentApi`.
2.  Open `appsettings.json` and choose your provider by setting `"AIProvider"` to `"AzureOpenAI"`, `"Gemini"`, or `"OpenRouter"`.
3.  Fill in the credentials for your chosen provider.
4.  Run the server:
    ```bash
    dotnet run
    ```
    *The API will start on http://localhost:5266*

### 2. Start the Frontend (UI)
1.  Navigate to `web-agent/client`.
2.  Install dependencies:
    ```bash
    npm install
    ```
3.  Run the development server:
    ```bash
    npm run dev
    ```
4.  Open the provided URL (usually http://localhost:5173).

## Features

- **Rich Chat UI**: Modern aesthetics with animations and dark mode.
- **Persistent Context**: Conversation history is saved in `chat_history.json` on the server.
- **Multi-Agent Mode**: Type `/research [topic]` to trigger the collaborative Researcher/Reviewer workflow.
- **Tool Access**: The agent has access to Time, Weather, Calculator, File, and Task Planning plugins.

## Project Structure

```
web-agent/
├── AgentApi/             # ASP.NET Core Project
│   ├── Controllers/      # API Endpoints
│   ├── Plugins/          # Semantic Kernel Tools
│   └── Program.cs        # Kernel & API Configuration
└── client/               # Vite Frontend
    ├── index.html        # UI Structure
    ├── style.css         # Premium Styles
    └── main.js           # Frontend Logic
```
