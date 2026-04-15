namespace ChatServerVCenter.Models
{
    public class IntentResult
    {
        public string Intent { get; set; } = "";
        public string Signal { get; set; } = "";
        public int Threshold { get; set; }
        public string Cluster { get; set; } = "";
    }
}
