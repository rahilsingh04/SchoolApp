// =========================================
// APOLLO CUSTOM CHATBOT LOGIC (ADVANCED)
// =========================================

document.addEventListener("DOMContentLoaded", function () {
    const launcher = document.getElementById("apolloChatLauncher");
    const windowEl = document.getElementById("apolloChatWindow");
    const closeBtn = document.getElementById("apolloChatClose");
    const input = document.getElementById("apolloChatInput");
    const chatBody = document.getElementById("apolloChatBody");

    // Toggle Chat Window
    launcher.addEventListener("click", function () {
        if (windowEl.style.display === "flex") {
            windowEl.style.display = "none";
        } else {
            windowEl.style.display = "flex";
            input.focus();
            scrollToBottom();
        }
    });

    // Close Chat Window
    closeBtn.addEventListener("click", function () {
        windowEl.style.display = "none";
    });

    // Handle Enter Key
    window.handleChatEnter = function (e) {
        if (e.key === "Enter") {
            sendChatMessage();
        }
    };

    // Send Message Logic
    window.sendChatMessage = function () {
        const text = input.value.trim();
        if (text === "") return;

        // 1. Add User Message
        addMessage(text, "user");
        input.value = "";

        // 2. Simulate Bot "Typing..." 
        const typingId = showTypingIndicator();

        setTimeout(() => {
            removeTypingIndicator(typingId);
            const botReply = getBotResponse(text);
            addMessage(botReply, "bot");
        }, Math.random() * 1000 + 800); // Random delay between 0.8s and 1.8s for realism
    };

    // Helper to add a message bubble
    function addMessage(text, sender) {
        const msgDiv = document.createElement("div");
        msgDiv.classList.add("chat-msg", sender);
        msgDiv.innerHTML = text;
        chatBody.appendChild(msgDiv);
        scrollToBottom();
    }

    function scrollToBottom() {
        chatBody.scrollTop = chatBody.scrollHeight;
    }

    // Typing Indicator
    function showTypingIndicator() {
        const id = "typing-" + Date.now();
        const msgDiv = document.createElement("div");
        msgDiv.id = id;
        msgDiv.classList.add("chat-msg", "bot");
        msgDiv.innerHTML = "<em>Apollo is typing...</em>";
        msgDiv.style.opacity = "0.7";
        chatBody.appendChild(msgDiv);
        scrollToBottom();
        return id;
    }

    function removeTypingIndicator(id) {
        const el = document.getElementById(id);
        if (el) el.remove();
    }

    // =========================================
    // ADVANCED BOT LOGIC
    // =========================================
    function getBotResponse(message) {
        const msg = message.toLowerCase();

        // --- Greetings ---
        if (/\b(hi|hello|hey|greetings|good morning|good afternoon|good evening)\b/i.test(msg)) {
            const hour = new Date().getHours();
            let timeGreeting = "Hello";
            if (hour < 12) timeGreeting = "Good morning";
            else if (hour < 18) timeGreeting = "Good afternoon";
            else timeGreeting = "Good evening";

            return `${timeGreeting}! 👋 I'm the Apollo Assistant. I can help you find past papers, timetables, notices, or answer questions about the school. What do you need?`;
        }

        // --- Past Papers / Resources ---
        if (/\b(paper|papers|past paper|past papers|resource|resources|study material|exam)\b/i.test(msg)) {
            return "📚 You can find all past papers and study resources in the <strong>Resources</strong> menu at the top of the page. You can filter by Subject and Year!";
        }

        // --- Timetables ---
        if (/\b(timetable|time table|schedule|class schedule|when is class)\b/i.test(msg)) {
            const day = new Date().getDay();
            if (day === 0 || day === 6) {
                return "📅 It's the weekend! But you can still view your upcoming Timetables under the <strong>Timetables</strong> menu to prepare for next week.";
            }
            return "📅 Timetables are available under the <strong>Timetables</strong> menu. You can filter them by grade, class, and term. Need help finding a specific class?";
        }

        // --- Notices / News ---
        if (/\b(notice|notices|news|announcement|announcements|update|updates|blog)\b/i.test(msg)) {
            return "📢 Check out the <strong>Notices</strong> tab for important school announcements, or read our latest <strong>Blogs</strong> to see what's happening at Apollo.";
        }

        // --- Staff / Teacher Login ---
        if (/\b(staff|teacher|admin|login|log in|sign in)\b/i.test(msg)) {
            if (msg.includes("student")) {
                return "🎓 For student portal access, use the login button at the top right of this page.";
            }
            return "👨‍🏫 Are you a teacher or staff member? You can access the Staff Portal by clicking the <strong>'Staff Login'</strong> button in the top menu.";
        }

        // --- Contact / Support ---
        if (/\b(contact|support|help|phone|email|address|call)\b/i.test(msg)) {
            return "📞 You can reach the school directly through the <strong>Contact Us</strong> page. Alternatively, you can email us at <strong>support@apollo.co.za</strong>.";
        }

        // --- Firebase / Notifications ---
        if (/\b(notification|notifications|push|alert|firebase)\b/i.test(msg)) {
            return "🔔 To receive push notifications about new notices and past papers, go to your <strong>Notification Preferences</strong> and ensure you click 'Allow' when your browser prompts you.";
        }

        // --- Who are you? ---
        if (/\b(who are you|what are you|your name|bot)\b/i.test(msg)) {
            return "🤖 I am the Apollo Assistant, a virtual bot built to help you navigate the Apollo Secondary School Student Portal. I don't have all the answers, but I know where to find them!";
        }

        // --- Thank you ---
        if (/\b(thank|thanks|thank you|appreciate)\b/i.test(msg)) {
            return "You're very welcome! 😊 Is there anything else I can help you with?";
        }

        // --- Goodbye ---
        if (/\b(bye|goodbye|see you|exit)\b/i.test(msg)) {
            return "Goodbye! 👋 Have a great day and good luck with your studies!";
        }

        // --- Fallback (Could not understand) ---
        const fallbacks = [
            "I'm still learning! 🤖 I didn't quite catch that. Try asking about 'past papers', 'timetables', or 'notices'.",
            "Hmm, I'm not sure about that one. For complex queries, please use the <strong>Contact Us</strong> page so our staff can assist you.",
            "I couldn't find an answer for that. You might find what you need in the top menu, or try asking me in a different way!"
        ];

        return fallbacks[Math.floor(Math.random() * fallbacks.length)];
    }
});