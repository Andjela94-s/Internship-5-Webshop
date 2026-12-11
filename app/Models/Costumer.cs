namespace WebshopApp.Models
{
    public class  Costumer : BaseEntity
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

        public string FullName => $"{Name} {LastName}";

        public Costumer(int id, string name, string lastName, string email) : base(id)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty or whitespace.");
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                throw new ArgumentException("Last name cannot be empty or whitespace.");
            }
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new ArgumentException("Email must be a valid email address.");
            }
            Name = name.Trim();
            LastName = lastName.Trim();
            Email = email.Trim();
        }
        protected override string Describe()
        {
            return $"[{Id}] {FullName} | {Email}";
        }
    }
}