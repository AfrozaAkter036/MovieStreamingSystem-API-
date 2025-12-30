using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MovieStreamingSystem.DTOs
{
    public class CommentDto
    {
        public int CommentId { get; set; }    // updates
        public string UserName { get; set; }  // Commenter Name
        public string Text { get; set; }      // Comment Text
    }
}