using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using InventoryPro.DataAccess;

namespace InventoryPro.Models
{
    public class Response
    {
        public int StatusCode { get; set; }
        public string Result { get; set; }
        public object  ResultSet { get; set; }
    }
}