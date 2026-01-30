using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace StudentProj.Models
{
    public class StudentDbContext:DbContext
    {
        public StudentDbContext() : base("StudentDBConnection") { }

        public DbSet<Students> Students { get; set; }
    }
}