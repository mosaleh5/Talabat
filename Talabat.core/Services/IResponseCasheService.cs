using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.core.Services
{
    public interface IResponseCasheService
    {
        //Cashe Data 
        Task CacheResponseAsync(string ChacheKey,object Response ,TimeSpan ExpireTime);

        //Get Cached Data
        Task<string?> GetCacheResponse(string CasheKey);

    }
}
