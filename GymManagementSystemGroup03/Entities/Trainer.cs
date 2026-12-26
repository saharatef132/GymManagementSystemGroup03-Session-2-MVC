namespace GymManagementSystemGroup03.Entities
{
    using GymManagementSystemGroup03.Entities.Enums;
    public class Trainer :GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialties { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
