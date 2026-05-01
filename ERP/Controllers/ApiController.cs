using ERP.Models;
using ERP.Services;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Configuration;
using System.Net.NetworkInformation;
using System.Text;

namespace ERP.Controllers
{
    //[EnableCors("MyAllowSpecificOrigins")]
    //[ResponseCache(Duration = 31919000, Location = ResponseCacheLocation.Any, NoStore = false)]
    public class ApiController : Controller
    {
        //private readonly BrandingService brandingservice;
        //private readonly BannerService _bannerService;
        //private readonly GameService _gameService;
        //private readonly AppconfigService _appConfigService;
        //private readonly CategoryService _categoryService;
        //private readonly TopicService _topicService;
        //private readonly BlogService _blogService;
        //private readonly PromotionService _promotionService;
        //private readonly ExchangeService _exchangeService;
        //private readonly NavigationService _navigationService;
        //private readonly JetFairService _jetFairService;
        //private readonly MetatagService _metatagService;
        //private readonly FirebaseMessagingService _firebaseMessagingService;
        //private readonly CommonService _commonService;

        //private readonly int cachetime = 30;
        //private readonly IConfiguration _configuration;
        //private readonly IMemoryCache _cache;  

        //private int CacheTime;  

        //public ApiController(BrandingService _branding, BannerService bannerService,
        //    GameService gameService, IMemoryCache memorycache, AppconfigService appConfigService
        //    , CategoryService categoryService, TopicService topicService,
        //    PromotionService promotionService, ExchangeService exchangeService, BlogService blogService
        //    , NavigationService navigationService,JetFairService jetFairService, MetatagService metatagService, FirebaseMessagingService firebaseMessagingService,CommonService commonService, IConfiguration configuration 
        //    )
        //{
        //    brandingservice = _branding;
        //    _bannerService = bannerService;
        //    _gameService = gameService;
        //    _cache = memorycache;
        //    _appConfigService = appConfigService;
        //    _categoryService = categoryService;
        //    _topicService = topicService;
        //    _promotionService = promotionService;
        //    _exchangeService = exchangeService;
        //    _blogService = blogService;
        //    _navigationService = navigationService;
        //    _jetFairService = jetFairService;
        //    _metatagService = metatagService;   
        //    _firebaseMessagingService= firebaseMessagingService;
        //    _commonService = commonService;
        //    _configuration = configuration; 
        //} 

        private readonly int cachetime = 30;
        private readonly IConfiguration _configuration;
        private readonly IMemoryCache _cache;
        private readonly APIService _service;
        private readonly CommonService _commonService;
        public ApiController(CommonService commonService, IConfiguration configuration, APIService aPIService)
        {
            _configuration = configuration;
            _service = aPIService;
            _commonService = commonService;

        }


        //#region 5XSports
        //[HttpGet]
        //[Route("api/populargame_5x")]
        //[ProducesResponseType(typeof(void), 400)]
        //public async Task<IActionResult> Get5xPopularGames()
        //{
        //    int websiteId = 2;
        //    var games = await _service.LoadGamesFromCacheOrService(websiteId, false, true, false);
        //    return Ok(games);
        //}

        //[HttpGet]
        //[Route("api/favoritegame_5x")]
        //public async Task<IActionResult> Get5xFavoriteGames()
        //{
        //    int websiteId = 2;
        //    var games = await _service.LoadGamesFromCacheOrService(websiteId, false, false, true);
        //    return Ok(games);
        //}

        //[HttpGet]
        //[Route("api/game_5x")]
        //[ResponseCache(Duration = 604800, Location = ResponseCacheLocation.Any, NoStore = false)]
        //public async Task<IActionResult> Get5xGames()
        //{
        //    int websiteId = 2;
        //    var games = await _service.LoadGamesFromCacheOrService(websiteId, true, false, false);
        //    return Ok(games);
        //}

        //[HttpGet]
        //[Route("api/themecss_5x")]
        //public async Task<ActionResult<string>> Get5xBrandings()
        //{
        //    var brandings = await _service.LoadBrandingsFromCacheOrDatabase(2);
        //    var formattedResponse = _service.FormatBrandings(brandings);
        //    return Content(formattedResponse, "text/css");
        //}

        ////[HttpGet]
        ////[Route("api/5x_config")]
        ////public async Task<IActionResult> Get5xAppConfigs()
        ////{
        ////    return await _service.LoadAppConfigFromCacheOrService(2);
        ////}


        //[HttpGet]
        //[Route("api/5x_category")]
        //public async Task<IActionResult> Get5xCategory()
        //{
        //    return await _service.LoadCategoriesFromCacheOrService(2);
        //}

        //[HttpGet]
        //[Route("api/5x_content")]
        //public async Task<IActionResult> Get5xContent()
        //{
        //    return await _service.LoadTopicsFromCacheOrService(2);
        //}

        //[HttpGet]
        //[Route("api/5x_blog")]
        //public async Task<IActionResult> Get5xBlog()
        //{
        //    return await _service.LoadBlogFromCacheOrService(2);
        //}

        //[HttpGet]
        //[Route("api/5x_promotion")]
        //public async Task<IActionResult> Get5xPromotion()
        //{
        //    return await _service.LoadPromotionFromCacheOrService(2);
        //}

        //[HttpGet]
        //[Route("api/5x_Exchange")]
        //public async Task<IActionResult> Get5xExchange()
        //{
        //    return await _service.LoadExchangeFromCacheOrService(2);
        //}

        //[HttpGet]
        //[Route("api/5x_Nav")]
        //public async Task<IActionResult> Get5xNav()
        //{
        //    return await _service.LoadNavFromCacheOrService(2);
        //}



        //#endregion

        //#region Club
        //[HttpGet]
        //[Route("api/populargame_club")]
        //[ProducesResponseType(typeof(void), 400)]
        //public async Task<IActionResult> GetClubPopularGames()
        //{
        //    int websiteId = 1;
        //    var games = await _service.LoadGamesFromCacheOrService(websiteId, false, true, false);
        //    return Ok(games);
        //}

        //[HttpGet]
        //[Route("api/favoritegame_club")]
        //public async Task<IActionResult> GetClubFavoriteGames()
        //{
        //    int websiteId = 1;
        //    var games = await _service.LoadGamesFromCacheOrService(websiteId, false, false, true);
        //    return Ok(games);
        //}

        //[HttpGet]
        //[Route("api/game_club")]
        //public async Task<IActionResult> GetClubGames()
        //{
        //    int websiteId = 1;
        //    var games = await _service.LoadGamesFromCacheOrService(websiteId, true, false, false);
        //    return Ok(games);
        //}

        //[HttpGet]
        //[Route("api/themecss_club")]
        //public async Task<ActionResult<string>> GetClubBrandings()
        //{
        //    var brandings = await _service.LoadBrandingsFromCacheOrDatabase(1);
        //    var formattedResponse = _service.FormatBrandings(brandings);
        //    return Content(formattedResponse, "text/css");
        //}

        ////[HttpGet]
        ////[Route("api/club_config")]
        ////public async Task<IActionResult> GetClubAppConfigs()
        ////{
        ////    return await _service.LoadAppConfigFromCacheOrService(1);
        ////}


        //[HttpGet]
        //[Route("api/club_category")]
        //public async Task<IActionResult> GetClubCategory()
        //{
        //    return await _service.LoadCategoriesFromCacheOrService(1);
        //}

        //[HttpGet]
        //[Route("api/club_content")]
        //public async Task<IActionResult> GetClubContent()
        //{
        //    return await _service.LoadTopicsFromCacheOrService(1);
        //}

        //[HttpGet]
        //[Route("api/club_blog")]
        //public async Task<IActionResult> GetClubBlog()
        //{
        //    return await _service.LoadBlogFromCacheOrService(1);
        //}

        //[HttpGet]
        //[Route("api/club_promotion")]
        //public async Task<IActionResult> GetClubPromotion()
        //{
        //    return await _service.LoadPromotionFromCacheOrService(1);
        //}

        //[HttpGet]
        //[Route("api/club_Exchange")]
        //public async Task<IActionResult> GetClubExchange()
        //{
        //    return await _service.LoadExchangeFromCacheOrService(1);
        //}

        //[HttpGet]
        //[Route("api/club_Nav")]
        //public async Task<IActionResult> GetClubNav()
        //{
        //    return await _service.LoadNavFromCacheOrService(1);
        //}


        //#endregion

        #region General
        //[HttpGet]
        //[Route("api/{ID:integer}/populargame")]
        //public async Task<IActionResult> GetPopularGames(int ID)
        //{
        //    try
        //    {
        //        var games = await _service.LoadGamesFromCacheOrService(ID, false, true, false);
        //        return Ok(games);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/favoritegame")]
        //public async Task<IActionResult> GetFavoriteGames(int ID)
        //{
        //    try
        //    {
        //        var games = await _service.LoadGamesFromCacheOrService(ID, false, false, true);
        //        return Ok(games);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/game")]
        //[Route("api/game/{ID:integer}")] 
        //public async Task<IActionResult> GetGames(int ID)
        //{
        //    try
        //    {
        //        var games = await _service.LoadGamesFromCacheOrService(ID, true, false, false);
        //        return Ok(games);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    } 
        //}

 

        //[HttpGet]
        //[Route("api/{ID:integer}/config"), OutputCache]
        //public async Task<IActionResult> GetAppConfigs(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadAppConfigFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        //[HttpGet]
        //[Route("api/{ID:integer}/category")]
        //[Route("api/category/{ID:integer}"), OutputCache]
        //public async Task<IActionResult> GetCategory(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadCategoriesFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/content")]
        //public async Task<IActionResult> GetContent(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadTopicsFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/blog")]
        //public async Task<IActionResult> GetBlog(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadBlogFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/promotion")]
        //public async Task<IActionResult> GetPromotion(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadPromotionFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }

        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/exchange")]
        //public async Task<IActionResult> GetExchange(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadExchangeFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/nav")]
        //public async Task<IActionResult> GetNav(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadNavFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/maintenance")]
        //public async Task<IActionResult> GetMaintenanceValueAsync(int ID)
        //{
        //    try
        //    {
        //        bool maintenanceStatus = await _service.LoadMaintananceFromCacheOrService(ID);

        //        return Ok(maintenanceStatus);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/betprice")]
        //public async Task<IActionResult> GetJetFairOdd(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadOddsFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/markets")]
        //public async Task<IActionResult> GetJetFairMarket(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadMarketFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/marketodds")]

        //public async Task<IActionResult> GetJetFairMarketOdds(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadMarketOddFromCacheOrService(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        //[HttpGet]
        //[Route("api/racingsports")]
        //public async Task<IActionResult> GetRacingSports()
        //{
        //    try
        //    {
        //        return await _service.LoadRacingSportFromCacheOrService();
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        //[HttpGet]
        //[Route("api/{ID:integer}/{URL}/metatagbyURL")]
        //public async Task<IActionResult> GetMetaTagbyURL(int ID, string URL)
        //{
        //    try
        //    {
        //        List<MetatagsAPI> metaTags = await _service.LoadMetatagFromCacheOrService_ByURL(ID);
        //        metaTags = metaTags.Where(tag => tag.URL == URL).ToList();

        //        return Ok(metaTags);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        //[HttpPost]
        //[Route("api/sendnotification")]
        //public async Task<IActionResult> pushNotification([FromBody] Campaign _campaign)
        //{
        //    try
        //    {
        //        return Ok(_firebaseMessagingService.SendCampaignNotificationAsync(_campaign));
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpPost]
        //[Route("api/savetoken")]
        //public async Task<IActionResult> SaveToken([FromBody] TargetDeviceList targetDeviceList)
        //{
        //    try
        //    {
        //        _commonService.FirebaseToken(targetDeviceList);
        //        return Ok();
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/markets_v1")]
        //public async Task<IActionResult> GetJetFairMarket_v1(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadMarketFromCacheOrService_v1(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}

        //[HttpGet]
        //[Route("api/{ID:integer}/marketodds_v1")]

        //public async Task<IActionResult> GetJetFairMarketOdds_v1(int ID)
        //{
        //    try
        //    {
        //        return await _service.LoadMarketOddFromCacheOrService_v1(ID);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        //[HttpGet]
        //[Route("api/racingsports_v1")]
        //public async Task<IActionResult> GetRacingSports_v1()
        //{
        //    try
        //    {
        //        return await _service.LoadRacingSportFromCacheOrService_v1();
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        //[HttpGet]
        //[Route("api/magicwin-signup/{password}")]
        //public async Task<IActionResult> GetMagicWinSignup(string password)
        //{
        //    try
        //    {
        //        string CurrentPass = _configuration["APIPASS"].ToString();
        //        if (password != CurrentPass)
        //        {
        //            return Unauthorized();
        //        }

        //        var magicWinSignupData = await _service.LoadMagicWinSignup();
        //        return Ok(magicWinSignupData);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(500, "An error occurred.");
        //    }
        //}


        #endregion




    }
}
