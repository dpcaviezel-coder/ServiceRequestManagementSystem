namespace ServiceRequestManagementSystem
{
    public class ServiceRequest
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Customer Customer { get; set; }
        public Technician? Technician { get; set; }
        public RequestPriority Priority { get; set; }
        public RequestStatus Status { get; set; }

        public ServiceRequest(
            int id, 
            string title, 
            string description, 
            Customer customer, 
            Technician technician, 
            RequestPriority priority, 
            RequestStatus status)
        {
            Id = id;
            Title = title;
            Description = description;
            Customer = customer;
            Technician = technician;
            Priority = priority;
            Status = status;
        }
    }
}
