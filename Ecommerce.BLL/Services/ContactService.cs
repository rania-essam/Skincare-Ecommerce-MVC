using Ecommerce.BLL.IServices;
using Ecommerce.DAL.Entities;
using Ecommerce.DAL.IRepositaries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.Services
{
    public class ContactService : IContactService
    {

        private readonly IContactRepository _contactRepository;

        public ContactService(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }
        public async Task SendMessageAsync(string name, string email, string message)
        {


            var ContactMessage = new ContactMessage
            {
                Name=name,
                Email=email,
                Message=message,
                SentAt=DateTime.UtcNow
            };

            await _contactRepository.AddAsync(ContactMessage);

            await _contactRepository.SaveChangesAsync();
             
        }
    }
}
