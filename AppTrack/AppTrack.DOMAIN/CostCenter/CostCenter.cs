using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public class CostCenter
    {
        public virtual int Id { get; set; }
        public virtual string CostCenterCode { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public IList<App>? App { get; set; }
    }
}
