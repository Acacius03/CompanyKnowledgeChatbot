const form = document.getElementById("chatForm");
const input = document.getElementById("question");
const send = document.getElementById("send");
const messages = document.getElementById("messages");
const welcome = document.getElementById("welcome");

function addMessage(role, text) {
  if (document.getElementById("welcome")) document.getElementById("welcome").remove();
  const wrapper = document.createElement("div");
  wrapper.className = `message ${role}`;
  const bubble = document.createElement("div");
  bubble.className = "bubble";
  bubble.textContent = text;
  wrapper.appendChild(bubble);
  messages.appendChild(wrapper);
  messages.scrollTop = messages.scrollHeight;
  return wrapper;
}

function addSources(parent, sources) {
  if (!sources || sources.length === 0) return;
  const details = document.createElement("details");
  details.className = "sources";
  const summary = document.createElement("summary");
  summary.textContent = `Sources (${sources.length})`;
  details.appendChild(summary);
  for (const source of sources) {
    const item = document.createElement("div");
    item.className = "source-item";
    const title = document.createElement("div");
    title.className = "source-title";
    title.textContent = source.title;
    const excerpt = document.createElement("div");
    excerpt.className = "source-excerpt";
    excerpt.textContent = source.excerpt;
    item.append(title, excerpt);
    details.appendChild(item);
  }
  parent.appendChild(details);
}

async function ask(question) {
  addMessage("user", question);
  const pending = addMessage("assistant", "Thinking…");
  pending.querySelector(".bubble").classList.add("typing");
  send.disabled = true;
  try {
    const response = await fetch("/api/chat", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ message: question })
    });
    const data = await response.json();
    if (!response.ok) throw new Error(data.error || "Request failed.");
    pending.querySelector(".bubble").textContent = data.answer;
    pending.querySelector(".bubble").classList.remove("typing");
    addSources(pending, data.sources);
  } catch (error) {
    pending.querySelector(".bubble").textContent = `Sorry, something went wrong: ${error.message}`;
  } finally {
    send.disabled = false;
    input.focus();
    messages.scrollTop = messages.scrollHeight;
  }
}

form.addEventListener("submit", async event => {
  event.preventDefault();
  const question = input.value.trim();
  if (!question || send.disabled) return;
  input.value = "";
  input.style.height = "auto";
  await ask(question);
});
input.addEventListener("input", () => {
  input.style.height = "auto";
  input.style.height = `${Math.min(input.scrollHeight, 160)}px`;
});
document.querySelectorAll(".suggestion").forEach(button =>
  button.addEventListener("click", () => ask(button.textContent)));
document.getElementById("newChat").addEventListener("click", () => {
  messages.innerHTML = `<div class="welcome" id="welcome">
    <div class="welcome-icon">✦</div><h1>How can I help you?</h1>
    <p>Ask a question about company policies, processes, or internal documentation.</p></div>`;
});
