// İki sayfanın da ortak kodu: mesajı gönderir, AG-UI event'lerini okur ve gösterir.

const agentUrl = document.body.dataset.agent;
const log = document.querySelector('#log');
const form = document.querySelector('form');
const input = document.querySelector('#message');
const button = document.querySelector('button');

// Konuşmanın ID'sini sunucu üretir ve ilk event'te gönderir.
let threadId = '';

form.addEventListener('submit', async event => {
  event.preventDefault();
  const text = input.value;
  form.reset();
  addLine('user', text);

  button.disabled = true;
  try {
    await runAgent([{ id: crypto.randomUUID(), role: 'user', content: text }]);
  } catch {
    addLine('error', 'Bağlantı koptu.');
  }
  button.disabled = false;
});

// Bir çalıştırma: yalnızca yeni mesajları gönderir ve dönen her event'i gösterir.
async function runAgent(messages) {
  const response = await fetch(agentUrl, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ threadId, runId: crypto.randomUUID(), messages })
  });

  if (!response.ok) {
    addLine('error', `Sunucu mesajı kabul etmedi (${response.status}).`);
    return;
  }

  const texts = new Map();
  const calls = new Map();

  for await (const event of readEvents(response.body)) {
    switch (event.type) {
      case 'RUN_STARTED':
        threadId = event.threadId;
        break;
      case 'TEXT_MESSAGE_CONTENT':
        if (!texts.has(event.messageId)) texts.set(event.messageId, addLine('agent', ''));
        texts.get(event.messageId).append(event.delta);
        break;
      case 'TOOL_CALL_START':
        calls.set(event.toolCallId, { name: event.toolCallName, args: '', line: addLine('tool', event.toolCallName) });
        break;
      case 'TOOL_CALL_ARGS':
        calls.get(event.toolCallId).args += event.delta;
        calls.get(event.toolCallId).line.append(' ', event.delta);
        break;
      case 'TOOL_CALL_RESULT':
        calls.get(event.toolCallId).line.append(' → ', event.content);
        calls.delete(event.toolCallId);
        break;
      case 'RUN_ERROR':
        addLine('error', event.message);
        return;
    }
  }

  await runBrowserTools(calls);
}

// Akışı okur. Her event tek bir "data: {...}" satırıdır, ardından boş bir satır gelir.
async function* readEvents(body) {
  const reader = body.pipeThrough(new TextDecoderStream()).getReader();
  let buffer = '';

  while (true) {
    const { value, done } = await reader.read();
    if (done) return;

    const parts = (buffer + value).split('\n\n');
    buffer = parts.pop();
    for (const part of parts) yield JSON.parse(part.slice('data: '.length));
  }
}

// append() ve textContent düz metin ekler. Cevaptaki HTML metin olarak görünür, asla çalışmaz.
function addLine(kind, text) {
  const line = document.createElement('p');
  line.className = kind;
  line.textContent = text;
  log.append(line);
  return line;
}

// Bu sayfanın tool'ları, adlarıyla.
const browserTools = {
  MarkSeat({ seat }) {
    const chosen = [...document.querySelectorAll('#seats li')].find(item => item.textContent === seat);
    if (!chosen) return `Planda ${seat} koltuğu yok.`;

    document.querySelector('#seats .marked')?.classList.remove('marked');
    chosen.classList.add('marked');
    return `${seat} koltuğu işaretlendi.`;
  }
};

// Sonucu hâlâ olmayan çağrı tarayıcı içindir. Sonucu, yeni bir çalıştırma başlatır.
async function runBrowserTools(calls) {
  const results = [];

  for (const [toolCallId, call] of calls) {
    const content = browserTools[call.name](JSON.parse(call.args));
    call.line.append(' → ', content);
    results.push({ id: crypto.randomUUID(), role: 'tool', toolCallId, content });
  }

  if (results.length > 0) await runAgent(results);
}
