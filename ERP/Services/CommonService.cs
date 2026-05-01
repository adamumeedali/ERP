using ERP.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Drawing;
using System.Security.Claims;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;
using Amazon.S3.Model;
using RestSharp;
using System.Net;
using Microsoft.IdentityModel.Tokens;
using Azure;
using Microsoft.AspNetCore.OutputCaching;
using System.Threading;



namespace ERP.Services
{
    public class CommonService
    {
        DB database = new DB();

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IMemoryCache _cache;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IOutputCacheStore _outputCacheStore;

        public CommonService(IHttpContextAccessor httpContextAccessor, IWebHostEnvironment hostingEnvironment, IMemoryCache memoryCache, IOutputCacheStore outputCacheStore)
        {
            _httpContextAccessor = httpContextAccessor;
            _hostingEnvironment = hostingEnvironment;
            _cache = memoryCache;
            _outputCacheStore = outputCacheStore;
        }
        public List<Website> GetWebsites()
        {
            List<Website> listWebsite = new List<Website>();

            try
            {
                int websiteID;
                int userID = GetLoginUserID(out websiteID);
                var roleClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

                DataTable dt = new DataTable();
                if (!string.IsNullOrEmpty(roleClaim) && roleClaim.Equals("Admin"))
                {
                    dt = database.GetDataTable("GetAllWebsite");
                }
                else
                {
                    SqlParameter[] param = new SqlParameter[]
                    {
                        new SqlParameter("@WebsiteID", websiteID)
                    };

                    dt = database.GetDatatableBySpWithParams("GetAllWebsite", param);
                }

                foreach (DataRow dr in dt.Rows)
                {
                    Website objWebsite = new Website();
                    objWebsite.WebsiteURL = dr["WebsiteURL"].ToString();
                    objWebsite.WebsiteName = dr["WebsiteName"].ToString();
                    objWebsite.WebsiteID = Convert.ToInt32(dr["WebsiteID"]);
                    listWebsite.Add(objWebsite);
                }

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
            }

            return listWebsite;
        }
        public List<Language> GetLanguages()
        {
            List<Language> list = new List<Language>();

            try
            {
                DataTable dt = new DataTable();
                dt = database.GetDataTable("GetLanguages");

                foreach (DataRow dr in dt.Rows)
                {
                    Language objlang = new Language
                    {
                        Code = dr["Code"].ToString(),
                        Name = dr["Name"].ToString(),
                        ID = Convert.ToInt32(dr["ID"])
                    };
                    list.Add(objlang);

                }
            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }
   
 
 
 
        public List<Module> GetModules(int RoleID)
        {
            List<Module> list = new List<Module>();
            try
            {
                DataTable dt = new DataTable();
                SqlParameter[] param = new SqlParameter[]
                {
                        new SqlParameter("@RoleID", RoleID)
                };

                dt = database.GetDatatableBySpWithParams("GetModuleList", param);

                foreach (DataRow dr in dt.Rows)
                {
                    Module objlang = new Module
                    {
                        ModuleName = dr["ModuleName"].ToString(),
                        ID = Convert.ToInt32(dr["ID"]),
                        Selected = Convert.ToBoolean(dr["Selected"]),
                        SEName = dr["SEName"].ToString()
                    };
                    list.Add(objlang);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }
        public int GetLoginUserID(out int WebsiteID)
        {
            WebsiteID = 0;
            int User_ID = 0;
            try
            {
                if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                {
                    string userId = _httpContextAccessor.HttpContext.User.FindFirstValue("UserId");
                    string webID = _httpContextAccessor.HttpContext.User.FindFirstValue("WebsiteID");

                    if (int.TryParse(userId, out int userIdInt) && int.TryParse(webID, out WebsiteID))
                    {
                        return userIdInt;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return User_ID;
        }
        public string GetAuraOperatorID()
        {
            string AuraOperatorID = string.Empty;

            try
            {
                if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                {
                    AuraOperatorID = _httpContextAccessor.HttpContext.User.FindFirstValue("AuraOperatorID");
                }
            }
            catch (Exception)
            {
                throw;
            }

            return AuraOperatorID;
        }
        public bool Websiteinfo(out string LoadImageFrom_URL)
        {
            LoadImageFrom_URL = string.Empty;
            bool Use_CDN = false;

            int WebsiteID = 0;
            int userid = GetLoginUserID(out WebsiteID);

            try
            {
                if (_httpContextAccessor.HttpContext.User.Identity.IsAuthenticated)
                {
                    string sUseCDN = _httpContextAccessor.HttpContext.User.FindFirstValue("UseCDN");
                    LoadImageFrom_URL = _httpContextAccessor.HttpContext.User.FindFirstValue("LoadImageFrom_URL").ToString();

                    if (bool.TryParse(sUseCDN, out bool UseCDN))
                    {
                        return UseCDN;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return Use_CDN;
        }
        public bool SaveImage(IFormFile file, int identityValue, string subFolderPath, out string cloudFrontUrl, string dbfilename = "", string preimagename = "")
        {

            try
            {
                bool result = false;
                cloudFrontUrl = string.Empty;

                string LoadImageFrom_URL = string.Empty;
                bool UseCDN = Websiteinfo(out LoadImageFrom_URL);
                TextLog(0, 0, "Line 363: SaveImage UseCDN:" + UseCDN);
                TextLog(0, 0, "Line 364: SaveImage LoadImageFrom_URL:" + LoadImageFrom_URL);
                if (UseCDN)
                {
                    TextLog(0, 0, "Line 367: SaveImage ");
                    result = SaveImagetoBunnyCDNAsync(file, identityValue, subFolderPath, out cloudFrontUrl, dbfilename, preimagename);
                }
                else
                {
                    result = SaveImagetolocalsys(file, identityValue, subFolderPath, out cloudFrontUrl);
                }
                return result;

            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool DeleteImage(string subFolderPath, string filename)
        {
            try
            {
                bool result = false;

                string LoadImageFrom_URL = string.Empty;
                bool UseCDN = Websiteinfo(out LoadImageFrom_URL);

                if (UseCDN)
                {
                    DeleteImageFromBunnyCDN(subFolderPath, filename);
                    result = true;
                }
                else
                {
                    DeleteImagefromlocalsys(subFolderPath, filename);
                    result = true;
                }

                return result;
            }
            catch (Exception)
            {

                throw;
            }

        }
        public bool SaveImagetolocalsys(IFormFile file, int identityValue, string subFolderPath, out string filename)
        {
            try
            {
                filename = string.Empty;

                if (file == null || file.Length <= 0)
                {
                    return false; // No file to save
                }

                string fileExtension = Path.GetExtension(file.FileName);

                string uniqueFileName = $"{identityValue}{fileExtension}";
                filename = uniqueFileName;

                string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, subFolderPath);
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                // Ensure the directory exists, creating it if necessary
                Directory.CreateDirectory(uploadsFolder);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }

                if (Path.GetExtension(uniqueFileName).ToLower() == ".webp" || Path.GetExtension(uniqueFileName).ToLower() == ".mp4")
                {
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(fileStream);
                    }
                }
                else if (Path.GetExtension(uniqueFileName).ToLower() == ".svg")
                {
                    using (var streamReader = new StreamReader(file.OpenReadStream()))
                    {
                        string svgContent = streamReader.ReadToEnd();
                        File.WriteAllText(filePath, svgContent);
                    }
                }
                else
                {
                    using (var image = Image.FromStream(file.OpenReadStream()))
                    {
                        file.OpenReadStream().Seek(0, SeekOrigin.Begin);
                        image.Save(filePath);
                    }
                }

                return true; // Image saved successfully
            }
            catch (Exception)
            {

                throw;
            }
        }
        public bool SaveImagetoS3(IFormFile file, int identityValue, string subFolderPath, out string cloudFrontUrl, string dbfilename = "", string preimagename = "")
        {
            cloudFrontUrl = string.Empty;

            if (file == null || file.Length <= 0)
            {
                return false; // No file to save
            }

            string fileExtension = Path.GetExtension(file.FileName);
            string uniqueFileName = $"{identityValue}{fileExtension}";
            cloudFrontUrl = uniqueFileName;

            if (Path.GetExtension(uniqueFileName).ToLower() == ".mp4")
            {
                return SaveImagetolocalsys(file, identityValue, subFolderPath, out cloudFrontUrl);
            }
            else
            {
                if (!string.IsNullOrEmpty(dbfilename))
                {
                    uniqueFileName = $"{dbfilename}{fileExtension}";
                    cloudFrontUrl = uniqueFileName;
                }
                WebsiteSettings objwebsetting = new WebsiteSettings(_httpContextAccessor);
                var s3Client = new AmazonS3Client(objwebsetting.AwsAccessKeyId, objwebsetting.AwsSecretAccessKey, RegionEndpoint.EUWest2);

                string s3ObjectKey = $"club/{subFolderPath}/{uniqueFileName}";

                if (cloudFrontUrl != preimagename && !string.IsNullOrEmpty(preimagename))
                {
                    ListObjectsRequest listRequest = new ListObjectsRequest
                    {
                        BucketName = objwebsetting.BucketName,
                        Prefix = $"club/{subFolderPath}/{preimagename}"
                    };

                    ListObjectsResponse listResponse = s3Client.ListObjectsAsync(listRequest).Result; // Using Wait for simplicity

                    foreach (S3Object entry in listResponse.S3Objects)
                    {
                        if (Path.GetExtension(entry.Key) != fileExtension)
                        {
                            var deleteRequest = new DeleteObjectRequest
                            {
                                BucketName = objwebsetting.BucketName,
                                Key = entry.Key
                            };

                            s3Client.DeleteObjectAsync(deleteRequest).Wait();
                        }
                    }
                }

                using (var fileStream = file.OpenReadStream())
                {
                    var fileTransferUtility = new TransferUtility(s3Client);

                    fileTransferUtility.Upload(fileStream, objwebsetting.BucketName, s3ObjectKey);

                    return true;
                }
            }
        }
        public bool SaveImagetoBunnyCDNAsync(IFormFile file, int identityValue, string subFolderPath, out string bunnyCDNUrl, string dbfilename = "", string preimagename = "")
        {
            try
            {
                TextLog(0, 0, "Line 538: SaveImagetoBunnyCDNAsync");
                WebsiteSettings objwebsetting = new WebsiteSettings(_httpContextAccessor);

                bunnyCDNUrl = string.Empty;
                TextLog(0, 0, "Line 542: SaveImagetoBunnyCDNAsync file.Length:" + file.Length);
                if (file == null || file.Length <= 0)
                {
                    return false;
                }

                string fileExtension = Path.GetExtension(file.FileName);
                string uniqueFileName = $"{identityValue}{fileExtension}";
                bunnyCDNUrl = uniqueFileName;
                TextLog(0, 0, "Line 551: SaveImagetoBunnyCDNAsync bunnyCDNUrl:" + bunnyCDNUrl);

                if (!string.IsNullOrEmpty(dbfilename))
                {
                    dbfilename = dbfilename.Replace(fileExtension, "");
                    uniqueFileName = $"{dbfilename}{fileExtension}";
                    bunnyCDNUrl = uniqueFileName;
                    TextLog(0, 0, "Line 558: SaveImagetoBunnyCDNAsync bunnyCDNUrl:" + bunnyCDNUrl);
                }

                string apiKey = objwebsetting.CDNApiKey;
                string storageZoneName = objwebsetting.StorageZoneName;
                string folder = objwebsetting.Folder;
                string APIEndpoint = objwebsetting.APIEndpoint;
                string url = $"https://{APIEndpoint}/{storageZoneName}/{folder}/{subFolderPath}/{uniqueFileName}";

                TextLog(0, 0, "Line 567: SaveImagetoBunnyCDNAsync apiKey:" + apiKey);
                TextLog(0, 0, "Line 568: SaveImagetoBunnyCDNAsync storageZoneName:" + storageZoneName);
                TextLog(0, 0, "Line 569: SaveImagetoBunnyCDNAsync folder:" + folder);
                TextLog(0, 0, "Line 570: SaveImagetoBunnyCDNAsync APIEndpoint:" + APIEndpoint);
                TextLog(0, 0, "Line 571: SaveImagetoBunnyCDNAsync url:" + url);

                Task.Run(() => UploadFileAsync(file, apiKey, url)).GetAwaiter().GetResult();

                return true;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private static async Task<HttpStatusCode> UploadFileAsync(IFormFile file, string ACCESS_KEY, string url)
        {
            try
            {
                const string CONTENT_TYPE = "application/octet-stream";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "PUT";
                request.ContentType = CONTENT_TYPE;
                request.Headers.Add("AccessKey", ACCESS_KEY);

                using (Stream requestStream = await request.GetRequestStreamAsync())
                {
                    using (Stream fileStream = file.OpenReadStream())
                    {
                        await fileStream.CopyToAsync(requestStream);
                    }

                    HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();
                    using (Stream responseStream = response.GetResponseStream())
                    using (StreamReader reader = new StreamReader(responseStream))
                    {
                        string responseString = await reader.ReadToEndAsync();
                    }

                    return response.StatusCode;
                }

            }
            catch (Exception)
            {

                throw;
            }

        }
        private async Task<HttpStatusCode> UploadFile(IFormFile file, string ACCESS_KEY, string url)
        {
            try
            {
                const string CONTENT_TYPE = "application/octet-stream";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "PUT";
                request.ContentType = CONTENT_TYPE;
                request.Headers.Add("AccessKey", ACCESS_KEY);

                try
                {
                    using (Stream fileStream = file.OpenReadStream())
                    using (Stream requestStream = await request.GetRequestStreamAsync())
                    {
                        await fileStream.CopyToAsync(requestStream);
                    }

                    HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync();
                    TextLog(0, 0, "Line 628: SaveImage response:" + response);
                    TextLog(0, 0, "Line 629: SaveImage response.StatusCode:" + response.StatusCode);
                    return response.StatusCode;
                }
                catch (WebException)
                {
                    throw;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        private static async Task ReadFromIFormFile(IFormFile file, Stream destinationStream, CancellationToken cancellationToken)
        {
            try
            {
                using (Stream sourceStream = file.OpenReadStream())
                {
                    byte[] buffer = new byte[8192];
                    int bytesRead;
                    while ((bytesRead = await sourceStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                    {
                        await destinationStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public bool DeleteImagefromlocalsys(string subFolderPath, string filename)
        {
            try
            {
                string uploadsFolder = Path.Combine(_hostingEnvironment.WebRootPath, subFolderPath);
                string filePath = Path.Combine(uploadsFolder, filename);

                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool DeleteImageFromS3(string subFolderPath, string filename)
        {
            try
            {
                WebsiteSettings objwebsetting = new WebsiteSettings(_httpContextAccessor);
                var s3Client = new AmazonS3Client(objwebsetting.AwsAccessKeyId, objwebsetting.AwsSecretAccessKey, RegionEndpoint.EUWest2);
                string s3ObjectKey = $"club/{subFolderPath}/{filename}";
                var deleteRequest = new DeleteObjectRequest
                {
                    BucketName = objwebsetting.BucketName,
                    Key = s3ObjectKey
                };

                s3Client.DeleteObjectAsync(deleteRequest).Wait();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public bool DeleteImageFromBunnyCDN(string subFolderPath, string filename)
        {
            try
            {
                WebsiteSettings objwebsetting = new WebsiteSettings(_httpContextAccessor);
                string apiKey = objwebsetting.CDNApiKey;
                string storageZoneName = objwebsetting.StorageZoneName;
                string folder = objwebsetting.Folder;
                string APIEndpoint = objwebsetting.APIEndpoint;

                // Initialize the RestSharp client
                var client = new RestClient($"https://{APIEndpoint}/{storageZoneName}/{folder}/{subFolderPath}");

                // Create a new request for deleting the file
                var deleteRequest = new RestRequest(filename, Method.Delete);

                // Authenticate with BunnyCDN using the API key
                deleteRequest.AddHeader("AccessKey", apiKey);

                // Execute the file deletion request
                var deleteResponse = client.Execute(deleteRequest);
                if (deleteResponse.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    // The file was deleted successfully
                    return true;
                }
                else
                {
                    // Handle errors and return false
                    return false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public List<MenuItem> GetMenuItemsForRole(int RoleID)
        {
            var menuItems = new List<MenuItem>();

            try
            {
                DataTable dt = new DataTable();
                SqlParameter[] param = new SqlParameter[]
                {
                        new SqlParameter("@RoleID", RoleID)
                };

                dt = database.GetDatatableBySpWithParams("GetModuleListByRole", param);

                foreach (DataRow dr in dt.Rows)
                {
                    MenuItem objlang = new MenuItem
                    {
                        ModuleName = dr["ModuleName"].ToString(),
                        Url = dr["Url"].ToString(),
                        Icon = dr["Icon"].ToString()
                    };
                    menuItems.Add(objlang);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return menuItems;
        }
        public async void ResetCache()
        { 
            await _outputCacheStore.EvictByTagAsync("Appconfig", default);
            await _outputCacheStore.EvictByTagAsync("PopularGame", default);
            await _outputCacheStore.EvictByTagAsync("favoritegame", default);
            await _outputCacheStore.EvictByTagAsync("game", default);
            await _outputCacheStore.EvictByTagAsync("content", default);
            await _outputCacheStore.EvictByTagAsync("blog", default);
            await _outputCacheStore.EvictByTagAsync("promotion", default);
            await _outputCacheStore.EvictByTagAsync("exchange", default);
            await _outputCacheStore.EvictByTagAsync("nav", default);
            await _outputCacheStore.EvictByTagAsync("metatagbyURL", default);
            await _outputCacheStore.EvictByTagAsync("Category", default); 

            await _outputCacheStore.EvictByTagAsync("markets_v1", default);
            await _outputCacheStore.EvictByTagAsync("marketodds_v1", default); 
            await _outputCacheStore.EvictByTagAsync("racingsports", default); 

            var roleClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);
            List<string> listcache = new List<string>();

            if (!string.IsNullOrEmpty(roleClaim) && roleClaim.Equals("Admin"))
            {
                var websitelist = GetWebsites();
                foreach (var item in websitelist)
                {
                    listcache.Add("games_" + item.WebsiteID + "_True_False_False_False");
                    listcache.Add("games_" + item.WebsiteID + "_False_False_True_False");
                    listcache.Add("games_" + item.WebsiteID + "_False_True_False_False");
                    listcache.Add("games_" + item.WebsiteID + "_False_False_False_True");
                    listcache.Add("brandings_" + item.WebsiteID);
                    listcache.Add("AppConfig_" + item.WebsiteID);
                    listcache.Add("Topics_" + item.WebsiteID);
                    listcache.Add("Categories_" + item.WebsiteID);
                    listcache.Add("Promotion_" + item.WebsiteID);
                    listcache.Add("Exchange_" + item.WebsiteID);
                    listcache.Add("Navigation_" + item.WebsiteID);
                    listcache.Add("Blog_" + item.WebsiteID);
                    listcache.Add("JetFairMarketOdd_" + item.WebsiteID);
                    listcache.Add("JetFairMarket_" + item.WebsiteID);
                }
                listcache.Add("JetFairRacingSport");
            }
            else
            {
                int WebsiteID;
                int userID = GetLoginUserID(out WebsiteID); 
                listcache.Add("games_" + WebsiteID + "_True_False_False_False");
                listcache.Add("games_" + WebsiteID + "_False_False_True_False");
                listcache.Add("games_" + WebsiteID + "_False_True_False_False");
                listcache.Add("games_" + WebsiteID + "_False_False_False_True");  
                listcache.Add("brandings_" + WebsiteID);
                listcache.Add("AppConfig_" + WebsiteID);
                listcache.Add("Topics_" + WebsiteID);
                listcache.Add("Categories_" + WebsiteID);
                listcache.Add("Promotion_" + WebsiteID);
                listcache.Add("Exchange_" + WebsiteID);
                listcache.Add("Blog_" + WebsiteID);
                listcache.Add("Navigation_" + WebsiteID);
                listcache.Add("JetFairMarketOdd_" + WebsiteID);
                listcache.Add("JetFairMarket_" + WebsiteID);
                listcache.Add("JetFairRacingSport");
            }

            foreach (var key in listcache)
            {
                if (_cache.TryGetValue(key, out _))
                {
                    _cache.Remove(key);
                }
            }
        } 
        public void ResetCacheByModule(string ModuleName)
        {
            _outputCacheStore.EvictByTagAsync(ModuleName, default);
        }
        public void AuditLog(int UserID, int WebsiteID, int ID, string ModuleName, string OperationType, string Activity)
        {
            var hostName = System.Net.Dns.GetHostName();

            SqlParameter[] auditLogParams = new SqlParameter[]
            {
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@WebsiteID", WebsiteID),
                new SqlParameter("@EntityID", ID),
                new SqlParameter("@ModuleName", ModuleName),
                new SqlParameter("@OperationType", OperationType),
                new SqlParameter("@Activity", Activity)
            };

            database.ExecuteSQL("InsertAuditLog @UserID,@WebsiteID,@EntityID, @ModuleName, @OperationType, @Activity", auditLogParams);
        }
        public void TextLog(int UserID, int WebsiteID, string Event_Descrpiton)
        {
            var hostName = System.Net.Dns.GetHostName();

            SqlParameter[] auditLogParams = new SqlParameter[]
            {
                new SqlParameter("@UserID", UserID),
                new SqlParameter("@WebsiteID", WebsiteID),
                new SqlParameter("@Event_Descrpiton", Event_Descrpiton),
                new SqlParameter("@Host", hostName),
            };

            //  database.ExecuteSQL("Insertlog @UserID,@WebsiteID,@Event_Descrpiton,@Host ", auditLogParams);
        }
 
 
    }
}
