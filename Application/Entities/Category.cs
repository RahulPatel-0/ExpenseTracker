using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
