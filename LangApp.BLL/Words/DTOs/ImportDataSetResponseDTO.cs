using LangApp.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LangApp.BLL.Words.DTOs
{
    public class ImportDataSetResponseDTO
    {
        public List<string> AddedBaseWords { get; set; } = [];
    }
}
