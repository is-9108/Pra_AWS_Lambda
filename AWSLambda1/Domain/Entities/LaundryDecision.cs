using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AWSLambda1.Domain.Entities
{
    public class LaundryDecision
    {
        public bool IsOk { get; set; }
        public string Message { get; set; } = string.Empty;

        public LaundryDecision(bool isRainy)
        {
            IsOk = !isRainy;
            Message = isRainy ? "洗濯NG" : "洗濯OK";
        }
    }
}
