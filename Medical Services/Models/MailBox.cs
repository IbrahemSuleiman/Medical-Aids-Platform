using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace Medical_Services.Models
{
    public class MailBox
    {
        public int Id { get; set; }
        [DisplayName("نص الرسالة")]
        public string Message { get; set; }
        [DisplayName("العنوان")]
        public string Subject { get; set; }       
        [DisplayName("بصمة زمنية")]
        public string TimeStamp { get; set; }
        [DisplayName("المرسل")]

        public string SenderID { get; set; }
        [DisplayName("المستقبل")]
        public string TargetID { get; set; }
    }
}