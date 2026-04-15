using ChatServerVCenter.Caching;
using ChatServerVCenter.Engine;
using ChatServerVCenter.Models;
using ChatServerVCenter.Tools;
using Microsoft.Extensions.Caching.Memory;

namespace ChatServerVCenter.Agensts
{

    public class VCenterAgent
    {
        private IEnumerable<IIntentEngine> _intentEngines;
        private GetDataStores _getDataStores;
        private MemoryCaching _memoryCache;

        public VCenterAgent(IEnumerable<IIntentEngine> intentEngines, GetDataStores getDataStores,
            MemoryCaching memoryCache)
        {
            _intentEngines = intentEngines;
            _getDataStores = getDataStores;
            _memoryCache = memoryCache;
        }

        public async Task<string> StartAsync(string chat)
        {
            IntentResult intentResult = null;
            intentResult = _memoryCache.GetIntent(chat);
            if (intentResult == null)
            {
                foreach (var engine in _intentEngines)
                {
                    //First will be Rule based engine as thats the order of DI in Program.cs
                    intentResult = await engine.ParseChatAsync(chat);
                    if (intentResult.Intent == "")
                        intentResult = await engine.ParseChatAsync(chat);
                    else
                        break;
                }
                if(intentResult != null)
                    _memoryCache.SetIntent(chat, intentResult);
            }
            //We got the intent and the entities which needs to be passed to MCP
            if (intentResult != null && intentResult.Intent != "")
            {
                //Call MCP
                List<Datastore> dataStores = await _getDataStores.GetDataStroresByCriteria();
            }
            return "";
        }
    }
}
