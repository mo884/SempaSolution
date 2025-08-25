
namespace SempSolution.DAL.Repo.Impelementation
{
    public class UserRepo : IUserRepo
    {
        private readonly SempSolutionDbContext Db;
        public UserRepo()
        {
            Db= new();
        }
        public bool Create(User user)
        {
            try
            {
               var result =  Db.Users.Add(user);
                Db.SaveChanges();
                if(result.Entity.Id >0)
                   return true;
                return false;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool Delete(int userId)
        {
            try
            {
                var olduser = Db.Users.Where(a => a.Id == userId).FirstOrDefault();
                if (olduser != null)
                {
                    var result = olduser.ToggelStatus("Essam");
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public bool Edit(int UserId, User newUser)
        {
            try
            {
                var olduser = Db.Users.Where(a => a.Id == UserId).FirstOrDefault();
                if(olduser != null)
                {
                    var result=  olduser.Update("Essam",newUser.Name,newUser.Age);
                    if (result)
                    {
                        Db.SaveChanges();
                        return true;
                    }
                }
                return false;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public User GetById(int UserId)
        {
            try
            {
                var user = Db.Users.Where(a => a.Id == UserId).FirstOrDefault();
                return user;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public List<User> GetUsers(Expression<Func<User ,bool>>? filter = null)
        {
            try
            {
                if(filter != null)
                {
                    var user = Db.Users.Where(filter).ToList();
                    return user;

                }
                else
                {
                    var user = Db.Users.ToList();
                    return user;
                }
               
            }
            catch (Exception)
            {

                throw;
            }
        }
    
    }
}
