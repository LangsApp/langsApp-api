using LangApp.Core.Models;

namespace LangApp.Core.Interfaces.Repository;

public interface IBaseWordRepository
{
    Task<BaseWord> CreateBaseWordAsync(BaseWord newWord);
    Task <ICollection<BaseWord>> AddListWordsAsync(List<BaseWord> newWords);
    Task<BaseWord?> GetBaseWordByNameAsync(string normalizedWord);
    Task<ICollection<BaseWord>> GetAllBaseWordsAsync();
    Task<ICollection<BaseWord>> GetAllPublishedBaseWordsAsync();
    Task<HashSet<string>> GetAllNormalizedWordsAsync();
    Task<BaseWord> UpdateBaseWordAsync(BaseWord baseWord);
    Task<BaseWord> GetBaseWordByIdAsync(Guid id);
    Task<Guid> DeleteBaseWordAsync(BaseWord baseWord);
    Task<ICollection<BaseWord>> GetCollectionBaseWordsByIdsAsync(IEnumerable<Guid> ids);
    Task<ICollection<BaseWord>> ReviewedOrPublishedBaseWordsAsync(IEnumerable<BaseWord> baseWords);
    Task<ICollection<BaseWord>> GetExistingWordsAsync(IEnumerable<string> normalizedWords);
}
