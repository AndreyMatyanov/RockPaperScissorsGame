(() => {
    const form = document.getElementById("chat-form");
    if (!form) return; 

    const input = document.getElementById("chat-input");
    const sendButton = document.getElementById("chat-send");
    const messages = document.getElementById("chat-messages");
    const token = form.querySelector('input[name="__RequestVerificationToken"]').value;
    function addMessage(author, text, kind) {
        const wrap = document.createElement("div");
        wrap.className = `chat-message chat-${kind}`;

        const name = document.createElement("div");
        name.className = "chat-author";
        name.textContent = author;

        const bubble = document.createElement("div");
        bubble.className = "chat-bubble";
        bubble.textContent = text;

        wrap.append(name, bubble);
        messages.appendChild(wrap);
        messages.scrollTop = messages.scrollHeight;
        return bubble;
    }

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        const question = input.value.trim();
        if (!question) return;

        addMessage("Вы", question, "user");
        input.value = "";
        sendButton.disabled = true;

        const pending = addMessage("Помощник", "Думаю…", "bot");
        pending.classList.add("chat-pending");

        try {
            const response = await fetch(form.dataset.endpoint, {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": token
                },
                body: JSON.stringify(question)
            });

            if (!response.ok) throw new Error(`HTTP ${response.status}`);

            const data = await response.json();
            pending.textContent = data.answer;
        } catch {
            pending.textContent = "Не удалось связаться с помощником. Попробуйте ещё раз.";
        } finally {
            pending.classList.remove("chat-pending");
            sendButton.disabled = false;
            input.focus();
            messages.scrollTop = messages.scrollHeight;
        }
    });

    document.getElementById("helpChat")
        .addEventListener("shown.bs.modal", () => input.focus());
})();