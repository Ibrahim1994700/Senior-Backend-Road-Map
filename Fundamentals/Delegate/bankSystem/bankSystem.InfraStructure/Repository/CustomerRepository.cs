using bankSystem.Aplication.Interfaces;
using bankSystem.Domain.Entites;
using bankSystem.InfraStructure.DBContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace bankSystem.InfraStructure.Repository
{
    public class CustomerRepository: ICustomerRepository
  
    {

        private readonly Context _context;


        public CustomerRepository(Context context)
        {
            _context = context;
        }



        public async Task<Customer?> GetById(int id)
        {

            return await _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
           
        }
    }
}
