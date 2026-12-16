namespace GlowUp.Models
{
    // Prevodi internih statusa na srpski za prikaz u admin delu
    public static class StatusLabels
    {
        public static string Payment(string status) => status switch
        {
            "Pending" => "Čeka uplatu",
            "Paid" => "Plaćeno",
            "StockIssue" => "Problem sa zalihama",
            _ => status
        };

        public static string Fulfillment(string status) => status switch
        {
            "New" => "Nova",
            "Preparing" => "U pripremi",
            "Ready" => "Spremna za slanje",
            "Shipped" => "Poslata",
            "Delivered" => "Isporučena",
            _ => status
        };

        public static string PaymentBadge(string status) => status switch
        {
            "Paid" => "bg-success",
            "Pending" => "bg-warning text-dark",
            _ => "bg-danger"
        };
    }
}
