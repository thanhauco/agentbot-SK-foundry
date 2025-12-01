const chatMessages = document.getElementById('chat-messages');
const chatInput = document.getElementById('chat-input');
const sendBtn = document.getElementById('send-btn');
const clearBtn = document.getElementById('clear-btn');

const API_URL = 'http://localhost:5266/api/chat'; // Assuming default ASP.NET port

function appendMessage(role, content, tools = []) {
    const msgDiv = document.createElement('div');
    msgDiv.className = `message ${role}`;

    if (role === 'bot') {
        const thoughtDiv = document.createElement('div');
        thoughtDiv.className = 'thought-process';
        thoughtDiv.style.display = 'block';
        thoughtDiv.textContent = `[Thought]: Analyzing intent... Using ${tools.length > 0 ? tools.join(', ') : 'Direct Response'}.`;
        msgDiv.appendChild(thoughtDiv);
    }

    const textSpan = document.createElement('span');
    textSpan.textContent = content;
    msgDiv.appendChild(textSpan);

    if (tools.length > 0) {
        const toolContainer = document.createElement('div');
        toolContainer.style.display = 'flex';
        toolContainer.style.gap = '0.5rem';
        toolContainer.style.marginTop = '0.5rem';
        tools.forEach(tool => {
            const badge = document.createElement('div');
            badge.className = 'tool-badge active';
            badge.innerHTML = `🛠️ ${tool}`;
            toolContainer.appendChild(badge);
        });
        msgDiv.appendChild(toolContainer);
    }

    chatMessages.appendChild(msgDiv);
    chatMessages.scrollTop = chatMessages.scrollHeight;
}

const navBtns = document.querySelectorAll('.nav-btn');
const chatPanel = document.getElementById('chat-messages');
const previewPanel = document.getElementById('preview-panel');
const pluginsPanel = document.getElementById('plugins-panel');
const collabPanel = document.getElementById('collaboration-panel');
const previewFrame = document.getElementById('preview-frame');

navBtns.forEach(btn => {
    btn.addEventListener('click', () => {
        navBtns.forEach(b => b.classList.remove('active'));
        btn.classList.add('active');

        const view = btn.getAttribute('data-view');
        chatPanel.style.display = view === 'chat' ? 'flex' : 'none';
        previewPanel.style.display = view === 'preview' ? 'flex' : 'none';
        pluginsPanel.style.display = view === 'plugins' ? 'flex' : 'none';
        collabPanel.style.display = view === 'collaborate' ? 'flex' : 'none';
    });
});

const collabGoalInput = document.getElementById('collab-goal');
const startSprintBtn = document.getElementById('start-sprint-btn');
const collabLog = document.getElementById('collab-log');

async function startSprint() {
    const goal = collabGoalInput.value.trim();
    if (!goal) return;

    collabLog.innerHTML = '<div class="message bot"><div class="thought-process" style="display:block">Launching Design Sprint swarm...</div><span>Orchestrating agents...</span></div>';
    startSprintBtn.disabled = true;

    try {
        const response = await fetch('http://localhost:5266/api/collaboration/sprint', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ goal })
        });

        const data = await response.json();
        collabLog.innerHTML = ''; // Clear

        data.transcript.forEach(step => {
            const entry = document.createElement('div');
            entry.className = 'message bot';
            entry.style.maxWidth = '100%';
            entry.innerHTML = `<div class="thought-process" style="display:block">${step.agentName} Step</div><span>${step.message}</span>`;
            collabLog.appendChild(entry);
        });

        const final = document.createElement('div');
        final.className = 'message bot';
        final.style.border = '1px dashed var(--primary)';
        final.innerHTML = `🌟 <strong>Result:</strong> ${data.finalOutput}`;
        collabLog.appendChild(final);

    } catch (e) {
        collabLog.innerHTML = `<div class="message bot">Error syncing with the collaboration mesh: ${e.message}</div>`;
    } finally {
        startSprintBtn.disabled = false;
    }
}

startSprintBtn.addEventListener('click', startSprint);
collabGoalInput.addEventListener('keypress', (e) => { if (e.key === 'Enter') startSprint(); });

function extractAndPreviewCode(text) {
    const htmlMatch = text.match(/```html([\s\S]*?)```/);
    if (htmlMatch) {
        const code = htmlMatch[1];
        previewFrame.srcdoc = code;

        // Auto-switch to preview if code found
        document.querySelector('[data-view="preview"]').click();
    }
}

const micBtn = document.getElementById('mic-btn');
const voiceBtn = document.getElementById('voice-btn');
let ttsEnabled = false;

// SPEECH TO TEXT
const SpeechRecognition = window.SpeechRecognition || window.webkitSpeechRecognition;
if (SpeechRecognition) {
    const recognition = new SpeechRecognition();
    recognition.continuous = false;
    recognition.lang = 'en-US';

    micBtn.addEventListener('click', () => {
        micBtn.style.color = '#ff0000';
        recognition.start();
    });

    recognition.onresult = (event) => {
        const transcript = event.results[0][0].transcript;
        chatInput.value = transcript;
        micBtn.style.color = 'var(--text-muted)';
        sendMessage();
    };

    recognition.onend = () => {
        micBtn.style.color = 'var(--text-muted)';
    };
}

// TEXT TO SPEECH
voiceBtn.addEventListener('click', () => {
    ttsEnabled = !ttsEnabled;
    voiceBtn.style.color = ttsEnabled ? 'var(--primary)' : 'var(--text-muted)';
});

function speak(text) {
    if (!ttsEnabled) return;
    const utterance = new SpeechSynthesisUtterance(text);
    window.speechSynthesis.speak(utterance);
}

async function sendMessage() {
    const message = chatInput.value.trim();
    if (!message) return;

    appendMessage('user', message);
    chatInput.value = '';

    const loadingDiv = document.createElement('div');
    loadingDiv.className = 'message bot';
    loadingDiv.innerHTML = '<div class="thought-process" style="display:block">Engine processing...</div><span>...</span>';
    chatMessages.appendChild(loadingDiv);

    try {
        const isResearch = message.startsWith('/research');
        const endpoint = isResearch ? `${API_URL}/research` : API_URL;

        const response = await fetch(endpoint, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ message })
        });

        const data = await response.json();
        chatMessages.removeChild(loadingDiv);

        if (isResearch) {
            appendMessage('bot', data.message, ['Researcher', 'Reviewer']);
            speak(data.message);
        } else {
            const detectedTools = [];
            if (message.toLowerCase().includes('time')) detectedTools.push('TimePlugin');
            if (message.toLowerCase().includes('weather')) detectedTools.push('WeatherPlugin');
            if (message.toLowerCase().includes('calculate') || message.includes('*')) detectedTools.push('CalculatorPlugin');
            if (message.toLowerCase().includes('file')) detectedTools.push('FilePlugin');
            if (message.toLowerCase().includes('plan')) detectedTools.push('TaskPlannerPlugin');

            appendMessage('bot', data.reply, detectedTools);
            speak(data.reply);
            extractAndPreviewCode(data.reply);
        }
    } catch (error) {
        chatMessages.removeChild(loadingDiv);
        appendMessage('bot', 'Error: Could not connect to the agent service.');
        console.error(error);
    }
}

sendBtn.addEventListener('click', sendMessage);
chatInput.addEventListener('keypress', (e) => {
    if (e.key === 'Enter') sendMessage();
});

clearBtn.addEventListener('click', () => {
    chatMessages.innerHTML = '<div class="message bot">Session cleared. How can I help?</div>';
});
