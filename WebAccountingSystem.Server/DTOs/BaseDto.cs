using AccountingSystem.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAccountingSystem.Server.DTOs;
namespace AccountingSystem.DTOs
{
    public class BaseDto : CommandAndDtoWrapper
    {
        public Guid CreatedUserId { get; set; }
    }
}