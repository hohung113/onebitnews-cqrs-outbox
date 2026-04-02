using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneBitNews.Domain
{
    public class BaseEntity
    {
        public Guid Id { get; protected set; }
        //public DateTimeOffset CreatedAt { get; protected set; }
        //public DateTimeOffset UpdatedAt { get; protected set; }

        private readonly List<object> _domainEvents = new();
        public IReadOnlyCollection<object> DomainEvents => _domainEvents.AsReadOnly();

        protected void RaiseDomainEvent(object @event) => _domainEvents.Add(@event);
        public void ClearDomainEvents() => _domainEvents.Clear();
    }
}
