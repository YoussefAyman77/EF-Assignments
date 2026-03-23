using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskEF01.Models
{
    //Q1
    //Because EF Core uses naming conventions.
    //Any property named Id or <EntityName>Id is automatically configured as the primary key.

    //Q2
    //string? → nullable → allows NULL in database
    //decimal → non-nullable → does NOT allow NULL
    internal class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public DateTime? PublishedDate { get; set; }
    }
}
