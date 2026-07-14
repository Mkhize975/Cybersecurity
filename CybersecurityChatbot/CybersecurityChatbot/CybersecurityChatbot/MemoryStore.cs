using System.Collections.Generic;

namespace CybersecurityChatbot
{
    /// <summary>
    /// Generic collection class that stores and recalls user details.
    /// Satisfies brief requirement 5: Memory and Recall.
    /// Uses Dictionary<string, string> as the generic collection
    /// to satisfy: "Use a generic collection to solve a programming problem."
    /// </summary>
    public class MemoryStore
    {
        public string UserName { get; set; } = string.Empty;
        public string FavouriteTopic { get; set; } = string.Empty;

        // Generic collection — Dictionary<TKey, TValue>
        private readonly Dictionary<string, string> _store = new Dictionary<string, string>();

        public void Store(string key, string value)
        {
            _store[key] = value;
        }

        public string Recall(string key)
        {
            return _store.TryGetValue(key, out string? value) ? value : string.Empty;
        }

        public string GetPersonalisedOpener()
        {
            if (!string.IsNullOrWhiteSpace(FavouriteTopic))
                return $"As someone interested in {FavouriteTopic}, here is something useful: ";

            if (!string.IsNullOrWhiteSpace(UserName))
                return $"Great question, {UserName}! ";

            return string.Empty;
        }
    }
}
