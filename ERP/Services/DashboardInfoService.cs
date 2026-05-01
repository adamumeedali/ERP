using ERP.Models;
using System.Data;

namespace ERP.Services
{
    public interface DashboardInfoService
    {
        public List<DashboardInfo> GetDashboardData(DateTime From, DateTime To);
        public List<DashboardftdInfo> GetFTDData(DateTime From, DateTime To);
        public List<DashboardTopstates> GetTopstates(DateTime From, DateTime To); 
        public List<GamesReport> TopGames(DateTime? From, DateTime? To);  
        public List<ProfitGamesReport> TopProfitableGames(DateTime? From, DateTime? To); 
        public List<GamesReportWinbyUser> TopWinningGamesByUser(DateTime? From, DateTime? To); 
        public List<GetTopGamesUserwise> GetTopGamesUserwise(DateTime? From, DateTime? To);
        public DashboardReport DashboardReport(DateTime? From, DateTime? To); 
    }
}
