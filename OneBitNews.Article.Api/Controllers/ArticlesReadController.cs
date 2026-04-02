using OneBitNews.Application.Modules.Articles.Queries;

namespace OneBitNews.Article.Api.Controllers
{
    [Route("api/articles/read")]
    [ApiController]
    public class ArticlesReadController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ArticlesReadController(IMediator mediator)
        {
            _mediator = mediator;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetArticlesQuery());
            return Ok(result);
        }

     
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetArticleByIdQuery(id));
            return Ok(result);
        }
    }
}
