using StudentProj.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace StudentProj.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly StudentDbContext _context;

        public StudentRepository()
        {
            _context = new StudentDbContext();
        }

        public IQueryable<Students> GetAll() => _context.Students;

        public Students GetById(int id) => _context.Students.Find(id);

        public void Add(Students student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void Update(Students student)
        {
            _context.Entry(student).State = EntityState.Modified;
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                _context.SaveChanges();
            }
        }


        public bool EmailExists(string email, int id = 0)
        {
            return _context.Students.Any(x => x.Email == email && x.Id != id);
        }
    }

}