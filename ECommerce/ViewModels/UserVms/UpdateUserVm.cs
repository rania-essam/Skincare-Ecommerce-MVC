using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

namespace ECommerce.PL.ViewModels.UserVms
{
    public class UpdateUserVm
    {
        public string name { get; set; }
        public string ID { get; set; }

        public string Email { get; set; }
    }
}
