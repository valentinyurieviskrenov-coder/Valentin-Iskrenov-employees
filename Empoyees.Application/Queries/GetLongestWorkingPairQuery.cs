using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empoyees.Application.Queries
{
    public class GetLongestWorkingPairQuery
    {
        public Stream FileStream { get; }

        public GetLongestWorkingPairQuery(Stream fileStream)
        {
            FileStream = fileStream;
        }
    }
}
