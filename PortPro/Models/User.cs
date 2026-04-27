namespace PortPro.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Specialization { get; set; }
        public string Experience { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        public string Initials => $"{FirstName?[0]}{LastName?[0]}".ToUpper();
    }
}