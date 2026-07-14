# Cybersecurity Awareness Chatbot — Part 2 / POE

**Module:** PROG6221 – Programming 2A
**Student Number:** [Your Student Number]
**Student Name:** [Your Name]

---

## How to Run
1. Open `CybersecurityChatbot.sln` in **Visual Studio 2022**
2. Place your `greeting.wav` inside the `CybersecurityChatbot/` folder
3. Press **F5**

---

## Brief Requirements vs Implementation

| # | Requirement | File | How |
|---|---|---|---|
| 1 | GUI Design (WPF, colours, ASCII art, voice) | `MainWindow.xaml` + `MainWindow.xaml.cs` | Dark theme, ASCII header, SoundPlayer |
| 2 | Keyword Recognition (≥3 keywords) | `KeywordResponder.cs` | 10 keywords in Dictionary |
| 3 | Random Responses (lists/arrays) | `KeywordResponder.cs` | 4 responses per keyword, `_random.Next()` |
| 4 | Conversation Flow | `ChatBot.cs` | "tell me more" / "give me another tip" continues `_lastTopic` |
| 5 | Memory and Recall | `MemoryStore.cs` | `Dictionary<string,string>` stores name + favourite topic |
| 6 | Sentiment Detection | `SentimentDetector.cs` | Detects worried/curious/frustrated/happy, auto tip given |
| 7 | Error Handling | `ChatBot.cs` + `MainWindow.xaml.cs` | Fallback responses + try/catch, no crashes |
| 8 | Code Optimisation (OOP, classes) | All files | 5 separate classes, Dictionary of Lists |
| + | **Generic Collection** | `MemoryStore.cs`, `KeywordResponder.cs` | `Dictionary<string,string>`, `Dictionary<string,List<string>>` |
| + | **Delegates** | `ResponseDelegate.cs`, `ChatBot.cs` | `ResponseHandler` delegate chains keyword → sentiment → fallback |

---

## GitHub Commits (minimum 6 required)
1. `Initial project setup — WPF solution created`
2. `Added GUI layout and ASCII art header`
3. `Implemented keyword recognition with random responses`
4. `Added conversation flow — tell me more and follow-up handling`
5. `Implemented memory and recall with generic Dictionary collection`
6. `Added sentiment detection, delegates, and error handling`

## GitHub Releases (minimum 2 required)
- `v1.0` — Basic GUI with keyword recognition
- `v2.0` — Full implementation: sentiment, memory, delegates, conversation flow

---

## YouTube Video
[Insert your unlisted YouTube link here]
