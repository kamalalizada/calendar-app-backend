using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Dto;
public class EntryDto
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Type { get; set; } = "";
    public string Note { get; set; } = "";
    public DateTime Date { get; set; }
    public int[] CategoryIds { get; set; } = new int[0];
}
