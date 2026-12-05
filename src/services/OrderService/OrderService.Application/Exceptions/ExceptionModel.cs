using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderService.Application.Exceptions
{
    public class ExceptionModel : ErrorStatusCode
    {
        public string Error { get; set; }
        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
    public class ErrorStatusCode
    {
        public int StatusCode { get; set; }
    }
}
