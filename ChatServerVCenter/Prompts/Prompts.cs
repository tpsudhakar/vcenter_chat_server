namespace ChatServerVCenter.Prompts
{
    public class Prompts
    {

        public static readonly string PromptTemplate = @"
                                            Extract the intent and relevant details from the query.

                                            Possible intents:
                                            GetDatastores, GetDatastoreUsage, GetClusters

                                            If the query refers to storage or memory being low, full, or below a percentage, choose GetDatastoreUsage.

                                            Extract:
                                            - signal (e.g. ""low"", ""almost full"", ""below"")
                                            - threshold (number if a percentage like 40% is mentioned)
                                            - cluster (cluster name if present)

                                            Return ONLY a JSON object in this format:
                                            {""intent"":"""",""signal"":"""",""threshold"":0,""cluster"":""""}

                                            If a value is not present, use:
                                            - threshold = 0
                                            - cluster = """"

                                            Do not explain.
                                            Do not include extra text.

                                            Query: __QUERY__

                                            Answer:
                                            ";
    }
}
