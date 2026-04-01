using Harmony.Persistence.Entity.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Harmony.Persistence.Entity.Entities
{
    public class Users : BaseEntity
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string  LastName { get; set; }
        public string  Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Password { get; set; }    

    }
}
