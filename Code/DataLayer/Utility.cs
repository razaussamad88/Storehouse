using System;
using System.Linq;

namespace DataLayer
{
    public abstract class User : RepositoryManager
    {
        public static SysUser GetUser(string username)
        {
            SysUser user = null;

            lock (locker)
            {
                using (SystemContext dbContext = new SystemContext())
                {
                    try
                    {
                        EFTrick(dbContext);
                        user = (from x in dbContext.SysUser
                                where x.LoginID.ToLower().Equals(username)
                                select new SysUser()
                                {
                                    Name = x.Name,
                                    LoginID = x.LoginID
                                }).First();
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        dbContext.Configuration.AutoDetectChangesEnabled = true;
                        dbContext.Dispose();
                    }

                    return user;
                }
            }
        }
    }
}