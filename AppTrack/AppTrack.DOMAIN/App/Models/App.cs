using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public class App
    {
        public virtual int Id { get; set; }
        public virtual string Name { get; set; }
        public virtual string Code { get; set; }
        public virtual int Status { get; set; }
        public virtual string InstallationLocation { get; set; }
        public virtual int IdCostCenter { get; set; }
        public virtual int IdDatabase { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public virtual IList<SupportEmail>? SupportEmail { get; set; }
        public CostCenter? CostCenter { get; set; }
        public Database? Database { get; set; }
    }
}
