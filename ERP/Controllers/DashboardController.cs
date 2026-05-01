using ERP.Models;
using ERP.Services;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web;
using static Azure.Core.HttpHeader;
using System.Globalization;

namespace ERP.Controllers
{
    [Route("dashboard")]
    public class DashboardController : Controller
    {
        private DashboardInfoService dashboardService;
        private readonly IMemoryCache _memoryCache;
        private int CacheTime;
        public static IConfiguration Configuration { get; set; }
        public readonly CommonService _commonservice;

        public DashboardController(DashboardInfoService _dashboardService, IMemoryCache memorycache, CommonService commonservice)
        {
            dashboardService = _dashboardService;
            _memoryCache = memorycache;
            _commonservice = commonservice;
        }

        [Route("")]
        [Route("index")]
        [Authorize]
        public IActionResult Index()
        {
            ViewBag.PageTitle = "ERP - ERP";


            DateTime currentDate = DateTime.Now;
            DateTime fromDate = currentDate.AddDays(-20);
            DateTime fromDateTime = new DateTime(fromDate.Year, fromDate.Month, fromDate.Day, 0, 0, 0);
            DateTime toDateTime = currentDate.Date.AddDays(1).AddSeconds(-1);
            DashboardReport dashboardData = dashboardService.DashboardReport(fromDateTime, toDateTime);


            ViewBag.totalBets = dashboardData.ChartReport[0].TotalBets.ToString();
            ViewBag.totalpl = ConvertToINR(dashboardData.ChartReport[0].Totalpl.ToString());
            ViewBag.ProfitValue = Math.Round(Math.Abs(Convert.ToDecimal(dashboardData.ChartReport[0].Profit)), 2).ToString();
            ViewBag.LossValue = Math.Round(Math.Abs(Convert.ToDecimal(dashboardData.ChartReport[0].Loss)), 2).ToString();

            return View("index", dashboardData);
        }

        [HttpPost]
        [Route("GetData")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetDashboardDataCache(DateTime From, DateTime To)
        {
            List<DashboardInfo> dashinfo = new List<DashboardInfo>();
            List<DashboardftdInfo> dashftd = new List<DashboardftdInfo>();
            List<DashboardTopstates> dashtopstates = new List<DashboardTopstates>();
            CacheTime = GetCacheTime();
            try
            {
                if (From == default(DateTime) || To == default(DateTime))
                {
                    TempData["ErrorMessage"] = "Invalid Date Time";
                }
                else
                {
                    dashinfo = _memoryCache.Get<List<DashboardInfo>>(key: "DashboardInfo");
                    dashftd = _memoryCache.Get<List<DashboardftdInfo>>(key: "dashftd");
                    dashtopstates = _memoryCache.Get<List<DashboardTopstates>>(key: "DashboardTopstates");

                    if (dashinfo is null)
                    {
                        dashinfo = dashboardService.GetDashboardData(From, To);
                        _memoryCache.Set(key: "DashboardInfo", dashinfo, TimeSpan.FromMinutes(value: CacheTime));
                    }

                    if (dashftd is null)
                    {
                        dashftd = dashboardService.GetFTDData(From, To);
                        _memoryCache.Set(key: "dashftd", dashftd, TimeSpan.FromMinutes(value: CacheTime));
                    }

                    if (dashtopstates is null)
                    {
                        dashtopstates = dashboardService.GetTopstates(From, To);
                        _memoryCache.Set(key: "DashboardTopstates", dashtopstates, TimeSpan.FromMinutes(value: CacheTime));
                    }

                    // Renderview(dashinfo, dashftd, dashtopstates);
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Something went wrong";
            }

            return View("~/Views/Dashboard/Index.cshtml", dashinfo);
        }

        [HttpPost]
        [Route("GetDashData")]
        [Authorize(Roles = "Admin")]
        public List<DashboardInfo> GetDashboard(DateTime From, DateTime To)
        {
            List<DashboardInfo> dashinfo = new List<DashboardInfo>();
            CacheTime = GetCacheTime();
            try
            {
                if (From == default(DateTime) || To == default(DateTime))
                {
                    TempData["ErrorMessage"] = "Invalid Date Time";
                }
                else
                {

                    dashinfo = _memoryCache.Get<List<DashboardInfo>>(key: "DashboardInfo");
                    if (dashinfo is null)
                    {
                        dashinfo = dashboardService.GetDashboardData(From, To);
                        _memoryCache.Set(key: "DashboardInfo", dashinfo, TimeSpan.FromMinutes(value: CacheTime));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Something went wrong";
            }

            return dashinfo;
        }

        [HttpPost]
        [Route("GetFTD")]
        [Authorize(Roles = "Admin")]
        public List<DashboardftdInfo> GetFirsttimeDeposit(DateTime From, DateTime To)
        {
            List<DashboardftdInfo> dashftd = new List<DashboardftdInfo>();
            CacheTime = GetCacheTime();
            try
            {
                if (From == default(DateTime) || To == default(DateTime))
                {
                    TempData["ErrorMessage"] = "Invalid Date Time";
                }
                else
                {
                    dashftd = _memoryCache.Get<List<DashboardftdInfo>>(key: "dashftd");
                    if (dashftd is null)
                    {
                        dashftd = dashboardService.GetFTDData(From, To);
                        _memoryCache.Set(key: "dashftd", dashftd, TimeSpan.FromMinutes(value: CacheTime));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Something went wrong";
            }

            return dashftd;
        }

        [HttpPost]
        [Route("GetTopState")]
        [Authorize(Roles = "Admin")]
        public string GetTopStates(DateTime From, DateTime To)
        {
            List<DashboardTopstates> dashtopstates = new List<DashboardTopstates>();
            CacheTime = GetCacheTime();
            try
            {
                if (From == default(DateTime) || To == default(DateTime))
                {
                    TempData["ErrorMessage"] = "Invalid Date Time";
                }
                else
                {
                    dashtopstates = _memoryCache.Get<List<DashboardTopstates>>(key: "DashboardTopstates");

                    if (dashtopstates is null)
                    {
                        dashtopstates = dashboardService.GetTopstates(From, To);
                        _memoryCache.Set(key: "DashboardTopstates", dashtopstates, TimeSpan.FromMinutes(value: CacheTime));
                    }
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Something went wrong";
            }

            return Renderview(dashtopstates);
        }
        private string Renderview(List<DashboardTopstates> dashtopstates)
        {
            #region Tables
            StringBuilder htmlout = new StringBuilder();
            string prev = string.Empty;
            string next = string.Empty;
            for (int i = 0; i < dashtopstates.Count; i++)
            {
                string currenttype = dashtopstates[i].Type.ToString();

                if (i - 1 > -1)
                    prev = dashtopstates[i - 1].Type.ToString();
                if (i + 1 < dashtopstates.Count)
                    next = dashtopstates[i + 1].Type.ToString();

                if (prev != currenttype)
                {
                    htmlout.Append("<div class=\"col-md-4\">");
                    htmlout.Append("<div class=\"card\">");
                    htmlout.Append("<div class=\"card-header\">");
                    htmlout.AppendFormat("<h5 class=\"card-title\">{0}</h5>", currenttype);
                    htmlout.Append("</div>");
                    htmlout.Append("<div class=\"card-body\">");
                    htmlout.Append("<div class=\"table-responsive\">");
                    htmlout.Append("	<table class=\"table table-hover\">");
                    htmlout.Append("		 <thead class=\"table-dark\">");
                    htmlout.Append("		     <tr>");
                    htmlout.Append("			       <th scope=\"col\">Username</th>");
                    htmlout.Append("			     <th scope=\"col\">Franchise</th>");
                    htmlout.Append("				   <th scope=\"col\">Amount</th>");
                    htmlout.Append("				</tr>");
                    htmlout.Append("			</thead>");
                    htmlout.Append("			<tbody> ");
                }

                htmlout.Append("<tr>");
                htmlout.AppendFormat("<td>{0}</td>", dashtopstates[i].Username);
                htmlout.AppendFormat("<td>{0}</td>", dashtopstates[i].Franchise);
                htmlout.AppendFormat("<td>{0}</td>", dashtopstates[i].Amount.ToString("0.00").Replace("-", ""));
                htmlout.Append("</tr>");

                if (!string.IsNullOrEmpty(next) && next != currenttype)
                {
                    htmlout.Append("</tbody>");
                    htmlout.Append("</table>");
                    htmlout.Append("</div>");
                    htmlout.Append("</div>");
                    htmlout.Append("</div>");
                    htmlout.Append("</div>");
                }
            }

            #endregion
            return htmlout.ToString();
        }

        private int GetCacheTime()
        {
            var builder = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json");
            Configuration = builder.Build();
            return Convert.ToInt32(Configuration["DashboardCacheTimeinMinutes"]);
        }

        [Route("resetcache")]
        public IActionResult ResetCache()
        {
            _commonservice.ResetCache();
            return LocalRedirect("/Dashboard");
        } 

        [HttpPost]
        [Route("GameReport")]
        [Authorize(Policy = "viewdashboard")]
        public IActionResult GetTopGame(DateTime? From, DateTime? To)
        {
            try
            {
                DashboardReport dashboardData = dashboardService.DashboardReport(From, To);

                ViewBag.totalBets = dashboardData.ChartReport[0].TotalBets;
                ViewBag.totalpl = ConvertToINR(dashboardData.ChartReport[0].Totalpl.ToString());
                ViewBag.ProfitValue = Math.Round(Math.Abs(Convert.ToDecimal(dashboardData.ChartReport[0].Profit)), 2).ToString();
                ViewBag.LossValue = Math.Round(Math.Abs(Convert.ToDecimal(dashboardData.ChartReport[0].Loss)), 2).ToString(); 

                return View("index", dashboardData);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #region TopGameReport

        [HttpGet]
        [Route("TopGameReport")]
        [Authorize(Policy = "viewdashboard")]
        public IActionResult TopGameReport(DateTime? From, DateTime? To)
        {
            // Check if both From and To dates are provided
            if (From == null || To == null)
            {
                // Handle the case where one or both dates are missing
                ModelState.AddModelError("", "Both From and To dates are required.");
                return View();
            }

            // Check if From date is greater than To date
            if (From > To)
            {
                // Handle the case where From date is greater than To date
                ModelState.AddModelError("", "From date cannot be greater than To date.");
                return View();
            }

            List<GamesReport> dashboardData = dashboardService.TopGames(From, To);
            return View(dashboardData);
        }


        [Route("TopGameSearchExport")]
        [HttpPost]
        [Authorize(Policy = "viewdashboard")]
        public async Task<IActionResult> TopGameSearchExport(string action, DateTime? From, DateTime? To)
        {

            if (action == "Search")
            {
                TopGameReport(From, To);
                return RedirectToAction("TopGameReport", new { From, To });
            }
            else if (action == "Export")
            {

                await TopGameExporttoExcel(From, To);
                return new EmptyResult();
            }


            return new EmptyResult();
        }

        [NonAction]
        public async Task<IActionResult> TopGameExporttoExcel(DateTime? From, DateTime? To)
        {
            // Get data from the service 
            List<GamesReport> dashboardData = dashboardService.TopGames(From, To);

            using (var memoryStream = new System.IO.MemoryStream())
            {
                // Create a spreadsheet document
                using (var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
                {
                    var workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet();

                    var sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                    var sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sheet1" };
                    sheets.Append(sheet);

                    var sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                    // Add header row
                    var headerRow = new Row();
                    var properties = typeof(GamesReport).GetProperties();
                    foreach (var property in properties)
                    {
                        headerRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(property.Name) });
                    }
                    sheetData.AppendChild(headerRow);

                    // Add data rows
                    foreach (var item in dashboardData)
                    {
                        var dataRow = new Row();
                        foreach (var property in properties)
                        {
                            var value = property.GetValue(item)?.ToString() ?? "";
                            dataRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(value) });
                        }
                        sheetData.AppendChild(dataRow);
                    }
                }

                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);

                // Convert the memory stream to a byte array
                byte[] byteArray = memoryStream.ToArray();

                string filename = $"TopGameReport_{From?.ToString("yyyyMMdd")}_{To?.ToString("yyyyMMdd")}.xlsx";

                // Set content type and file name for the response
                Response.Headers.Add("Content-Disposition", $"attachment; filename={filename}");
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                // Write the byte array to the response body
                await Response.Body.WriteAsync(byteArray, 0, byteArray.Length);
            }

            return new EmptyResult();
        }

        #endregion 

        #region ProfitableGame
        [HttpGet]
        [Route("ProfitableGamesReport")]
        [Authorize(Policy = "viewdashboard")]
        public IActionResult Reports(DateTime? From, DateTime? To)
        {
            // Check if both From and To dates are provided
            if (From == null || To == null)
            {
                // Handle the case where one or both dates are missing
                ModelState.AddModelError("", "Both From and To dates are required.");
                return View();
            }

            // Check if From date is greater than To date
            if (From > To)
            {
                // Handle the case where From date is greater than To date
                ModelState.AddModelError("", "From date cannot be greater than To date.");
                return View();
            }

            List<ProfitGamesReport> dashboardData = dashboardService.TopProfitableGames(From, To);
            return View(dashboardData);
        }


        [NonAction]
        public async Task<IActionResult> ProfitableExporttoExcel(DateTime? From, DateTime? To)
        {
            // Get data from the service

            List<ProfitGamesReport> dashboardData = dashboardService.TopProfitableGames(From, To);

            using (var memoryStream = new System.IO.MemoryStream())
            {
                // Create a spreadsheet document
                using (var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
                {
                    var workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet();

                    var sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                    var sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sheet1" };
                    sheets.Append(sheet);

                    var sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                    // Add header row
                    var headerRow = new Row();
                    var properties = typeof(ProfitGamesReport).GetProperties();
                    foreach (var property in properties)
                    {
                        headerRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(property.Name) });
                    }
                    sheetData.AppendChild(headerRow);

                    // Add data rows
                    foreach (var item in dashboardData)
                    {
                        var dataRow = new Row();
                        foreach (var property in properties)
                        {
                            var value = property.GetValue(item)?.ToString() ?? "";
                            dataRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(value) });
                        }
                        sheetData.AppendChild(dataRow);
                    }
                }

                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);

                // Convert the memory stream to a byte array
                byte[] byteArray = memoryStream.ToArray();

                string filename = $"ProfitGameReport_{From?.ToString("yyyyMMdd")}_{To?.ToString("yyyyMMdd")}.xlsx";

                // Set content type and file name for the response
                Response.Headers.Add("Content-Disposition", $"attachment; filename={filename}");
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                // Write the byte array to the response body
                await Response.Body.WriteAsync(byteArray, 0, byteArray.Length);
            }

            return new EmptyResult();
        }



        [Route("HandleSearchExport")]
        [HttpPost]
        [Authorize(Policy = "viewdashboard")]
        public async Task<IActionResult> HandleSearchExport(string action, DateTime? From, DateTime? To)
        {

            if (action == "Search")
            {
                Reports(From, To);
                return RedirectToAction("ProfitableGamesReport", new { From, To });
            }
            else if (action == "Export")
            {
                await ProfitableExporttoExcel(From, To);
                return new EmptyResult();
            }

            return new EmptyResult();
        }
        #endregion

        #region TopGameByUser

        [HttpGet]
        [Route("TopGameByUserReport")]
        [Authorize(Policy = "viewdashboard")]
        public IActionResult TopGameByUserReport(DateTime? From, DateTime? To)
        {
            // Check if both From and To dates are provided
            if (From == null || To == null)
            {
                // Handle the case where one or both dates are missing
                ModelState.AddModelError("", "Both From and To dates are required.");
                return View();
            }

            // Check if From date is greater than To date
            if (From > To)
            {
                // Handle the case where From date is greater than To date
                ModelState.AddModelError("", "From date cannot be greater than To date.");
                return View();
            }

            List<GamesReportWinbyUser> dashboardData = dashboardService.TopWinningGamesByUser(From, To);
            return View(dashboardData);
        }


        [Route("TopGameByUserSearchExport")]
        [HttpPost]
        [Authorize(Policy = "viewdashboard")]
        public async Task<IActionResult> TopGameByUserSearchExport(string action, DateTime? From, DateTime? To)
        {

            if (action == "Search")
            {
                TopGameByUserReport(From, To);
                return RedirectToAction("TopGameByUserReport", new { From, To });
            }
            else if (action == "Export")
            {

                await TopGameByUserExporttoExcel(From, To);
                return new EmptyResult();
            }


            return new EmptyResult();
        }

        [NonAction]
        public async Task<IActionResult> TopGameByUserExporttoExcel(DateTime? From, DateTime? To)
        {
            // Get data from the service 
            List<GamesReportWinbyUser> dashboardData = dashboardService.TopWinningGamesByUser(From, To);

            using (var memoryStream = new System.IO.MemoryStream())
            {
                // Create a spreadsheet document
                using (var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
                {
                    var workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet();

                    var sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                    var sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sheet1" };
                    sheets.Append(sheet);

                    var sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                    // Add header row
                    var headerRow = new Row();
                    var properties = typeof(GamesReportWinbyUser).GetProperties();
                    foreach (var property in properties)
                    {
                        headerRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(property.Name) });
                    }
                    sheetData.AppendChild(headerRow);

                    // Add data rows
                    foreach (var item in dashboardData)
                    {
                        var dataRow = new Row();
                        foreach (var property in properties)
                        {
                            try
                            {
                                // Safely retrieve property value and convert to string
                                var value = property.GetValue(item)?.ToString() ?? "";
                                // Add cell with property value to data row
                                dataRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(value) });
                            }
                            catch (Exception ex)
                            {
                                // Handle the exception (e.g., log it, provide a default value, etc.)
                                Console.WriteLine($"Error retrieving value for property {property.Name}: {ex.Message}");
                            }
                        }
                        sheetData.AppendChild(dataRow);
                    }
                }

                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);

                // Convert the memory stream to a byte array
                byte[] byteArray = memoryStream.ToArray();

                string filename = $"TopGameWinByUser_{From?.ToString("yyyyMMdd")}_{To?.ToString("yyyyMMdd")}.xlsx";

                // Set content type and file name for the response
                Response.Headers.Add("Content-Disposition", $"attachment; filename={filename}");
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                // Write the byte array to the response body
                await Response.Body.WriteAsync(byteArray, 0, byteArray.Length);
            }

            return new EmptyResult();
        }
        #endregion

        #region TopGameReport

        [HttpGet]
        [Route("GetTopGames")]
        [Authorize(Policy = "viewdashboard")]
        public IActionResult GetTopGames(DateTime? From, DateTime? To)
        {
            // Check if both From and To dates are provided
            if (From == null || To == null)
            {
                // Handle the case where one or both dates are missing
                ModelState.AddModelError("", "Both From and To dates are required.");
                return View();
            }

            // Check if From date is greater than To date
            if (From > To)
            {
                // Handle the case where From date is greater than To date
                ModelState.AddModelError("", "From date cannot be greater than To date.");
                return View();
            }

            List<GetTopGamesUserwise> dashboardData = dashboardService.GetTopGamesUserwise(From, To);
            return View(dashboardData);
        }


        [Route("GetTopGamesSearchExport")]
        [HttpPost]
        [Authorize(Policy = "viewdashboard")]
        public async Task<IActionResult> GetTopGamesSearchExport(string action, DateTime? From, DateTime? To)
        {

            if (action == "Search")
            {
                TopGameReport(From, To);
                return RedirectToAction("GetTopGames", new { From, To });
            }
            else if (action == "Export")
            {

                await GetTopGamesExporttoExcel(From, To);
                return new EmptyResult();
            }


            return new EmptyResult();
        }

        [NonAction]
        public async Task<IActionResult> GetTopGamesExporttoExcel(DateTime? From, DateTime? To)
        {
            // Get data from the service 
            List<GetTopGamesUserwise> dashboardData = dashboardService.GetTopGamesUserwise(From, To);

            using (var memoryStream = new System.IO.MemoryStream())
            {
                // Create a spreadsheet document
                using (var spreadsheetDocument = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook))
                {
                    var workbookPart = spreadsheetDocument.AddWorkbookPart();
                    workbookPart.Workbook = new Workbook();

                    var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                    worksheetPart.Worksheet = new Worksheet();

                    var sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                    var sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Sheet1" };
                    sheets.Append(sheet);

                    var sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

                    // Add header row
                    var headerRow = new Row();
                    var properties = typeof(GetTopGamesUserwise).GetProperties();
                    foreach (var property in properties)
                    {
                        headerRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(property.Name) });
                    }
                    sheetData.AppendChild(headerRow);

                    // Add data rows
                    foreach (var item in dashboardData)
                    {
                        var dataRow = new Row();
                        foreach (var property in properties)
                        {
                            var value = property.GetValue(item)?.ToString() ?? "";
                            dataRow.AppendChild(new Cell() { DataType = CellValues.String, CellValue = new CellValue(value) });
                        }
                        sheetData.AppendChild(dataRow);
                    }
                }

                memoryStream.Seek(0, System.IO.SeekOrigin.Begin);

                // Convert the memory stream to a byte array
                byte[] byteArray = memoryStream.ToArray();

                string filename = $"TopGameReportByUser_{From?.ToString("yyyyMMdd")}_{To?.ToString("yyyyMMdd")}.xlsx";

                // Set content type and file name for the response
                Response.Headers.Add("Content-Disposition", $"attachment; filename={filename}");
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                // Write the byte array to the response body
                await Response.Body.WriteAsync(byteArray, 0, byteArray.Length);
            }

            return new EmptyResult();
        }

        #endregion 

        [NonAction]
        public string ConvertToINR(string value)
        { 
            string formattedAmount = string.Format(new CultureInfo("en-IN"), "{0:C}", Convert.ToDecimal(value));
            return formattedAmount;
        }
    }
}
