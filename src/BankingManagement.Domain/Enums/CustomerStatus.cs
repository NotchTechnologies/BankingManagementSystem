using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BankingManagement.Domain.Enums
{
    public enum CustomerStatus
    {
        PendingVerification = 1,
        Active = 2,
        Suspended = 3,
        Closed = 4
    }
}