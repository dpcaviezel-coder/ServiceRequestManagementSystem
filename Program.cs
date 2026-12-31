using System;
using System.Linq;

namespace ServiceRequestManagementSystem
{
    internal class Program
    {
        static void Main()
        {
            ServiceRequestRepository repository = new();
            ServiceRequestManager manager = new(repository);

            CustomerRepository customerRepository = new();
            TechnicianRepository technicianRepository = new();

            FileManager fileManager = new(repository);

            fileManager.LoadRequests();

            // Register customers and technicians from saved requests
            // so they can be selected again during this session.
            foreach (ServiceRequest request in repository.GetAll())
            {
                if (request.Customer != null &&
                    customerRepository.GetCustomerById(request.Customer.Id) == null)
                {
                    customerRepository.AddCustomer(request.Customer);
                }

                if (request.Technician != null &&
                    technicianRepository.GetTechnicianById(request.Technician.Id) == null)
                {
                    technicianRepository.AddTechnician(request.Technician);
                }
            }

            Console.WriteLine(
                "Welcome to the Service Request Management System!");

            bool running = true;

            while (running)
            {
                DisplayMenu();

                Console.Write("Please make a selection: ");

                if (!int.TryParse(Console.ReadLine(), out int selection) ||
                    selection < 1 || selection > 10)
                {
                    Console.WriteLine(
                        "Please enter a number between 1 and 10.");
                    continue;
                }

                switch (selection)
                {
                    case 1:
                        CreateServiceRequest(
                            manager,
                            customerRepository,
                            technicianRepository);
                        break;

                    case 2:
                        RemoveServiceRequest(manager);
                        break;

                    case 3:
                        UpdateStatus(manager);
                        break;

                    case 4:
                        AssignTechnician(
                            manager,
                            technicianRepository);
                        break;

                    case 5:
                        SearchServiceRequest(manager);
                        break;

                    case 6:
                        DisplayRequests(repository.GetAll());
                        break;

                    case 7:
                        FilterByStatus(repository);
                        break;

                    case 8:
                        FilterByPriority(repository);
                        break;

                    case 9:
                        DisplayStatistics(repository);
                        break;

                    case 10:
                        fileManager.SaveRequests();
                        running = false;
                        break;
                }
            }

            Console.WriteLine("Goodbye!");
        }

        static void DisplayMenu()
        {
            Console.WriteLine(
                "\n==== SERVICE REQUEST MANAGEMENT ====");

            Console.WriteLine("1. Create Service Request");
            Console.WriteLine("2. Remove Service Request");
            Console.WriteLine("3. Update Request Status");
            Console.WriteLine("4. Assign Technician");
            Console.WriteLine("5. Search Request");
            Console.WriteLine("6. View All Requests");
            Console.WriteLine("7. Filter Requests by Status");
            Console.WriteLine("8. Filter Requests by Priority");
            Console.WriteLine("9. Display Request Statistics");
            Console.WriteLine("10. Exit");

            Console.WriteLine("====================================\n");
        }

        static void CreateServiceRequest(
            ServiceRequestManager manager,
            CustomerRepository customerRepository,
            TechnicianRepository technicianRepository)
        {
            Console.WriteLine("\n==== CREATE SERVICE REQUEST ====");

            int id = ReadPositiveInt("Enter Request ID: ");

            if (manager.SearchRequestById(id) != null)
            {
                Console.WriteLine("A request with that ID already exists.");
                return;
            }

            string title = ReadRequiredString("Enter Title: ");
            string description = ReadRequiredString("Enter Description: ");

            Customer customer = SelectCustomer(customerRepository);

            Technician? technician =
                SelectTechnician(technicianRepository);

            RequestPriority priority =
                ReadEnum<RequestPriority>("Select Priority:");

            // New requests begin as Open or Assigned.
            RequestStatus status = technician == null
                ? RequestStatus.Open
                : RequestStatus.Assigned;

            ServiceRequest request = new(
                id,
                title,
                description,
                customer,
                technician!,
                priority,
                status);

            try
            {
                manager.CreateRequest(request);

                Console.WriteLine(
                    "Service Request created successfully.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        static Customer SelectCustomer(
            CustomerRepository repository)
        {
            while (true)
            {
                Console.WriteLine("\n==== CUSTOMER SELECTION ====");
                Console.WriteLine("1. Select Existing Customer");
                Console.WriteLine("2. Create New Customer");

                int choice = ReadPositiveInt("Choice: ");

                switch (choice)
                {
                    case 1:
                        {
                            int id = ReadPositiveInt("Customer ID: ");

                            Customer? customer =
                                repository.GetCustomerById(id);

                            if (customer != null)
                            {
                                return customer;
                            }

                            Console.WriteLine("Customer not found.");
                            break;
                        }

                    case 2:
                        {
                            int id = ReadPositiveInt("New Customer ID: ");

                            if (repository.GetCustomerById(id) != null)
                            {
                                Console.WriteLine(
                                    "Customer ID already exists.");
                                break;
                            }

                            string name =
                                ReadRequiredString("Customer Name: ");

                            string email =
                                ReadRequiredString("Customer Email: ");

                            Customer customer =
                                new(id, name, email);

                            repository.AddCustomer(customer);

                            Console.WriteLine(
                                "Customer created successfully.");

                            return customer;
                        }

                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }
            }
        }

        static Technician? SelectTechnician(
            TechnicianRepository repository)
        {
            while (true)
            {
                Console.WriteLine("\n==== TECHNICIAN SELECTION ====");
                Console.WriteLine("1. Select Existing Technician");
                Console.WriteLine("2. Create New Technician");
                Console.WriteLine("3. Leave Unassigned");

                int choice = ReadPositiveInt("Choice: ");

                switch (choice)
                {
                    case 1:
                        {
                            int id = ReadPositiveInt("Technician ID: ");

                            Technician? technician =
                                repository.GetTechnicianById(id);

                            if (technician != null)
                            {
                                return technician;
                            }

                            Console.WriteLine("Technician not found.");
                            break;
                        }

                    case 2:
                        {
                            int id = ReadPositiveInt("New Technician ID: ");

                            if (repository.GetTechnicianById(id) != null)
                            {
                                Console.WriteLine(
                                    "Technician ID already exists.");
                                break;
                            }

                            string name =
                                ReadRequiredString("Technician Name: ");

                            string department =
                                ReadRequiredString("Department: ");

                            Technician technician =
                                new(id, name, department);

                            repository.AddTechnician(technician);

                            Console.WriteLine(
                                "Technician created successfully.");

                            return technician;
                        }

                    case 3:
                        return null;

                    default:
                        Console.WriteLine("Invalid selection.");
                        break;
                }
            }
        }

        static void RemoveServiceRequest(
            ServiceRequestManager manager)
        {
            Console.WriteLine("\n==== REMOVE SERVICE REQUEST ====");

            int id = ReadPositiveInt("Request ID: ");

            ServiceRequest? request =
                manager.SearchRequestById(id);

            if (request == null)
            {
                Console.WriteLine("Service Request not found.");
                return;
            }

            manager.RemoveRequest(request);

            Console.WriteLine(
                "Service Request removed successfully.");
        }

        static void UpdateStatus(
            ServiceRequestManager manager)
        {
            Console.WriteLine("\n==== UPDATE REQUEST STATUS ====");

            int id = ReadPositiveInt("Request ID: ");

            ServiceRequest? request =
                manager.SearchRequestById(id);

            if (request == null)
            {
                Console.WriteLine("Service Request not found.");
                return;
            }

            RequestStatus status =
                ReadEnum<RequestStatus>("Select New Status:");

            manager.UpdateRequestStatus(request, status);

            Console.WriteLine(
                "Service Request status updated successfully.");
        }

        static void AssignTechnician(
            ServiceRequestManager manager,
            TechnicianRepository technicianRepository)
        {
            Console.WriteLine("\n==== ASSIGN TECHNICIAN ====");

            int requestId = ReadPositiveInt("Request ID: ");

            ServiceRequest? request =
                manager.SearchRequestById(requestId);

            if (request == null)
            {
                Console.WriteLine("Service Request not found.");
                return;
            }

            // Reuse the technician selection workflow.
            Technician? technician =
                SelectTechnician(technicianRepository);

            if (technician == null)
            {
                Console.WriteLine("No technician assigned.");
                return;
            }

            manager.AssignTechnician(request, technician);

            Console.WriteLine(
                $"{technician.Name} assigned to request {request.Id}.");
        }

        static void SearchServiceRequest(
            ServiceRequestManager manager)
        {
            Console.WriteLine("\n==== SEARCH SERVICE REQUEST ====");

            int id = ReadPositiveInt("Request ID: ");

            ServiceRequest? request =
                manager.SearchRequestById(id);

            if (request == null)
            {
                Console.WriteLine("Service Request not found.");
                return;
            }

            DisplayRequest(request);
        }

        static void DisplayRequest(ServiceRequest request)
        {
            Console.WriteLine("\n===== SERVICE REQUEST DETAILS =====");

            Console.WriteLine($"Request ID: {request.Id}");
            Console.WriteLine($"Title: {request.Title}");
            Console.WriteLine($"Description: {request.Description}");

            Console.WriteLine("\nCustomer Information:");

            Console.WriteLine(
                $"Customer ID: {request.Customer.Id}");

            Console.WriteLine(
                $"Customer Name: {request.Customer.Name}");

            Console.WriteLine(
                $"Customer Email: {request.Customer.Email}");

            Console.WriteLine("\nTechnician Information:");

            if (request.Technician != null)
            {
                Console.WriteLine(
                    $"Technician ID: {request.Technician.Id}");

                Console.WriteLine(
                    $"Technician Name: {request.Technician.Name}");

                Console.WriteLine(
                    $"Department: {request.Technician.Department}");
            }
            else
            {
                Console.WriteLine("Unassigned");
            }

            Console.WriteLine($"\nPriority: {request.Priority}");
            Console.WriteLine($"Status: {request.Status}");

            Console.WriteLine("===================================");
        }

        static void DisplayRequests(
            IReadOnlyList<ServiceRequest> requests)
        {
            Console.WriteLine("\n==== SERVICE REQUESTS ====");

            if (requests.Count == 0)
            {
                Console.WriteLine("No Service Requests found.");
                return;
            }

            foreach (ServiceRequest request in requests)
            {
                DisplayRequest(request);
            }
        }

        static void FilterByStatus(
            ServiceRequestRepository repository)
        {
            RequestStatus status =
                ReadEnum<RequestStatus>("Select Status:");

            IReadOnlyList<ServiceRequest> requests =
                repository.GetByStatus(status);

            DisplayRequests(requests);
        }

        static void FilterByPriority(
            ServiceRequestRepository repository)
        {
            RequestPriority priority =
                ReadEnum<RequestPriority>("Select Priority:");

            IReadOnlyList<ServiceRequest> requests =
                repository.FilterByPriority(priority);

            DisplayRequests(requests);
        }

        static void DisplayStatistics(
            ServiceRequestRepository repository)
        {
            Console.WriteLine(
                "\n==== SERVICE REQUEST STATISTICS ====");

            IReadOnlyList<ServiceRequest> requests =
                repository.GetAll();

            Console.WriteLine(
                $"Total Requests: {requests.Count}");

            Console.WriteLine("\nRequests by Status:");

            foreach (RequestStatus status
                     in Enum.GetValues<RequestStatus>())
            {
                int count =
                    requests.Count(r => r.Status == status);

                Console.WriteLine($"{status}: {count}");
            }

            Console.WriteLine("\nRequests by Priority:");

            foreach (RequestPriority priority
                     in Enum.GetValues<RequestPriority>())
            {
                int count =
                    requests.Count(r => r.Priority == priority);

                Console.WriteLine($"{priority}: {count}");
            }

            Console.WriteLine("====================================");
        }

        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                if (InputValidator.TryReadPositiveInt(out int number))
                {
                    return number;
                }
            }
        }

        static string ReadRequiredString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);

                string input = Console.ReadLine() ?? "";

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine(
                    "Input cannot be blank. Please try again.");
            }
        }

        static T ReadEnum<T>(string prompt)
            where T : struct, Enum
        {
            while (true)
            {
                Console.WriteLine($"\n{prompt}");

                foreach (T value in Enum.GetValues<T>())
                {
                    Console.WriteLine(
                        $"{Convert.ToInt32(value)}. {value}");
                }

                Console.Write("Choice: ");

                if (int.TryParse(Console.ReadLine(), out int number) &&
                    Enum.IsDefined(typeof(T), number))
                {
                    return (T)Enum.ToObject(typeof(T), number);
                }

                Console.WriteLine(
                    "Invalid selection. Please try again.");
            }
        }
    }
}