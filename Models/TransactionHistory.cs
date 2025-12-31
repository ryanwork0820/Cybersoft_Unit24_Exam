using System.ComponentModel.DataAnnotations;

public class TransactionHistory
{
    public string Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public double Amount { get; set; }
}
