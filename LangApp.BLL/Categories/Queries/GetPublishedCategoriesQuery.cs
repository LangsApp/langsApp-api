using LangApp.BLL.Categories.DTOs;
using LangApp.Core.Interfaces.Repository;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LangApp.BLL.Categories.Queries
{
    public record GetPublishedCategoriesQuery() : IRequest<ICollection<GetPublishedCategoryNameDTO>>;
    public class GetPublishedCategoriesQueryHandler(ICategoryRepository categoryRepository)
        : IRequestHandler<GetPublishedCategoriesQuery, ICollection<GetPublishedCategoryNameDTO>>
    {
        public async Task<ICollection<GetPublishedCategoryNameDTO>> Handle(GetPublishedCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var result = await categoryRepository.GetPublishedCategoryAsync();

            var response = result.Select(c => new GetPublishedCategoryNameDTO
            {
                Name = c.Name
            }).ToList();

            return response;
        }
    }
}
