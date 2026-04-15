namespace ChatServerVCenter.Models
{
    public class Datastore
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public long FreeSpace { get; set; }
        public long Capacity { get; set; }
    }
}
