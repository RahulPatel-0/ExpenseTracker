using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Dtos
{
    public class CreateExpenseRequest
    {
        public int CategoryId { get; set; }
        public decimal Amount { get; set; }
        public  DateTime ExpenseDate { get; set; }
        public string? Note { get; set; }
    }
    public class UpdateExpenseRequest
    {
        public int CategoryId { get; set; }
        public decimal Amount { get; set; }
        public DateTime ExpenseDate { get; set; }
        public string? Note { get; set; }
    }
}
