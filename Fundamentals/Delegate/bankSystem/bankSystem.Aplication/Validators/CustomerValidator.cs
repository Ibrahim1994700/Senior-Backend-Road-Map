using bankSystem.Domain.Entites;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankSystem.Aplication.Validators
{

    public class CustomerValidator
    : AbstractValidator<Customer>
    {

        public CustomerValidator()
        {

            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            
            

        }

    }
}