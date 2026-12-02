using LangApp.BLL.Validation;
using LangApp.BLL.Words.DTOs;
using LangApp.Core.Interfaces.Repository;
using LangApp.Core.Interfaces.Services;
using LangApp.Core.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LangApp.BLL.Words.Commands
{
    public record SaveDataSetCommand(DataSetBaseWordsNCategoriesDTO dataSet) : IRequest<ImportDataSetResponseDTO>;

    public class SaveDataSetCommandHandler(IBaseWordRepository repository, ICategoryRepository categoryRepository)
        : IRequestHandler<SaveDataSetCommand, ImportDataSetResponseDTO>
    {
        public async Task<ImportDataSetResponseDTO> Handle(SaveDataSetCommand request, CancellationToken cancellationToken)
        {
            var invalidWords = new List<string>();
            var invalidCategories = new List<string>();

            var validWords = new List<string>();
            var validCategories = new List<string>();

            var wordsWithNoCategories = new List<string>();

            var wordsEntities = new List<BaseWord>();

            ICollection<Category> existingCategories = [];
            ICollection<BaseWord> existingWords = [];

            var validKvps = request.dataSet.DataSet
                .ToDictionary(
                pair => pair.Key,
                pair => pair.Value.ToList());

            // validation
            foreach(var kvp in request.dataSet.DataSet)
            {
                var category = kvp.Key;
                var words = kvp.Value;
                if(!TextValidation.IsValidText(category))
                {
                    invalidCategories.Add(category);
                    
                    foreach(var word in words)
                    {
                        if(!TextValidation.IsValidText(word))
                        {
                            invalidWords.Add(word);
                            continue;
                        }
                        wordsWithNoCategories.Add(TextNormalizer.ToNormalized(word));
                        validWords.Add(TextNormalizer.ToNormalized(word));
                    }
                    validKvps.Remove(kvp.Key);
                }
                else
                {
                    validCategories.Add(TextNormalizer.ToNormalized(category));
                    foreach(var word in words)
                    {
                        if(!TextValidation.IsValidText(word))
                        {
                            invalidWords.Add(word);
                            validKvps[kvp.Key].Remove(word);
                            continue;
                        }
                        validWords.Add(TextNormalizer.ToNormalized(word));
                    }
                }
            }



            existingCategories = await categoryRepository.GetExistingCategoriesAsync(validCategories);
            existingWords = await repository.GetExistingWordsAsync(validWords);


            foreach(var kvp in validKvps)
            {
                var normalizedCategory = TextNormalizer.ToNormalized(kvp.Key);
                
                if(existingCategories.Select(c => c.Name).Contains(normalizedCategory))
                {
                    var categoryEntity = existingCategories.FirstOrDefault(c => c.Name == normalizedCategory);
                    
                    foreach (var word in kvp.Value)
                    {
                        var normalizedWord = TextNormalizer.ToNormalized(word);
                        
                        if(existingWords.Select(w => w.NormalizedWord).Contains(normalizedWord))
                        {
                            continue;
                        }

                        if(categoryEntity == null)
                        {
                            wordsWithNoCategories.Add(normalizedWord);
                            continue;
                        }

                        var wordEntity = wordsEntities.FirstOrDefault(w => w.NormalizedWord == normalizedWord);

                        if(wordEntity == null)
                        {
                            wordEntity = new BaseWord
                            {
                                NormalizedWord = normalizedWord,
                                DisplayWord = TextNormalizer.ToDisplay(word),
                                Reviewed = false,
                                Published = false
                            };
                            wordsEntities.Add(wordEntity);
                        }

                        var relationExists = wordEntity.Categories.Any(category =>
                            category.Name == categoryEntity.Name);

                        if (!relationExists)
                        {
                            wordEntity.Categories.Add(categoryEntity);
                        }
                    }
                    
                }
                else
                {
                    var categoryEntity = new Category
                    {
                        Name = TextNormalizer.ToNormalized(kvp.Key)
                    };

                    foreach (var word in kvp.Value)
                    {
                        var normalizedWord = TextNormalizer.ToNormalized(word);

                        if (existingWords.Select(w => w.NormalizedWord).Contains(normalizedWord))
                        {
                            continue;
                        }

                        var wordEntity = wordsEntities.FirstOrDefault(w =>
                        w.NormalizedWord == normalizedWord);

                        if (wordEntity == null)
                        {
                            wordEntity = new BaseWord
                            {
                                NormalizedWord = normalizedWord,
                                DisplayWord = TextNormalizer.ToDisplay(normalizedWord),
                                Reviewed = false,
                                Published = false
                            };
                            wordsEntities.Add(wordEntity);
                        }


                        if (categoryEntity != null)
                        {
                            var relationExists = wordEntity.Categories.Any(category =>
                                category.Name == categoryEntity.Name);

                            if (!relationExists)
                            {
                                wordEntity.Categories.Add(categoryEntity);
                            }
                        }
                        else
                        {
                            wordsWithNoCategories.Add(normalizedWord);
                        }
                    }
                }
            }
            if (wordsWithNoCategories.Any())
            {
                var existingWordNames = existingWords
                    .Select(word => word.NormalizedWord)
                    .ToHashSet();

                var createdWordNames = wordsEntities
                    .Select(word => word.NormalizedWord)
                    .ToHashSet();

                var wordsNoCatEntity = wordsWithNoCategories
                    .Distinct()
                    .Where(word => !existingWordNames.Contains(word))
                    .Where(word => !createdWordNames.Contains(word))
                    .Select(word => new BaseWord
                    {
                        NormalizedWord = word,
                        DisplayWord = TextNormalizer.ToDisplay(word)
                    })
                    .ToList();

                wordsEntities.AddRange(wordsNoCatEntity);
            }

            var result = await repository.AddListWordsAsync(wordsEntities);

            if (result != null)
            {
                return new ImportDataSetResponseDTO
                {
                    AddedBaseWords = result.Select(w => w.NormalizedWord).ToList()
                };
            }

            throw new ArgumentException("The dataset does not contain any valid words");
        }
    }
}
