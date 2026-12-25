using System.ComponentModel.DataAnnotations;

public class Expense
{
    public int ID { get; set; }

    [Required, StringLength(100)]
    public string Description { get; set; } = "";

    [Range(0,1000000)]
    public decimal Amount { get; set; }

    [DataType(DataType.Date)]
    public DateTime date { get; set; }

    [Required]
    public string Category { get; set; } = "";
}