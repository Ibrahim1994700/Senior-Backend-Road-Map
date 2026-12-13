using banck_services.Application.Dtos;
using banck_services.Application.Feature.Customer.Queries;
using banck_services.Application.Interfaces;
using bank_service.Domain.enums;
using MailKit.Net.Smtp;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;
using System.Runtime;

namespace bank_service_backend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly EmailSettings _settings;
        private readonly IMediator _mediator;

        private readonly IEmailService _emailService;

        public CustomersController(IMediator mediator, IEmailService emailService, IOptions<EmailSettings> settings)
        {
            _mediator = mediator;
            _emailService = emailService;
            _settings = settings.Value;
        }



        [HttpGet("{id}/{months}/{customerType}")]
        public async Task<IActionResult> GetMonthlyStatments(Guid id,Months months,CustomerType customerType)
        {

            var result = await _mediator.Send(new GetMonthlyStatmentsQuery(id, months, customerType));
            return Ok(result);
        }
    }

}
