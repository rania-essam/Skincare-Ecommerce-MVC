using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.BLL.IServices
{
    public interface IContactService
    {
        Task SendMessageAsync(string name, string email, string message);

    }
}
