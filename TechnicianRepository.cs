namespace ServiceRequestManagementSystem
{
    public class TechnicianRepository
    {
        private readonly List<Technician> technicians = new();

        public void AddTechnician(Technician technician)
        {
            technicians.Add(technician);
        }

        public void RemoveTechnician(Technician technician)
        {
            technicians.Remove(technician);
        }


        public void UpdateTechnicians(
            int id,
            string newName,
            string newDepartment)
            {   
            Technician? technician = GetTechnicianById(id);

            if (technician == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            technician.Name = newName;
            technician.Department = newDepartment;
        }

        public Technician? GetTechnicianById(int id)
        {
            return technicians.FirstOrDefault(t => t.Id == id);
        }

        public IReadOnlyList<Technician> GetAllTechnicians()
        {
            return technicians.AsReadOnly();
        }
    }
}


