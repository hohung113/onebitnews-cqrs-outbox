using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OneBitNews.Application.Modules.Articles.Dto
{
    public class ArticleDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = default!;
        public string Scope { get; set; } = default!;
        public int CurrentStage { get; set; }
    }
}
