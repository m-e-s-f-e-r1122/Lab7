using System.ComponentModel.DataAnnotations;

namespace Lab7.Models;

public class bookorder
{
    public int Id { get; set; }
    public string custname { get; set; }
    public int total { get; set; }

    [DataType(DataType.Date)]
    public DateTime orderdate { get; set; }
}
