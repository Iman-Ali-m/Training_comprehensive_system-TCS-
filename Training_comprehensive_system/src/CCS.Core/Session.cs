using System;
namespace CCS.Core
{
    public static class Session
    {
        public static User CurrentUser;
        public static event Action DataChanged;
        public static void NotifyDataChanged()
        {
            DataChanged?.Invoke();
        }
        public static bool HasPermission(string key)
        {
            if(CurrentUser==null)return false;
            if(CurrentUser.Role=="Admin")return true;
            if(string.IsNullOrEmpty(CurrentUser.Permissions))return false;
            var perms=CurrentUser.Permissions.Split(',');
            foreach(var p in perms)if(p.Trim()==key)return true;
            return false;
        }
    }
}