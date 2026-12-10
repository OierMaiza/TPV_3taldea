using System;
using System.Collections.Generic;
using System.Text;

namespace TPV.Modeloak
{
        public class ApiError
        {
            public string Status { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public int Code { get; set; }
            public string Message { get; set; } = string.Empty;
            public string? Detail { get; set; }
        }
}
