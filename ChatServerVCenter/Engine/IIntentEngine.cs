using ChatServerVCenter.Models;

namespace ChatServerVCenter.Engine
{
    public interface IIntentEngine
    {
        Task<IntentResult> ParseChatAsync(string chat);
    }
}
