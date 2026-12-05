using School.BLL.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.BLL.Services
{
    public interface IStudentService
    {
        public Task<IEnumerable<StudentResponseDto>> GetAllStudents();
    }
}
