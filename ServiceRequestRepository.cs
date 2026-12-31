namespace ServiceRequestManagementSystem
{
    public class ServiceRequestRepository
    {
        private readonly List<ServiceRequest> requests = new();

        public  void Add(ServiceRequest request)
        {
            requests.Add(request);
        }

        public void Remove(ServiceRequest request)
        {
            requests.Remove(request);
        }

        public void UpdateStatus(ServiceRequest request, RequestStatus status)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (!requests.Contains(request))
            {
                throw new InvalidOperationException(
                    $"Service request with ID {request.Id} was not found.");
            }

            request.Status = status;
        }

        public ServiceRequest? GetByPriority(RequestPriority priority)
        {
            return requests.FirstOrDefault(r => r.Priority == priority);
        }

        public ServiceRequest? GetById(int id)
        {
            return requests.FirstOrDefault(
                r => r.Id == id);
        }

        public void ReplaceAll(IEnumerable<ServiceRequest> loadedRequests)
        {
            requests.Clear();

            requests.AddRange(loadedRequests);
        }

        public IReadOnlyList<ServiceRequest> GetByStatus(RequestStatus status)
        {
            return requests
                .Where(r => r.Status == status)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<ServiceRequest> FilterByPriority(RequestPriority priority)
        {
            return requests
                .Where(r => r.Priority == priority)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<ServiceRequest> GetAll()
        {
            return requests.AsReadOnly();
        }
    }
}
