using AutoMapper;
using CoreMapisWithMapper.Dtos;

namespace CoreMapisWithMapper.Models
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // 1. Tell AutoMapper how to map the child objects
            CreateMap<Tblcity, CityDto>();

            // 2. Tell AutoMapper how to map the parent (it automatically handles the nested List)
            CreateMap<Tblstate, StateDto>();
            CreateMap<Student, StudentDTO>();

            //CreateMap<TblstudentDetail, StudentModel>()
            //   .ForMember(d => d.sid, op => op.MapFrom(s => s.StudentId))
            //   .ForMember(d => d.sname, op => op.MapFrom(s => s.StudentName))
            //   .ForMember(d => d.mob, op => op.MapFrom(s => s.MobileNumber))
            //   .ForMember(d => d.email, op => op.MapFrom(s => s.EmailAddress)).ReverseMap();
        }
    }
}
