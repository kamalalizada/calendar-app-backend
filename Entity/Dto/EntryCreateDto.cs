using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity.Dto;
public class EntryCreateDto
{
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;
    public string Type { get; set; }
    public string? Note { get; set; }
    public List<int> CategoryIds { get; set; } = new();
}
