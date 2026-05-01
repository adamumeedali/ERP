using ERP.Models;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Data.SqlClient;
using System.Configuration.Provider;
using System.Data;
using System.Security.Claims;

namespace ERP.Services
{
    public class DashboardInfoImpt : DashboardInfoService
    {
        SqlConnection con = null;
        DB database = new DB();

        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly CommonService _commonService;
        public DashboardInfoImpt(IConfiguration configuration, CommonService commonService, IHttpContextAccessor httpContextAccessor)
        {
            Configuration = configuration;
            con = new SqlConnection(database.GetDBConn_v1());
            _commonService = commonService;
            _httpContextAccessor = httpContextAccessor;
        }

        public IConfiguration Configuration { get; }

        public List<DashboardInfo> GetDashboardData(DateTime From, DateTime To)
        {
            List<DashboardInfo> dashboardlist = new List<DashboardInfo>();
            DB database = new DB();
            IDataReader dr = database.GetRS("DashDWDATA " + From + " , " + To, con);

            using (dr)
            {
                while (dr.Read())
                {
                    DashboardInfo dashbord = new DashboardInfo();
                    dashbord.RowNo = Convert.ToInt32(dr["RowNo"]);
                    dashbord.ID = Convert.ToInt32(dr["ID"]);
                    dashbord.UserTitle = dr["UserTitle"].ToString();
                    dashbord.Deposit = Convert.ToDecimal(dr["Deposit"]);
                    dashbord.NoOfDeposit = Convert.ToInt32(dr["NoOfDeposit"]);
                    dashbord.Bonus = Convert.ToDecimal(dr["Bonus"]);
                    dashbord.NoOfBonus = Convert.ToInt32(dr["NoOfBonus"]);
                    dashbord.Withdraw = Convert.ToDecimal(dr["Withdraw"]);
                    dashbord.NoOfwithdraw = Convert.ToInt32(dr["NoOfwithdraw"]);
                    dashbord.BonusReversal = Convert.ToDecimal(dr["BonusReversal"]);
                    dashbord.NoOfBonusReversal = Convert.ToInt32(dr["NoOfBonusReversal"]);
                    dashboardlist.Add(dashbord);
                }
            }
            return dashboardlist;
        }
        public List<DashboardftdInfo> GetFTDData(DateTime From, DateTime To)
        {
            List<DashboardftdInfo> dashboardftdlist = new List<DashboardftdInfo>();
            DB database = new DB();

            IDataReader dr = database.GetRS("DashFTDstates " + From + " , " + To, con);

            using (dr)
            {
                while (dr.Read())
                {
                    DashboardftdInfo dashbordftd = new DashboardftdInfo();
                    dashbordftd.Franchise = dr["Franchise"].ToString();
                    dashbordftd.Deposits = Convert.ToDecimal(dr["Deposits"]);
                    dashbordftd.NoOfDeposits = Convert.ToInt32(dr["NoOfDeposits"]);
                    dashbordftd.Withdrawal = Convert.ToDecimal(dr["Withdrawal"]);
                    dashbordftd.NoOfWithDrawal = Convert.ToInt32(dr["NoOfWithDrawal"]);
                    dashboardftdlist.Add(dashbordftd);
                }
            }

            return dashboardftdlist;
        }
        public List<DashboardTopstates> GetTopstates(DateTime From, DateTime To)
        {
            List<DashboardTopstates> dashTopstatelist = new List<DashboardTopstates>();
            DB database = new DB();
            IDataReader dr = database.GetRS("DashTopstates " + From + " , " + To, con);
            using (dr)
            {
                while (dr.Read())
                {
                    DashboardTopstates dashtops = new DashboardTopstates();
                    dashtops.Franchise = dr["Franchise"].ToString();
                    dashtops.Username = dr["Username"].ToString();
                    dashtops.Amount = Convert.ToDecimal(dr["Amount"]);
                    dashtops.Type = dr["Type"].ToString();
                    dashTopstatelist.Add(dashtops);
                }
            }
            return dashTopstatelist;
        }

        public List<GamesReport> TopGames(DateTime? From, DateTime? To)
        {
            List<GamesReport> list = new List<GamesReport>();

            try
            {
                int websiteID;
                int userID = _commonService.GetLoginUserID(out websiteID);

                var roleClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

                DataTable dt = new DataTable();

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@From", From),
                    new SqlParameter("@To", To)
                };

                dt = database.GetDatatableBySpWithParams("GetCasinoGAMES", param);

                var sortedRows = dt.AsEnumerable()
                                    .OrderByDescending(row => row.Field<int>("TotalBets"));

                foreach (DataRow row in sortedRows)
                {
                    GamesReport objgame = new GamesReport();
                    objgame.TotalBets = Convert.ToInt32(row["TotalBets"]);
                    objgame.GameName = row["GameName"].ToString();
                    objgame.Providername = row["ProviderName"].ToString();
                    list.Add(objgame);
                }

            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }

        public List<ProfitGamesReport> TopProfitableGames(DateTime? From, DateTime? To)
        {
            List<ProfitGamesReport> list = new List<ProfitGamesReport>();

            try
            {
                int websiteID;
                int userID = _commonService.GetLoginUserID(out websiteID); 

                DataTable dt = new DataTable();

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@From", From),
                    new SqlParameter("@To", To)
                };

                dt = database.GetDatatableBySpWithParams("GetCasinoGAMES", param); 

                foreach (DataRow row in dt.Rows)
                {
                    ProfitGamesReport objgame = new ProfitGamesReport();
                    objgame.TotalBets = Convert.ToInt32(row["TotalBets"]);
                    objgame.GameName = row["GameName"].ToString();
                    objgame.Providername = row["ProviderName"].ToString();
                    objgame.PL = Math.Round(Math.Abs(Convert.ToDecimal(row["PL"])), 2);
                    list.Add(objgame);
                }

            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }

        public List<GamesReportWinbyUser> TopWinningGamesByUser(DateTime? From, DateTime? To)
        {
            List<GamesReportWinbyUser> list = new List<GamesReportWinbyUser>();

            try
            {
                int websiteID;
                int userID = _commonService.GetLoginUserID(out websiteID);

                var roleClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

                DataTable dt = new DataTable();

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@From", From),
                    new SqlParameter("@To", To)
                };

                dt = database.GetDatatableBySpWithParams("GetCasinoGAMES", param);

                var sortedRows = dt.AsEnumerable().Where(row => Convert.ToInt32(row["PL"]) > 0)
                    .OrderByDescending(row => Convert.ToInt32(row["TotalBets"])); 

                foreach (DataRow row in sortedRows)
                {
                    GamesReportWinbyUser objgame = new GamesReportWinbyUser();
                    objgame.TotalBets = Convert.ToInt32(row["TotalBets"]);
                    objgame.GameName = row["GameName"].ToString();
                    objgame.Providername = row["ProviderName"].ToString();
                    list.Add(objgame);
                }

            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }

        public DashboardReport DashboardReport(DateTime? From, DateTime? To)
        {
            DashboardReport objreport = new DashboardReport();

            try
            {
                int websiteID;
                int userID = _commonService.GetLoginUserID(out websiteID);

                var roleClaim = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.Role);

                DataTable dt = new DataTable();
                DataTable dttopgames = new DataTable();

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@From", From),
                    new SqlParameter("@To", To)
                };

                dt = database.GetDatatableBySpWithParams("GetCasinoGAMES", param);
                 
                List<GamesReport> listgamereport = new List<GamesReport>();
                List<ProfitGamesReport> listProfitGamesReport = new List<ProfitGamesReport>();
                List<GamesReportWinbyUser> listGamesReportWinbyUser = new List<GamesReportWinbyUser>(); 
                List<ChartReport> listChartReport = new List<ChartReport>(); 
                List<GetTopGamesUserwise> listGetTopGamesUserwise = new List<GetTopGamesUserwise>();
                 

                decimal totalProfit = 0;
                decimal totalLoss = 0;
                decimal total = 0;
                int totalBetsforchart = 0;


                foreach (DataRow row in dt.Rows)
                {
                    // Common data for all reports
                    int totalBets = Convert.ToInt32(row["TotalBets"]);
                    string gameName = row["GameName"].ToString();
                    string providerName = row["ProviderName"].ToString();
                    decimal pl = Convert.ToDecimal(row["PL"]);

                    total += Math.Round(Math.Abs(pl), 2);
                    totalBetsforchart += totalBets;

                    if (pl >= 0)
                    {
                        totalLoss += pl;
                    }
                    else
                    {
                        totalProfit += pl;
                    }

                    // Games Report
                    GamesReport objgame = new GamesReport()
                    {
                        TotalBets = totalBets,
                        GameName = gameName,
                        Providername = providerName
                    };
                    listgamereport.Add(objgame);

                    // Profit Games Report
                    ProfitGamesReport profitGame = new ProfitGamesReport()
                    {
                        TotalBets = totalBets,
                        GameName = gameName,
                        Providername = providerName,
                        PL = Math.Round(Math.Abs(pl), 2)
                    };
                    listProfitGamesReport.Add(profitGame);

                    // Games Report Win by User
                    GamesReportWinbyUser winByUser = new GamesReportWinbyUser()
                    {
                        TotalBets = totalBets,
                        GameName = gameName,
                        Providername = providerName
                    };
                    listGamesReportWinbyUser.Add(winByUser);
                }

                SqlParameter[] param_ = new SqlParameter[]
               {
                    new SqlParameter("@From", From),
                    new SqlParameter("@To", To)
               };
                dttopgames = database.GetDatatableBySpWithParams("GetTopGamesUserwise", param_);

                var top10game = dttopgames.AsEnumerable().Take(10); 

                foreach (DataRow row in top10game)
                { 
                    GetTopGamesUserwise objtopgame = new GetTopGamesUserwise();
                    objtopgame.TotalBets = Convert.ToInt32(row["TotalBets"]);
                    objtopgame.GameName = row["GameName"].ToString();
                    objtopgame.ContactNo = row["ContactNo"].ToString();
                    objtopgame.Casino = row["Casino"].ToString();
                    objtopgame.TotalWinLoss = Math.Round(Convert.ToDecimal(row["TotalWinLoss"]), 2); 
                    listGetTopGamesUserwise.Add(objtopgame);
                }

                   

                ChartReport objchart = new ChartReport()
                {
                    Profit = totalProfit,
                    Loss = totalLoss,
                    Totalpl = Math.Round(Math.Abs(total), 2),
                    TotalBets = totalBetsforchart
                };
                listChartReport.Add(objchart);

                objreport.ChartReport = listChartReport;

                // Sorting and selecting top records after populating lists
                objreport.GamesReport = listgamereport.OrderByDescending(g => g.TotalBets).Take(10).ToList();
                objreport.ProfitGamesReport = listProfitGamesReport.Take(10).ToList();
                objreport.GamesReportWinbyUser = listGamesReportWinbyUser.Skip(Math.Max(0, listGamesReportWinbyUser.Count - 10)).Take(10).ToList();
                objreport.GetTopGamesUserwise = listGetTopGamesUserwise;

            }
            catch (Exception)
            {
                throw;
            }

            return objreport;
        }

        public List<GetTopGamesUserwise> GetTopGamesUserwise(DateTime? From, DateTime? To)
        {
            List<GetTopGamesUserwise> list = new List<GetTopGamesUserwise>();

            try
            {
                int websiteID;
                int userID = _commonService.GetLoginUserID(out websiteID);
                 
                DataTable dt = new DataTable();

                SqlParameter[] param = new SqlParameter[]
                {
                    new SqlParameter("@From", From),
                    new SqlParameter("@To", To)
                };

                dt = database.GetDatatableBySpWithParams("GetTopGamesUserwise", param); 

                foreach (DataRow row in dt.Rows)
                {
                    GetTopGamesUserwise objgame = new GetTopGamesUserwise();
                    objgame.TotalBets = Convert.ToInt32(row["TotalBets"]);
                    objgame.GameName = row["GameName"].ToString();
                    objgame.ContactNo = row["ContactNo"].ToString(); 
                    objgame.Casino = row["Casino"].ToString(); 
                    objgame.TotalWinLoss = Math.Round(Convert.ToDecimal(row["TotalWinLoss"]), 2);
                    list.Add(objgame);
                }

            }
            catch (Exception)
            {
                throw;
            }

            return list;
        }
    }
}
