using OneBitNews.Application.Modules.Articles.Commands;

namespace OneBitNews.Article.Api.Controllers
{
    [ApiController]
    [Route("api/articles")]
    public class ArticleWriteController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IValidator<CreateArticleCommand> _createValidator;
        private readonly IValidator<SubmitArticleCommand> _submitValidator;
        public ArticleWriteController(IMediator mediator, IValidator<CreateArticleCommand> createValidator, IValidator<SubmitArticleCommand> submitValidator)
        {
            _mediator = mediator;
            _createValidator = createValidator;
            _submitValidator = submitValidator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateArticleCommand cmd)
        {
            var validationResult = await _createValidator.ValidateAsync(cmd);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var id = await _mediator.Send(cmd);
            return Ok(new { ArticleId = id });
        }
        [HttpPost("{id}/submit")]
        public async Task<IActionResult> Submit(Guid id)
        {   
            var cmd = new SubmitArticleCommand(id);
            var validationResult = await _submitValidator.ValidateAsync(cmd);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            await _mediator.Send(cmd);
            return Ok("Submitted");
        }
    }
}