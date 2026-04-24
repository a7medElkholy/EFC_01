using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFC_01.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Boolean IsActive { get; set; }

        public string Description { get; set; }
    }
}
