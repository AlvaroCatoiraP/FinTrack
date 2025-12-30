using System;

namespace FinTrack.Models
{
    public class Expense
    {
        public int Id { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
        public string Label { get; set; } = "";
        public decimal Amount { get; set; }
    }
}
