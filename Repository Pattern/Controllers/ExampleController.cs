using AutoMapper;

using Microsoft.AspNetCore.Mvc;

using xxx.Repository;
using xxx.DbContexts;

namespace xxx.Controllers
{
    [ApiController]
    public class ExampleController : ControllerBase
    {
        private IRepository<Example, ExampleDbContext> _exampleRepository { get; }
        private readonly IMapper _mapper;

        public ExampleController(IRepository<Example, ExampleDbContext> exampleRepository, IMapper mapper)
        {
            _exampleRepository = exampleRepository;
            _mapper = mapper;
        }
    }
}
