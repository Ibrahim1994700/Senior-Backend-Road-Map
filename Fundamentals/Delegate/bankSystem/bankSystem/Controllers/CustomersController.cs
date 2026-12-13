using bankSystem.Aplication.Feature.Customer.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace bankSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {

        private readonly IMediator _mediator;


        public CustomersController(IMediator mediator)
        {
            _mediator = mediator;
        }



        [HttpGet("{id}")]

        public async Task<IActionResult> Get(int id)
        {

            var result =  await _mediator.Send(new GetCustomerByIdQuery(id) );
            return Ok(result);


        }

    }
}