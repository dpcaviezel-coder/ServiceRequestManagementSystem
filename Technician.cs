namespace ServiceRequestManagementSystem
{
    public class Technician
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }

        public Technician(
            int id, 
            string name, 
            string department) 
        {
            Id = id;
            Name = name;
            Department = department;
        }
    }
}
