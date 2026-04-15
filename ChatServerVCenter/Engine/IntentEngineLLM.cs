using ChatServerVCenter.Models;

namespace ChatServerVCenter.Engine
{
    public class IntentEngineLLM : IIntentEngine
    {
        private LlamaClient _llamaClient;

        public IntentEngineLLM(LlamaClient llamaClient)
        {
            _llamaClient = llamaClient;
        }

        Task<IntentResult> IIntentEngine.ParseChatAsync(string chat)
        {
            var taskResult = _llamaClient.ExtractIntent(chat);

            return taskResult;
        }
    }
}
