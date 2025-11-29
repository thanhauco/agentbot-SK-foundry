# AI Agent Ecosystem Comparison (Dec 2025)

As of late 2025, the Microsoft AI ecosystem has converged into a unified strategy. Below is a summary and comparison of the three primary frameworks: **Semantic Kernel**, **AutoGen**, and the newly released **Microsoft Agent Framework (MAF)**.

## 1. Summary of Frameworks

### **Semantic Kernel (SK)**
*   **Role**: The industrial orchestration SDK.
*   **Focus**: Integrating Large Language Models (LLMs) with existing code (Plugins), memory, and data.
*   **Strength**: Type safety, structured workflows, and deep integration with the .NET dependency injection system.
*   **Status**: Stable (GA). Moving towards being the core orchestration engine within the broader Microsoft Agent Framework.

### **AutoGen**
*   **Role**: The multi-agent experimentation framework.
*   **Focus**: Conversations between multiple specialized agents to solve complex problems.
*   **Strength**: Dynamic orchestration, code execution sandboxes, and complex collaborative patterns (e.g., Joint Task Force, Hierarchical Teams).
*   **Status**: Converging into MAF. The "AutoGen" style of multi-agent conversation is now a core pattern in the unified framework.

### **Microsoft Agent Framework (MAF)**
*   **Role**: The **Unified Successor** (Converged Platform).
*   **Focus**: Enterprise-grade agentic development from prototype to production.
*   **Strength**: Combines SK's structure with AutoGen's collaboration. Introduces **Agent-to-Agent (A2A)** protocols and **Model Context Protocol (MCP)** support.
*   **Status**: Public Preview (Dec 2025). This is the recommended path for new enterprise projects.

---

## 2. Feature Comparison Matrix

| Feature | Semantic Kernel | AutoGen | Microsoft Agent Framework |
| :--- | :--- | :--- | :--- |
| **Primary Goal** | Orchestration & Tools | Multi-Agent Collaboration | Unified Agent Platform |
| **Agent Paradigm** | Single Agent / Planner | Conversational Groups | Graph-based Workflows |
| **State Management** | Memory & Chat History | Orchestrator-driven | Durable State / Checkpoints |
| **Tool Calling** | Function Calling (Plugins) | JSON/Code Execution | Native MCP Support |
| **Enterprise Readiness** | High (GA) | Experimental / Research | Very High (SLA/Compliance) |
| **Language Support** | C#, Python, Java | Python (Primary), C# (.NET) | C#, Python, Java (Unified) |

---

## 3. Which one should you use?

1.  **Use Semantic Kernel if...** you are building a structured application where AI acts as a "smart assistant" calling specific business logic or APIs with high reliability.
2.  **Use AutoGen if...** you are researching complex multi-agent emerging behaviors or need highly dynamic agent teams that write and run their own code.
3.  **Use Microsoft Agent Framework if...** you are starting a new production project and want a unified foundation that scales from a simple chatbot to a complex, multi-agent enterprise ecosystem with long-running state.

---

## 4. The Path to Convergence
Microsoft has explicitly stated that **MAF incorporates the best of both worlds**. 
- The **Plugins and Planners** from SK are now the "Tools and Workflows" of MAF.
- The **Group Chat and Specialist Agents** from AutoGen are now the "Orchestration Patterns" of MAF.

*Document updated: December 31, 2025*

---

## 5. Unified Implementation in this App

This application is designed to be **Model-Agnostic**. You can switch between providers in `appsettings.json` by changing the `AIProvider` key:

-   `"AIProvider": "AzureOpenAI"`
-   `"AIProvider": "Gemini"` (using `Microsoft.SemanticKernel.Connectors.Google`)
-   `"AIProvider": "OpenRouter"` (configured via the OpenAI connector)

All plugins (Time, Weather, Calculator, etc.) are cross-compatible regardless of the chosen model, thanks to Semantic Kernel's abstraction layer.
