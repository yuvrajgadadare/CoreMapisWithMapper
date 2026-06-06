using AutoMapper;
using CoreMapisWithMapper.Dtos;
using CoreMapisWithMapper.Models;
using CoreMapisWithMapper.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreMapisWithMapper.Controllers
{
   // [Route("api/[controller]")]
    [ApiController]
    public class StudentApiController : ControllerBase
    {

        IUnitOfWork unitOfWork;
        IMapper mapper;
        public StudentApiController(IUnitOfWork unitOfWork,IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        [HttpGet]
        [Route("api/student")]
        public  List<StudentDTO> GetStudents()
        {
            var  lst=  unitOfWork.Repository<Student>().GetAllAsync();
            var data = mapper.Map<List<StudentDTO>>(lst);
            return data;
        }
    }
}
