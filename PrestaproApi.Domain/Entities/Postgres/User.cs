using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrestaproApi.Domain.Entities.Postgres
{
    public class User
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
        public bool IsSuperUser { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}
