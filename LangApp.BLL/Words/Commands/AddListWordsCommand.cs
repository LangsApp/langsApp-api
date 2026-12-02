using AutoMapper;
using LangApp.BLL.Exceptions;
using LangApp.BLL.Validation;
using LangApp.BLL.Words.DTOs;
using LangApp.Core.Interfaces.Repository;
using LangApp.Core.Interfaces.Services;
using LangApp.Core.Models;
using MediatR;
using Microsoft.IdentityModel.Tokens;

namespace LangApp.BLL.Words.Commands;
// TODO: Replace with batch processing for large datasets
public record AddListWordsCommand(AddWordsByCategoryDTO NewWords) : IRequest<WordsListResponseDTO>;

public class AddListWordsCommandHandler(IBaseWordRepository baseWordRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<AddListWordsCommand, WordsListResponseDTO>
{
    public async Task<WordsListResponseDTO> Handle(AddListWordsCommand request, CancellationToken cancellationToken)
    {
        if (!TextValidation.IsValidText(request.NewWords.CategoryName))
        {
            throw new ArgumentException("Category name contains invalid characters.");
        }

        var validWords = new List<string>();
        var invalidWords = new List<string>();
        var message = new List<string>();

        var inputWords = request.NewWords.Words.Select(w => w.Trim()).Distinct().ToList();

        
        foreach (var word in inputWords)
        {
            if (!TextValidation.IsValidText(word))
            {
                invalidWords.Add(word);
                continue;
            }
            validWords.Add(word);
        }

        var category = await categoryRepo.GetCategoryByNameAsync(request.NewWords.CategoryName);

        if (category == null)
        {
            category = new Category
            {
                Name = request.NewWords.CategoryName.ToLower()
            };

            await categoryRepo.AddCategoryAsync(category);
        }

        //var words = mapper.Map<List<BaseWord>>(validWords);
        if(validWords.Count == 0)
        {
            throw new ArgumentException("No valid words to add.");
        }

        var normalizedWords = new List<BaseWord>(
            validWords.Select(word => new BaseWord
            {
                NormalizedWord = TextNormalizer.ToNormalized(word),
                DisplayWord = TextNormalizer.ToDisplay(word)
            }));

        var existWords = await baseWordRepo.GetExistingWordsAsync(normalizedWords.Select(w => w.NormalizedWord));

        var existingWordsNames = existWords.Select(w => w.NormalizedWord).ToList();

        var wordsToInsert = normalizedWords
                            .Where(word =>!existingWordsNames
                            .Contains(word.NormalizedWord))
                            .ToList();

        var skippedWords = normalizedWords
                           .Where(word =>existingWordsNames.Contains(word.NormalizedWord))
                           .Select(word => word.NormalizedWord)
                           .ToList();

        if (wordsToInsert.Count == 0)
        {
            throw new ConflictException("Words already exist");
        }

        foreach (var word in wordsToInsert)
        {
            word.Categories.Add(category);
        }
        
        await baseWordRepo.AddListWordsAsync(wordsToInsert);

       

        if(skippedWords.Count > 0)
        {
            message.Add($"Some words were skipped because they already exist: {string.Join(", ", skippedWords)}\n");
        }

        if(invalidWords.Count > 0)
        {
            message.Add($"Some words were skipped because they contain invalid characters:" +
                $" {string.Join(", ", invalidWords)}");
        }    

        return new WordsListResponseDTO
        {
            CategoryName = category.Name,
            Words = [.. wordsToInsert.Select(w => w.NormalizedWord)],
            Message = message.Count > 0 ? string.Join(" ", message)
            : "All words added successfully."
        };
    }
}
