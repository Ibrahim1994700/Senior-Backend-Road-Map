using bank_service.Domain.Entites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace banck_services.Application.Validators
{

    public class CustomerValidator : AbstractValidator<Customer>
   
    {

        public CustomerValidator()
        {

            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();



        }

    }
}