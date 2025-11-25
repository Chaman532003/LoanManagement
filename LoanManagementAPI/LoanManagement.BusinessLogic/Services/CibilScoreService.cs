namespace LoanManagement.BusinessLogic.Services
{
    public class CibilScoreService
    {
        public (int score, string category) CalculateCibilScore(decimal monthlyIncome, string employmentType, double repaymentFactor)
        {
            int baseScore = 300;
            
            // Income component (max +300)
            int incomeScore = monthlyIncome switch
            {
                < 15000 => 0,
                >= 15000 and < 25000 => 50,
                >= 25000 and < 40000 => 100,
                >= 40000 and < 60000 => 150,
                >= 60000 and < 80000 => 200,
                >= 80000 and < 100000 => 250,
                _ => 300
            };
            
            // Employment component (max +100)
            int employmentScore = employmentType?.ToLower() switch
            {
                "government" => 100,
                "privatemnc" => 90,
                "privatelocal" => 80,
                "selfemployed" => 60,
                "freelancer" => 50,
                "student" => 20,
                "unemployed" => 0,
                _ => 30
            };
            
            // Repayment component (max +200)
            int repaymentScore = (int)(repaymentFactor * 200);
            
            // Calculate total and cap between 300-900
            int totalScore = baseScore + incomeScore + employmentScore + repaymentScore;
            totalScore = Math.Max(300, Math.Min(900, totalScore));
            
            // Determine category
            string category = totalScore switch
            {
                >= 750 => "Good",
                >= 600 => "Fair",
                _ => "Poor"
            };
            
            return (totalScore, category);
        }
    }
}
