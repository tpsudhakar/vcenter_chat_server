using ChatServerVCenter.Models;
using System.Text.RegularExpressions;

namespace ChatServerVCenter.Engine
{
    public class IntentEngineRuleBased : IIntentEngine
    {
        Task<IntentResult> IIntentEngine.ParseChatAsync(string chat)
        {
            IntentResult result = new IntentResult();
            string chatLower = chat.ToLowerInvariant();
            if (chatLower.Contains("datastores") || chatLower.Contains("data stores"))
            {
                result.Intent = Intents.GetDatastoreUsage;

                //Find the % from chat
                Match match = Regex.Match(chatLower, @"\b\d+\s?%");
                if (match.Success)
                {
                    result.Signal = match.Value;
                }
                else
                {
                    if (chatLower.Contains("low") || chatLower.Contains("almost low") || chatLower.Contains("less") || chatLower.Contains("least") || 
                        chatLower.Contains("small"))
                    {
                        result.Signal = "almost low";
                    }
                    if (chatLower.Contains("full") || chatLower.Contains("almost full") || chatLower.Contains("filled") || 
                        chatLower.Contains("high") || chatLower.Contains("higher") || chatLower.Contains("highest") || chatLower.Contains("more"))
                    {
                        result.Signal = "almost full";
                    }
                }

                //Find cluster name
                int found = chatLower.IndexOf("cluster");
                if(found > -1) 
                {
                    string fromCluster = chatLower.Substring(found + "cluster".Length).Trim();
                    if(fromCluster.Length > 0)
                    {
                        found = fromCluster.IndexOf(" ");
                        if (found > -1)
                        {
                            result.Cluster = fromCluster.Substring(0, found).Trim();
                        }
                        else
                            result.Cluster = fromCluster;
                    }
                }
            }

            return Task.FromResult(result);
        }
    }
}
