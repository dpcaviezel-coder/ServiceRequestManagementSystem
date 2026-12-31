namespace ServiceRequestManagementSystem
{
    public class ServiceRequestManager
    {
        private readonly ServiceRequestRepository repository;

        public ServiceRequestManager(ServiceRequestRepository repository)
        {
            this.repository = repository;
        }

        public void CreateRequest(ServiceRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            repository.Add(request);
        }

        public void RemoveRequest(ServiceRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            repository.Remove(request);
        }

        public void UpdateRequestStatus(ServiceRequest request, RequestStatus status)
        {
            ArgumentNullException.ThrowIfNull(request);

            repository.UpdateStatus(request, status);
        }

        public void AssignTechnician(
            ServiceRequest request,
            Technician technician)
        {

            ArgumentNullException.ThrowIfNull(request);
            ArgumentNullException.ThrowIfNull(technician);

            ServiceRequest? existingRequest =
                repository.GetById(request.Id);

            if (existingRequest == null)
            {
                throw new InvalidOperationException(
                    $"Service Request with ID {request.Id} was not found.");
            }

            existingRequest.Technician = technician;

            existingRequest.Status = RequestStatus.Assigned;
        }


        public ServiceRequest? SearchRequestById(int id)
        {
            if (id <= 0)
            {
                return null;
            }

            return repository.GetById(id);
        }

        public IReadOnlyList<ServiceRequest> GetRequestsByPriority(RequestPriority priority)
        {
            var requests = repository.FilterByPriority(priority);
            if (requests == null)
            {
                return Array.Empty<ServiceRequest>();
            }

            return requests;
        }

        public int GetTotalRequests()
        {
            return repository.GetAll().Count;
        }
    }
}
