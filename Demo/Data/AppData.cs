using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Data
{
    public static class AppData
    {
        public static DemoEntities Context = new DemoEntities();

        public static user CurrentUser;

        public static string GetRoleName(int? roleId)
        {
            if (roleId == null)
                return "";

            var role = Context.role.FirstOrDefault(x => x.id == roleId);

            return role != null ? role.title : "";
        }

        public static bool IsAdmin =>
            CurrentUser != null && CurrentUser.id_role == 1;

        public static bool IsManager =>
            CurrentUser != null && CurrentUser.id_role == 2;

        public static bool IsClient =>
            CurrentUser != null && CurrentUser.id_role == 3;

        public static bool IsGuest =>
            CurrentUser == null;
    }

}
