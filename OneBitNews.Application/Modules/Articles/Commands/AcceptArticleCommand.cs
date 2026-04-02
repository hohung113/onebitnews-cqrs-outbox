using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneBitNews.Application.Modules.Articles.Commands
{
    public record AcceptArticleCommand(Guid ArticleId) : IRequest;
}
