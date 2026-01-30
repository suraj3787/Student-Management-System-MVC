using StudentProj.Models;
using StudentProj.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace StudentProj.Services
{
    public class StudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService()
        {
            _repo = new StudentRepository();
        }

        public IQueryable<Students> GetStudents() => _repo.GetAll();

        public void Create(Students student)
        {
            if (_repo.EmailExists(student.Email))
                throw new Exception("Email already exists");

            _repo.Add(student);
        }

        public void Update(Students student)
        {
            if (_repo.EmailExists(student.Email, student.Id))
                throw new Exception("Email already exists");

            _repo.Update(student);
        }

        public void Delete(int id)
        {
            _repo.Delete(id);
        }

    }

}