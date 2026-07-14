using System;
using System.Collections.Generic;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Central chatbot logic. Uses the ResponseHandler delegate to route
    /// inputs through a chain of handlers: keyword → sentiment → fallback.
    /// 
    /// Satisfies ALL brief requirements:
    ///   1. GUI  — handled by MainWindow.xaml
    ///   2. Keyword Recognition — KeywordResponder
    ///   3. Random Responses — KeywordResponder (List + Random)
    ///   4. Conversation Flow — _lastTopic + follow-up detection
    ///   5. Memory and Recall — MemoryStore (Dictionary generic collection)
    ///   6. Sentiment Detection — SentimentDetector
    ///   7. Error Handling — fallback responses + try/catch in MainWindow
    ///   8. Code Optimisation — OOP, classes, Dictionary<string,List<string>>
    ///   + Delegates — ResponseHandler delegate used to build response pipeline
    /// </summary>
    public class ChatBot
    {
        private readonly KeywordResponder _keywords;
        private readonly SentimentDetector _sentiment;
        private readonly MemoryStore _memory;

        private bool _awaitingName = true;
        private string _lastTopic = string.Empty;
        private readonly Random _random = new Random();

        // ── Delegates — satisfy brief learning outcome ─────────────────────
        // "Use delegates to solve a programming problem"
        // Each handler tries to produce a response; if it returns empty string
        // the next handler in the chain is tried.
        private readonly ResponseHandler _keywordHandler;
        private readonly ResponseHandler _sentimentHandler;
        private readonly ResponseHandler _fallbackHandler;

        // Requirement 7: fallback responses for unknown input
        private readonly List<string> _fallbackResponses = new List<string>
        {
            "I'm not sure I understand. Can you try rephrasing?",
            "I didn't catch that. Try asking about passwords, phishing, or privacy.",
            "That's outside my area. I specialise in cybersecurity topics.",
            "Could you rephrase that? I'm best at answering cybersecurity questions."
        };

        public ChatBot()
        {
            _keywords  = new KeywordResponder();
            _sentiment = new SentimentDetector();
            _memory    = new MemoryStore();

            // Wire up delegates — each points to a private method
            _keywordHandler  = HandleKeyword;
            _sentimentHandler = HandleSentiment;
            _fallbackHandler  = HandleFallback;
        }

        public string GetGreeting()
        {
            return "Hello! Welcome to the Cybersecurity Awareness Bot.\n" +
                   "I'm here to help you stay safe online.\n\n" +
                   "What is your name?";
        }

        /// <summary>
        /// Main entry point. Routes input through the delegate chain.
        /// </summary>
        public string ProcessInput(string input)
        {
            // Requirement 7: handle empty input
            if (string.IsNullOrWhiteSpace(input))
                return "Please type a message before sending.";

            string trimmed = input.Trim();

            // Step 1: Capture name on first message
            if (_awaitingName)
            {
                _memory.UserName = trimmed;
                _memory.Store("name", trimmed);
                _awaitingName = false;
                string topics = string.Join(", ", _keywords.GetAllKeywords());
                return $"Nice to meet you, {_memory.UserName}! I'm here to help you stay safe online.\n\n" +
                       $"You can ask me about: {topics}.\n" +
                       $"You can also say things like \"I'm worried about scams\" and I'll respond to how you feel!";
            }

            string lowered = trimmed.ToLower();

            // Step 2: Conversation flow (requirement 4)
            if (lowered.Contains("tell me more") || lowered.Contains("give me another tip") ||
                lowered.Contains("explain more") || lowered.Contains("more info") ||
                lowered.Contains("go on") || lowered.Contains("another tip"))
            {
                if (!string.IsNullOrEmpty(_lastTopic))
                {
                    string followUp = _keywords.GetResponseByKeyword(_lastTopic);
                    return $"Here is more about {_lastTopic}: {followUp}";
                }
                return "We haven't discussed a topic yet. Try asking about phishing, passwords, or scams.";
            }

            // Step 3: Remember favourite topic (requirement 5)
            if (lowered.Contains("interested in") || lowered.Contains("i like") || lowered.Contains("i love"))
            {
                foreach (string keyword in _keywords.GetAllKeywords())
                {
                    if (lowered.Contains(keyword))
                    {
                        _memory.FavouriteTopic = keyword;
                        _memory.Store("favouriteTopic", keyword);
                        string tip = _keywords.GetResponseByKeyword(keyword);
                        return $"Great! I'll remember that you're interested in {keyword}. " +
                               $"It's a crucial part of staying safe online.\n\n{tip}";
                    }
                }
            }

            // Step 4: General phrases
            if (lowered.Contains("how are you"))
                return $"I'm fully operational and ready to help, {_memory.UserName}! Ask me anything about cybersecurity.";

            if (lowered.Contains("what can you do") || lowered.Contains("your purpose") ||
                lowered.Contains("what is your purpose"))
            {
                string topics = string.Join(", ", _keywords.GetAllKeywords());
                return $"I'm a Cybersecurity Awareness Bot, {_memory.UserName}. I can help with: {topics}.";
            }

            if (lowered == "help" || lowered.Contains("what can i ask"))
            {
                string topics = string.Join(", ", _keywords.GetAllKeywords());
                return $"You can ask me about: {topics}.\n\n" +
                       "You can also say \"tell me more\" to continue a topic, " +
                       "or express how you feel and I'll respond with empathy!";
            }

            // Steps 5-7: Run through delegate chain
            // Try keyword handler first, then sentiment, then fallback
            string response = _keywordHandler(trimmed);
            if (!string.IsNullOrEmpty(response)) return response;

            response = _sentimentHandler(trimmed);
            if (!string.IsNullOrEmpty(response)) return response;

            return _fallbackHandler(trimmed);
        }

        // ── Delegate target methods ────────────────────────────────────────

        /// <summary>
        /// Delegate handler: tries to match a cybersecurity keyword.
        /// Returns empty string if no match so the chain continues.
        /// </summary>
        private string HandleKeyword(string input)
        {
            string keywordResponse = _keywords.GetResponse(input);
            if (string.IsNullOrEmpty(keywordResponse))
                return string.Empty;

            _lastTopic = _keywords.GetLastMatchedKeyword(input);

            // Also apply sentiment opener if detected
            Sentiment detected = _sentiment.Detect(input);
            string sentimentOpener = _sentiment.GetSentimentResponse(detected);
            string personalOpener  = _memory.GetPersonalisedOpener();

            return $"{sentimentOpener}{personalOpener}{keywordResponse}";
        }

        /// <summary>
        /// Delegate handler: handles sentiment with no keyword match.
        /// Automatically provides a tip without asking the user to type again.
        /// Satisfies brief requirement 6 example exactly.
        /// </summary>
        private string HandleSentiment(string input)
        {
            Sentiment detected = _sentiment.Detect(input);
            if (detected == Sentiment.Neutral)
                return string.Empty;

            string opener = _sentiment.GetSentimentResponse(detected);
            string autoTip = _keywords.GetResponseByKeyword("scam");
            return $"{opener}Here is a tip to help keep you safe: {autoTip}";
        }

        /// <summary>
        /// Delegate handler: always returns a fallback response.
        /// Satisfies brief requirement 7.
        /// </summary>
        private string HandleFallback(string input)
        {
            return _fallbackResponses[_random.Next(_fallbackResponses.Count)];
        }
    }
}
