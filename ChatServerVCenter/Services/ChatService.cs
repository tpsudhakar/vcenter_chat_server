using ChatServerVCenter.Agensts;

namespace ChatServerVCenter.Services
{
    public class ChatService
    {
        private VCenterAgent _agent;

        public ChatService(VCenterAgent agent) 
        {
            _agent = agent;
        }

        public async Task<string> StartAsync(string chat)
        {
            return await _agent.StartAsync(chat);
        }
    }
}
