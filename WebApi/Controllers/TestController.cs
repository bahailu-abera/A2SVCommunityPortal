using Application.Contracts.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class TestController: BaseApiController
{
    private readonly IContestParser _contestParser;
    private readonly IFileUploader _fileUploader;
    
    public TestController(IContestParser contestParser, IFileUploader fileUploader)
    {
        _fileUploader = fileUploader;
        _contestParser = contestParser;
    }
    
    [HttpGet]
    public async Task<ActionResult> Post()
    {
        return Ok((await _contestParser.GetContest(445382)).problems);
    }
}