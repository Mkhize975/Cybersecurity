using System.Collections.Generic;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Detects the user's sentiment and returns an empathetic response prefix.
    /// Satisfies brief requirement 6: Sentiment Detection.
    /// Detects: worried, curious, frustrated, happy.
    /// Per the brief example the response is given automatically without
    /// asking the user to type again.
    /// </summary>
    public enum Sentiment
    {
        Neutral,
        Worried,
        Curious,
        Frustrated,
        Happy
    }

    public class SentimentDetector
    {
        private readonly Dictionary<Sentiment, List<string>> _triggerWords;

        public SentimentDetector()
        {
            _triggerWords = new Dictionary<Sentiment, List<string>>
            {
                {
                    Sentiment.Worried, new List<string>
                    {
                        "worried", "scared", "afraid", "anxious", "nervous",
                        "unsafe", "concern", "frightened", "panic", "terrified"
                    }
                },
                {
                    Sentiment.Curious, new List<string>
                    {
                        "curious", "wondering", "interested", "want to know",
                        "how does", "what is", "can you explain", "tell me about",
                        "how do", "why does"
                    }
                },
                {
                    Sentiment.Frustrated, new List<string>
                    {
                        "frustrated", "annoyed", "confused", "don't understand",
                        "doesn't make sense", "complicated", "difficult", "hard to",
                        "fed up", "angry"
                    }
                },
                {
                    Sentiment.Happy, new List<string>
                    {
                        "great", "thanks", "helpful", "awesome", "love it",
                        "amazing", "excellent", "fantastic", "wonderful", "perfect"
                    }
                }
            };
        }

        public Sentiment Detect(string input)
        {
            string lowered = input.ToLower();
            foreach (KeyValuePair<Sentiment, List<string>> pair in _triggerWords)
            {
                foreach (string word in pair.Value)
                {
                    if (lowered.Contains(word))
                        return pair.Key;
                }
            }
            return Sentiment.Neutral;
        }

        /// <summary>
        /// Returns an empathetic opener matching the brief example exactly:
        /// "It's completely understandable to feel that way. Scammers can be
        ///  very convincing. Let me share some tips to help you stay safe."
        /// </summary>
        public string GetSentimentResponse(Sentiment sentiment)
        {
            switch (sentiment)
            {
                case Sentiment.Worried:
                    return "It's completely understandable to feel that way. Let me share some tips to help you stay safe. ";
                case Sentiment.Curious:
                    return "I love your curiosity! Learning about cybersecurity is one of the best things you can do. ";
                case Sentiment.Frustrated:
                    return "I understand this can feel overwhelming. Let me break it down simply for you. ";
                case Sentiment.Happy:
                    return "That's great to hear! Here is another tip to keep you safe online. ";
                default:
                    return string.Empty;
            }
        }
    }
}
