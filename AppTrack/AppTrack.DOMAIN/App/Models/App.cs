using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public class App
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string CostCenter { get; set; }
        public bool Status { get; set; }
        public string Database { get; set; }
        public string InstallationLocation { get; set; }
        public IList<SupportEmail> SupportEmail { get; set; }
    }
}
