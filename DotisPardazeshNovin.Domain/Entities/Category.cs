using DotisPardazeshNovin.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotisPardazeshNovin.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Title { get; set; }

        public Guid? ParentId { get; set; }

        public Category Parent { get; set; }

        public ICollection<Category> Children { get; set; }
    }
}
