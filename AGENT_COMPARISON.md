# AI Agent Ecosystem Comparison (2025-2026)

As of late 2025, the Microsoft AI ecosystem has converged into a unified strategy. Below is a summary and comparison of the three primary frameworks: **Semantic Kernel**, **AutoGen**, and the **Microsoft Agent Framework (MAF)**.

---

## 1. Summary of Frameworks

### **Semantic Kernel (SK)**
*   **Role**: The industrial orchestration engine.
*   **Focus**: Integrating LLMs with existing business logic (Plugins), memory, and data.
*   **Status**: The core substrate of MAF.

### **AutoGen**
*   **Role**: The conversational collaboration engine.
*   **Focus**: Multi-agent dialogue and emergent problem solving.
*   **Status**: Converged into MAF as "Orchestration Patterns."

### **Microsoft Agent Framework (MAF)**
*   **Role**: The Unified Platform.
*   **Focus**: Durable, graph-based agentic workflows with native state management and **Model Context Protocol (MCP)** support.
*   **Status**: Recommended path for Enterprise production.

---

## 2. Advanced Patterns Implemented in this App

### **🔄 Reflexion (Self-Correction)**
This app implements the **Reflexion pattern**, a core concept in MAF. A primary agent proposes a solution, while a secondary "Critic" agent (service) validates the output against constraints.
- **Benefit**: Significantly reduces hallucinations and improves tone consistency.

### **🕸️ Agentic Mesh (The unified Toolset)**
Unlike early AutoGen which often struggled with shared tools, this implementation uses a **Unified Kernel Mesh**. All plugins are defined once and injected into both single-agent chats and multi-agent group workflows.

### **📊 Graph-based Workflows**
The `WorkflowController` simulates the MAF **Graph Engine**, where tasks are passed between nodes (Reporter -> Architect -> Developer) with clear state transitions.

---

## 3. Comparative Matrix

| Feature | Semantic Kernel | AutoGen | MAF (Unified) |
| :--- | :--- | :--- | :--- |
| **Paradigm** | Task/Plugin focus | Conversational focus | Workflow/Graph focus |
| **State** | Ephemeral/Manual | Message History | Durable/Dapr-backed |
| **Logic** | Code-first | Conversation-first | Event-driven |
| **Enterprise** | High (GA) | Experimental | Highest (Converged) |

---

## 4. Conclusion
By using **Semantic Kernel** as our base today, we ensure the project is **future-proofed** for full MAF migration, as SK's plugin and agent models are the direct ancestors of the unified framework's components.

*Last Updated: Dec 31, 2025*
