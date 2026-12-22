using Microsoft.AspNetCore.Http;
using System;

namespace ToDoListApp.Models
{
    public class TaskViewModel
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public DateTime Deadline { get; set; }

        public IFormFile? File { get; set; }
    }
}