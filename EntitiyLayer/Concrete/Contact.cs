using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntitiyLayer.Concrete
{
    public class Contact
    {
        [Key]
        public int ContacID { get; set; }

        [StringLength(50)]
        public string UserName { get; set; }
    

        [StringLength(50)]
        public string UserEmail { get; set; }
        
        [StringLength(50)]
        public string Subject { get; set; }

        public DateTime ConteactDate { get; set; }
        public string Message { get; set; }

        public bool ContactStatus { get; set; }
     
        public bool draftsstatus { get; set; }  
        public string ReceverMail { get; set; }
    }
}
