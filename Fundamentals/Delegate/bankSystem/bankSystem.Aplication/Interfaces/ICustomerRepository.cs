using bankSystem.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankSystem.Aplication.Interfaces
{
    public interface ICustomerRepository
    {
        Task<Customer> GetById(int id);
    }
}
