namespace CybersecurityChatbot
{
    /// <summary>
    /// Delegate used to handle chatbot responses dynamically.
    /// Satisfies the brief requirement: "Use delegates to solve a programming problem."
    /// 
    /// ResponseHandler is used by ChatBot to route different types of inputs
    /// (keyword match, sentiment, fallback) through a common delegate signature,
    /// allowing the response pipeline to be swapped or extended without changing
    /// the core ChatBot class.
    /// </summary>
    public delegate string ResponseHandler(string input);
}
