using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneBitNews.Domain.Modules.Journals.Entities
{
    public class Journal : BaseEntity
    {
        public string Name { get; private set; } = default!;
        public string Abbreviation { get; private set; } = default!;

        private Journal() { }

        public static Journal Create(string name, string abbreviation)
        {
            return new Journal
            {
                Id = Guid.NewGuid(),
                Name = name,
                Abbreviation = abbreviation
            };
        }
    }
}
