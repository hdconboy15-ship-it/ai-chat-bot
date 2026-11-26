const chat = document.querySelector('#chat');
const composer = document.querySelector('#composer');
const messageInput = document.querySelector('#message');
const sendButton = document.querySelector('#send');
const newChatButton = document.querySelector('#newChat');

function escapeHtml(value) {
  const element = document.createElement('div');
  element.textContent = value;
  return element.innerHTML;
}

function generateReply(prompt) {
  const text = prompt.toLowerCase();

  if (text.includes('plan') || text.includes('roadmap')) {
    return 'Here is a practical path forward:\n\n1. Define the goal and the audience.\n2. Break the work into a small first release.\n3. Set one measurable outcome and review it after launch.\n\nTell me the project scope and timeline, and I can turn this into a detailed plan.';
  }

  if (text.includes('idea') || text.includes('brainstorm')) {
    return 'A strong starting direction would be to combine a clear customer problem with an unexpected format. I would begin with three concepts: a useful tool, a memorable story, and a small community experience.';
  }

  if (text.includes('write') || text.includes('email') || text.includes('description')) {
    return 'Here is a concise first draft:\n\n“Meet the simpler way to move work forward. We bring your ideas, tools, and team into one focused place—so progress feels natural from the very first step.”';
  }

  if (text.includes('hello') || text.includes('hi')) {
    return 'Hello! What are you working on today?';
  }

  return 'I can help with that. The best next step is to clarify the outcome you want, the audience involved, and any constraints you need to respect. Share those details and I’ll shape a focused response.';
}

function scrollToBottom() {
  chat.scrollTop = chat.scrollHeight;
}

function addMessage(text, role) {
  const welcome = chat.querySelector('.welcome');
  const suggestions = chat.querySelector('.suggestions');
  if (welcome) welcome.remove();
  if (suggestions) suggestions.remove();

  const row = document.createElement('div');
  row.className = `message-row ${role}`;

  if (role === 'assistant') {
    const avatar = document.createElement('div');
    avatar.className = 'message-avatar';
    avatar.textContent = 'N';
    row.appendChild(avatar);
  }

  const bubble = document.createElement('div');
  bubble.className = 'message-bubble';
  bubble.innerHTML = escapeHtml(text).replace(/\n/g, '<br>');
  row.appendChild(bubble);
  chat.appendChild(row);
  scrollToBottom();
}

function submitMessage(prompt) {
  const text = prompt.trim();
  if (!text) return;

  addMessage(text, 'user');
  messageInput.value = '';
  messageInput.style.height = '46px';
  sendButton.disabled = true;

  window.setTimeout(() => {
    addMessage(generateReply(text), 'assistant');
    sendButton.disabled = false;
    messageInput.focus();
  }, 550);
}

composer.addEventListener('submit', (event) => {
  event.preventDefault();
  submitMessage(messageInput.value);
});

messageInput.addEventListener('input', () => {
  messageInput.style.height = '46px';
  messageInput.style.height = `${Math.min(messageInput.scrollHeight, 140)}px`;
  sendButton.disabled = messageInput.value.trim().length === 0;
});

messageInput.addEventListener('keydown', (event) => {
  if (event.key === 'Enter' && !event.shiftKey) {
    event.preventDefault();
    submitMessage(messageInput.value);
  }
});

document.querySelectorAll('[data-prompt]').forEach((button) => {
  button.addEventListener('click', () => submitMessage(button.dataset.prompt));
});

newChatButton?.addEventListener('click', () => {
  window.location.reload();
});

sendButton.disabled = true;
