using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppTrack.DOMAIN
{
    public class SupportEmail
    {
        public virtual int Id {  get; set; }
        public virtual string Email { get; set; }
        public virtual int IdApp { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public virtual App? App { get; set; }
    }
}
