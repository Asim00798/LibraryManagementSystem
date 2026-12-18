using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.People
{
    public enum RegistrationStatus
    {
        None = 0,
        Completed = 1,
        Failed = 2,
        Pending = 3
    }
}
