using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LangApp.BLL.Words.DTOs
{
    public class DataSetBaseWordsNCategoriesDTO
    {
        public Dictionary<string, List<string>> DataSet { get; set; } = [];
    }
}
