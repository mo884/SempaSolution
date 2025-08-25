namespace SempSolution.DAL.Entities
{
    public class User
    {
        public User(string name, int age, string createdBy, string imagePath)
        {
            Name=name;
            Age=age;
            CreatedBy=createdBy;
            CreatedOn = DateTime.Now;
            ImagePath=imagePath;
        }

        public int Id { get;private set; }
        public string Name { get; private set; }
        public int Age { get; private set; }
        public string ImagePath { get; private set; }
        public string CreatedBy { get; private set; }//Identity
        public DateTime CreatedOn { get; private set; }
        public bool? IsDeleted { get; private set; }
        public DateTime? DeletedOn { get; private set; }
        public string? ModifiedBy { get; private set; }//Identity
        public DateTime? ModifiedOn { get; private set; }

        public bool Update(string modifierUser , string name , int age)
        {
            if(string.IsNullOrEmpty(modifierUser))
                return false;
            Name = name;
            Age = age;
            ModifiedOn= DateTime.Now;
            ModifiedBy = modifierUser;
            return true;
        }
        public bool ToggelStatus(string DeletedUser)
        {
         
            if (string.IsNullOrEmpty(DeletedUser))
                return false;
            IsDeleted = !IsDeleted;
            DeletedOn = DateTime.Now;
            return true;
        }
    }
}
