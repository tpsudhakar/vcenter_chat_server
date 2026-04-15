namespace ChatServerVCenter.Models
{
    public class VCenterOptions
    {
        public VCenterOptions() 
        { 
            BaseUrl = string.Empty;
            Username = string.Empty;
            Password = string.Empty;
        }
        
        public string BaseUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
