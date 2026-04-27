using System.Collections.Generic;

namespace PortPro.Models
{
    public class Work
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public string ImagePath { get; set; }
        public int Likes { get; set; }
        public int Comments { get; set; }
        public int Views { get; set; }
        public string CreatedAt { get; set; }
    }

    public class Comment
    {
        public int Id { get; set; }
        public int WorkId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Text { get; set; }
        public string CreatedAt { get; set; }
    }
}