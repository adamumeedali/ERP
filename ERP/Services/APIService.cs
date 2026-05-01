using ERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using Microsoft.Extensions.Caching.Memory;
using System.Text;

namespace ERP.Services
{
    public class APIService : Controller
    {
 
        public readonly FirebaseMessagingService _firebaseMessagingService;
        public readonly CommonService _commonService;

        public readonly int cachetime = 30;
        public readonly IConfiguration _configuration;
        public readonly IMemoryCache _cache;

        public int CacheTime;

        public APIService(  IMemoryCache memorycache  
            ,  FirebaseMessagingService firebaseMessagingService, CommonService commonService, IConfiguration configuration
            )
        {
            
            _cache = memorycache;  
            _firebaseMessagingService = firebaseMessagingService;
            _commonService = commonService;
            _configuration = configuration;
        }

      

        #region Cache Work

        

        #endregion
    }
}
