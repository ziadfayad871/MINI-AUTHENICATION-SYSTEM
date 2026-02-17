using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DataAccess.Models
{
    public class Edit
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string lastName { get; set; }
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}