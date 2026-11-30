using AccountingSystem.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace AccountingSystem.DTOs
{
    public class BaseDto : Payload
    {
        public Guid CreatedUserId { get; set; }
    }
}