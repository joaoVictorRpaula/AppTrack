using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public class SupportEmail
    {
        public int Id {  get; set; }
        public string Email { get; set; }
        public int IdApp { get; set; }
        public App App { get; set; }
    }
}
