using System;
using System.Collections.Generic;
using System.Text;
using School.DAL.Models;

namespace School.DAL.Repositories
{
    public interface IStudentRepository
    {
        public Task<IEnumerable<Student>> GetAllStudents();
    }
}
