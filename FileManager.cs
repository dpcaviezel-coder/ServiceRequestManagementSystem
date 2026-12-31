using System.Text.Json;

namespace ServiceRequestManagementSystem
{
    public class FileManager
    {
        private readonly ServiceRequestRepository repository;

        private readonly string filePath = "service_requests.json";

        public FileManager(ServiceRequestRepository repository)
        {
            this.repository = repository;
        }

        public void SaveRequests()
        {
            try
            {
                string json = JsonSerializer.Serialize(
                    repository.GetAll(),
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

                File.WriteAllText(filePath, json);

                Console.WriteLine("Service Requests saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving requests: {ex.Message}");
            }
        }

        public void LoadRequests()
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                List<ServiceRequest> loadedRequests =
                    JsonSerializer.Deserialize<List<ServiceRequest>>(json)
                    ?? new List<ServiceRequest>();

                foreach (ServiceRequest request in loadedRequests)
                {
                    repository.Add(request);
                }

                Console.WriteLine("Service Requests loaded successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading requests: {ex.Message}");
            }
        }
    }
}


