using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace School.DAL.Models
{
    public class Parent : BaseEntity
    {
        [MaxLength(50)]
        public string FullName { get; set; }

        public List<Student> Students { get; set; }
    }
}
