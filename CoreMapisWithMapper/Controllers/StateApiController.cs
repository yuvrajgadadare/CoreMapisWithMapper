using AutoMapper;
using CoreMapisWithMapper.Dtos;
using CoreMapisWithMapper.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreMapisWithMapper.Controllers
{
  //  [Route("api/[controller]")]
    [ApiController]
    public class StateApiController : ControllerBase
    {
        private readonly IMapper mapper;
        CollegedbContext db;
        public StateApiController(IMapper mapper, CollegedbContext db)
        {
            this.mapper = mapper;
            this.db = db;
        }
        [HttpGet]
        [Route("api/state")]
        public List<StateDto> GetStates()
        {
            List<Tblstate> states = db.Tblstates.ToList();
            var data = mapper.Map<List<StateDto>>(states);
            return data;
        }
    }
}
