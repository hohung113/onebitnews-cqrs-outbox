using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneBitNews.Core.Events
{
    public interface IEventPublisher
    {
        Task PublishAsync(object @event);
    }
}
