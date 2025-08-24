using CorpPortal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CorpPortal.Utilities
{
    class ProfileInfo
    {
        public static void LoadProfile(List<string> userdata)
        {
            Profile.UserId = userdata[0];
            Profile.UserName = userdata[1];
            Profile.UserPhone = userdata[2];
            Profile.UserMail = "post@mail.ru";
            Profile.UserPosition = userdata[3];
            Profile.UserDepartment = userdata[4];
        }
    }
}
