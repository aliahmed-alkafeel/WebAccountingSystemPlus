using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccountingSystem.Entities
{
    public abstract class BaseEntity : IBaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public Guid? CreatedById { get; set; } = Guid.Empty;

        public DateTime? CreatedAt { get; set; } = DateTime.Now;

        public Guid? ModifiedById { get; set; }

        public DateTime? ModifiedDate { get; set; } 

        public bool IsDeleted { get; set; }

        public Guid? DeletedById { get; set; }

        public DateTime? DeletedAt { get; set; }
        public string Notes { get; set; } = string.Empty;
    }
}
