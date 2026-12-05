using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using School.DAL.Data;
using School.DAL.Models;

namespace School.DAL.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllStudents()
        {
            return await _context.students.ToListAsync();
        }
    }
}
