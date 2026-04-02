using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneBitNews.Contracts
{
    public record ArticleAcceptedIntegrationEvent(Guid ArticleId);
}
