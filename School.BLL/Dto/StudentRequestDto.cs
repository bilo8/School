using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using School.DAL.Models;

namespace School.BLL.Dto
{
    public class StudentRequestDto
    {
        public int Id { get; set; }
        public string Fname { get; set; }
        public string Lname { get; set; }
    }
}