using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.DAL.Repositaries
{
    public class ContactRepository: GenericRepo<ContactMessage>,IContactRepository
    {

        public ContactRepository(AppDbContext context):base(context)
        {
            
        }
    }
}
