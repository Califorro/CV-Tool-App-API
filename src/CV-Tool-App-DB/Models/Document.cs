namespace CV_Tool_App_DB.Models
{
    public class Document
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public int Version { get; set; }
    }
}
