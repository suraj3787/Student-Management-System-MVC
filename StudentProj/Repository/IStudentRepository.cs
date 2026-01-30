using StudentProj.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentProj.Repository
{
    
    public interface IStudentRepository
    {
        IQueryable<Students> GetAll();
        Students GetById(int id);
        void Add(Students student);
        void Update(Students student);
        void Delete(int id);
        bool EmailExists(string email, int id = 0);
    }

}
