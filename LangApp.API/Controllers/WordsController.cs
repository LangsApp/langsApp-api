using LangApp.BLL.Categories.Commands;
using LangApp.BLL.DTOs;
using LangApp.BLL.LangCode.DTOs;
using LangApp.BLL.Words.Commands;
using LangApp.BLL.Words.DTOs;
using LangApp.BLL.Words.Queries;
using LangApp.Core.Auth;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;


namespace LangApp.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WordsController(ISender sender, ILogger<WordsController> _logger) : ControllerBase
{ 
    [Authorize(Roles = UserRoles.SuperAdmin)]
    [HttpPost("add-words")]
    public async Task<IActionResult> AddWordAsync([FromBody] CreateBaseWordsDTO newWords)
    {
        _logger.LogInformation("Attempting to create a words without category");
        var result = await sender.Send(new CreateBaseWordsCommand(newWords));
        if (result is null)
        {
            _logger.LogError("Failed to create a new word with normalized word: {NormalizedWord}", 
                newWords.BaseWord);
            return BadRequest("Failed to create a new word.");
        }
        _logger.LogInformation("Successfully created a new word with normalized word: {NormalizedWord}", 
            newWords.BaseWord);
        return Ok(result);
    }
    
    [Authorize(Roles = UserRoles.SuperAdmin)]
    [HttpPost("add-list-words-by-category")]
    public async Task<IActionResult> AddListWordsByCategoryAsync([FromBody] AddWordsByCategoryDTO newWords)
    {
        _logger.LogInformation($"Attempting to add words for category: {newWords.CategoryName} " +
            $"with {newWords.Words.Count()} words",
            newWords.CategoryName, newWords.Words.Count);

        var result = await sender.Send(new AddListWordsCommand(newWords));
            if (result is null)
        {
            _logger.LogError("Failed to add words for category: {CategoryName}", newWords.CategoryName);
            return BadRequest("Failed to add words for the specified category.");
        }
        _logger.LogInformation($"Words processed for category: {result.CategoryName}. Added: {result.Message}");
        return Ok(result);
    }

    [HttpGet("get-list-words")]
    public async Task<IActionResult> GetBaseWordsAsync()
    {
        _logger.LogInformation("Received request to get available base words.");

        var result = await sender.Send(new GetAllBaseWordsQuery());

        if (result is null)
        { 
            _logger.LogError("Failed to get available base words.");
            return BadRequest("Failed to get available base words.");
        }

        _logger.LogInformation("Successfully retrieved available base words.");
        return Ok(result);
    }

    [Authorize(Roles = UserRoles.SuperAdmin)]
    [HttpPut("update-baseWord")]
    public async Task<IActionResult> UpdateBaseWordAsync([FromBody] UpdateBaseWordDTO updateBaseWordDTO)
    {
        _logger.LogInformation($"Received request to update base word: {updateBaseWordDTO.WordToEdit}");
        var result = await sender.Send(new UpdateBaseWordCommand(updateBaseWordDTO));

        if (result is null)
        {
            _logger.LogError($"Failed to edit base word: {updateBaseWordDTO.WordToEdit}");
            return BadRequest("Failed to edit base word");
        }
        _logger.LogInformation($"Successfully updated base word: {updateBaseWordDTO.WordToEdit}");
        return Ok(result);
    }

    [Authorize(Roles = UserRoles.SuperAdmin)]
    [HttpDelete("delete-baseWord/{id}")]
    public async Task<IActionResult> DeleteBaseWordAsync([FromRoute] Guid id)
    {
        _logger.LogInformation($"Received request to delete base word: {id}");
        var result = await sender.Send(new DeleteBaseWordCommand(id));

        if (result is null)
        {
            _logger.LogError($"Failed to delete base word: {id}");
            return BadRequest("Failed to delete base word");
        }
        _logger.LogInformation($"Successfully deleted base word: {id}");
        return Ok(result);
    }

    [Authorize(Roles = UserRoles.SuperAdmin)]
    [HttpPut("publish-base-words")]
    public async Task<IActionResult> PublishBaseWordsAsync([FromBody] List<ReviewAndPublishDTO> reviewAndPublishDTO)
    {
        _logger.LogInformation("Received request to publish base words");
        var result = await sender.Send(new ReviewOrPublishBaseWordCommand(reviewAndPublishDTO));

        if(result is null)
        {
            _logger.LogError("Failed to update status of base words");
            return BadRequest("Failed to update status of base words");
        }
        _logger.LogInformation("Successfully updated status of base words");
        return Ok(result);
    }

    [Authorize(Roles = UserRoles.SuperAdmin)]
    [HttpPost("import-baseWords-with-categories")]
    public async Task<IActionResult> SaveDataSet([FromBody] DataSetBaseWordsNCategoriesDTO dataSet)
    {
        _logger.LogInformation("Received request to import base words");
        var result = await sender.Send(new SaveDataSetCommand(dataSet));

        if(result is null)
        {
            _logger.LogError("Failed to save data set of base words with categories");
            return BadRequest("Failed to save data set of base words with categories");
        }
        _logger.LogInformation("Successfully saved data set of base words with categories");
        return Ok(result);
    }
}