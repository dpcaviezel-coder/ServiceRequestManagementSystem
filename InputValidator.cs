namespace ServiceRequestManagementSystem
{
    public static class InputValidator
        {
            public static bool TryReadPositiveInt(out int number)
            {
                string? input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be blank.");
                    number = 0;
                    return false;
                }

                if (!int.TryParse(input, out number))
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    return false;
                }

                if (number <= 0)
                {
                    Console.WriteLine("Invalid input. Number must be greater than zero.");
                    return false;
                }

                return true;
            }
        }
    }



