# Agent Web Intelligence (Full-Stack)

Technical documentation for the full-stack implementation of the Agentic Mesh.

## 🏗️ Technical Stack
- **Backend**: .NET 8 / ASP.NET Core Web API
- **AI Core**: Semantic Kernel 1.32+
- **Frontend**: Vite / JavaScript (ES6+)
- **Styling**: Vanilla CSS (Glassmorphism / Neon Aesthetics)

## 📡 Advanced Features Deep-Dive

### 1. Multi-Provider Architecture
The system utilizes a dynamic `builder` pattern in `Program.cs` to initialize model connectors based on the `AIProvider` setting.
- **Azure OpenAI**: Native Semantic Kernel connector.
- **Google Gemini**: Using `Microsoft.SemanticKernel.Connectors.Google`.
- **OpenRouter**: Configured via the OpenAI protocol for access to Llama 3, Claude 3, etc.

### 2. Self-Correction (Reflexion)
The `SelfCorrectionService.cs` implements a post-processing loop. After the primary agent generates a response, a second "Critic" kernel pass evaluates the output for accuracy and tone, correcting it before delivery to the UI.

### 3. Voice Interaction
The UI leverages the browser's native **Web Speech API**:
- **Microphone Icon**: Triggers SpeechRecognition for hands-free input.
- **Volume Icon**: Toggles SpeechSynthesis for automated audio responses (TTS).

### 4. Interactive Previews
The "Preview" tab in the UI automatically extracts HTML code blocks from agent responses using Regex and renders them in a sandboxed `<iframe>`, enabling immediate visualization of generated web components.

## ⚙️ Configuration
Update `web-agent/AgentApi/appsettings.json`:
```json
{
  "AIProvider": "AzureOpenAI", // Or "Gemini", "OpenRouter"
  "AzureOpenAI": {
    "Endpoint": "...",
    "DeploymentName": "...",
    "ApiKey": "..."
  },
  "Gemini": {
    "ApiKey": "..."
  },
  "OpenRouter": {
    "ApiKey": "...",
    "ModelId": "..."
  }
}
```

## 🧪 Running Locally
1. **API**: `dotnet run` in `AgentApi/`
2. **Client**: `npm run dev` in `client/`

---
*Note: Ensure the API_URL in `main.js` matches your backend port (default: 5266).*
