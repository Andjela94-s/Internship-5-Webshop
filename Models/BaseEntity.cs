namespace WebshopApp.Models
{
    public abstract class  BaseEntity
    {
        public int Id { get; }
        public DateTime CreatedAt { get; }
        public DateTime UpdatedAt { get; protected set; }

        protected BaseEntity()
        {
            if(Id < 0)
            {
                throw new ArgumentException("Id cannot be negative");
            }
            Id = Id;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }
        protected void MarkAsUpdated()
        {
            UpdatedAt = DateTime.UtcNow;
        }
    }
}