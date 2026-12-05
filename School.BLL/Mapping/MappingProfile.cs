using AutoMapper;
using School.BLL.Dto;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;
using School.BLL.Dto;
using School.DAL.Models;

namespace School.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentRequestDto>();
            CreateMap<Student, StudentResponseDto>();
        }
    }
}
