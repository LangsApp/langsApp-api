using LangApp.BLL.Validation;
using LangApp.BLL.Words.DTOs;
using LangApp.Core.Interfaces.Repository;
using LangApp.Core.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LangApp.BLL.Words.Commands
{
    public record SaveDataSetCommand(DataSetBaseWordsNCategoriesDTO dataSet) : IRequest<DataSetBaseWordsNCategoriesDTO>;

    public class SaveDataSetCommandHandler(IBaseWordRepository repository, ICategoryRepository categoryRepository)
        : IRequestHandler<SaveDataSetCommand, string>
    {
        public async Task<string> Handle(SaveDataSetCommand request, CancellationToken cancellationToken)
        {
            var validWords = new List<string>();
            var validCategories = new List<string>();
            var invalidWords = new List<string>();
            var invalidCategories = new List<string>();
            var message = new List<string>();
            var wordsWithNoCategory = new List<string>();
            var validKVP = new Dictionary<string, List<string>>();



           foreach(var pair in request.dataSet.DataSet)
           {
             var category = pair.Key;
             var words = pair.Value;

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
                   else
                   {
                        wordsWithNoCategory.Add(word);
                   }
                 }
                 
                 continue;
             }
             else
             {
                 validCategories.Add(category);
             }

            validKVP[category] = [];

              foreach (var word in words)
              {
                  if (!TextValidation.IsValidText(word))
                  {
                      invalidWords.Add(word);
                      
                  }
                  else
                  {
                      validWords.Add(word);
                      validKVP[category].Add(word);
                  }
              }
           }

           // створити ентіті та зберегти данні у БД
        }
    }
}
