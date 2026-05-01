using System.Runtime.Serialization;

namespace ERP.Models
{

    public class DashboardReport
    {
        public List<GamesReport> GamesReport { get; set; }
        public List<GamesReportWinbyUser> GamesReportWinbyUser { get; set; }
        public List<ProfitGamesReport> ProfitGamesReport { get; set; } 
        public List<ChartReport> ChartReport { get; set; } 
        public List<GetTopGamesUserwise> GetTopGamesUserwise { get; set; } 

    }


    public class GetTopGamesUserwise
    {
        public string ContactNo { get; set; } 
        public string Casino { get; set; }
        public string GameName { get; set; }
        public int TotalBets { get; set; } 
        public decimal TotalWinLoss { get; set; }
    }

    public class GamesReport
    {
        public string Providername { get; set; }
        public string GameName { get; set; }
        public int TotalBets { get; set; }
    }
    public class GamesReportWinbyUser
    {
        public string Providername { get; set; }
        public string GameName { get; set; }
        public int TotalBets { get; set; }
    }

    public class ProfitGamesReport
    {
        public string Providername { get; set; }
        public string GameName { get; set; }
        public int TotalBets { get; set; }
        public decimal? PL { get; set; }
    }

    public class DashboardInfo
    {
        public int RowNo { get; set; }
        public int ID { get; set; }
        public string? UserTitle { get; set; }
        public decimal Deposit { get; set; }
        public int NoOfDeposit { get; set; }
        public decimal Bonus { get; set; }
        public int NoOfBonus { get; set; }
        public decimal Withdraw { get; set; }
        public int NoOfwithdraw { get; set; }
        public decimal BonusReversal { get; set; }
        public int NoOfBonusReversal { get; set; }
    }

    public class DashboardftdInfo
    {
        public string? Franchise { get; set; }
        public decimal Deposits { get; set; }
        public int NoOfDeposits { get; set; }
        public decimal Withdrawal { get; set; }
        public int NoOfWithDrawal { get; set; }
    }

    public class DashboardTopstates
    {
        public string? Username { get; set; }
        public string? Franchise { get; set; }
        public decimal Amount { get; set; }
        public string? Type { get; set; }
    }

    [DataContract]
    public class DataPoint
    {
        public DataPoint(string label, decimal? y)
        {
            this.Label = label;
            this.Y = y;
        }

        //Explicitly setting the name to be used while serializing to JSON.
        [DataMember(Name = "label")]
        public string Label = "";

        //Explicitly setting the name to be used while serializing to JSON.
        [DataMember(Name = "y")]
        public Nullable<decimal> Y = null;
    }

    public class ChartReport
    {
        public decimal Totalpl { get; set; }
        public int TotalBets { get; set; } 
        public decimal Profit { get; set; } 
        public decimal Loss { get; set; }
    }


}
