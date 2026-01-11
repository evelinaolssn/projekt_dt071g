using System;
using System.Globalization;

// Main program where user interacts with the workout log
class Program
{
    static void Main()
    {
        // Create service that handles saving and loading workouts
        var service = new WorkoutService();

        Console.Clear();
        Console.Write("Enter your name: ");
        string? userName = Console.ReadLine();

        // If no name is entered, use default name
        if (string.IsNullOrWhiteSpace(userName))
            userName = "User";

        userName = userName.Trim();

        // Main menu loop
        while (true)
        {
            Console.Clear();
            Console.WriteLine($"Workout Log for {userName}\n");
            Console.WriteLine("1. Add new workout");
            Console.WriteLine("2. Show all workouts");
            Console.WriteLine("3. Remove workout");
            Console.WriteLine("X. Exit");
            Console.Write("\nSelect: ");
            string? choice = Console.ReadLine();

            // Exit program
            if (choice?.ToUpper() == "X")
                break;

            // Add new workout
            if (choice == "1")
            {
                Console.Clear();
                Console.WriteLine("Add Workout");

                // Ask for date and validate input
                Console.Write("Date (yyyy-mm-dd): ");
                DateTime date;
                while (!DateTime.TryParse(Console.ReadLine(), out date))
                {
                    Console.Write("Invalid date. Try again: ");
                }

                // Ask for workout type
                Console.Write("Type (e.g. Running, Gym, Yoga): ");
                string type = Console.ReadLine() ?? "";

                // Ask for duration and validate input
                Console.Write("Duration (minutes): ");
                int duration;
                while (!int.TryParse(Console.ReadLine(), out duration) || duration <= 0)
                {
                    Console.Write("Invalid number. Try again: ");
                }

                // Ask for comment that will be used for ML sentiment prediction
                Console.Write("Comment (how did it feel?): ");
                string comment = Console.ReadLine() ?? "";

                // Predict sentiment using ML model
                string sentiment = PredictSentiment(comment);

                // Create new workout entry
                var workout = new WorkoutEntry
                {
                    UserName = userName,
                    Date = date,
                    Type = type,
                    DurationMinutes = duration,
                    Comment = comment,
                    Sentiment = sentiment
                };

                // Save workout using service
                service.Add(workout);

                Console.WriteLine($"\nWorkout saved! Sentiment detected: {sentiment}");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }

            // Show all workouts for current user
            else if (choice == "2")
            {
                Console.Clear();
                Console.WriteLine($"=== All workouts for {userName} ===\n");

                // Only show workouts that belong to current user
                var workouts = service.GetAll().FindAll(w => w.UserName == userName);

                if (workouts.Count == 0)
                {
                    Console.WriteLine("No workouts found.\n");
                }
                else
                {
                    int count = 1;
                    foreach (var w in workouts)
                    {
                        Console.WriteLine($"{count++}. {w.Date.ToShortDateString()} - {w.Type} ({w.DurationMinutes} min)");
                        Console.WriteLine($"   Comment: {w.Comment}");
                        Console.WriteLine($"   Sentiment: {w.Sentiment}\n");
                    }
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }

            // Remove a workout
            else if (choice == "3")
            {
                Console.Clear();

                var workouts = service.GetAll().FindAll(w => w.UserName == userName);

                if (workouts.Count == 0)
                {
                    Console.WriteLine("No workouts to remove.");
                    Console.ReadLine();
                    continue;
                }

                // Show workouts with numbers
                for (int i = 0; i < workouts.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {workouts[i].Date.ToShortDateString()} - {workouts[i].Type}");
                }

                // Ask which workout to remove
                Console.Write("\nEnter number to remove: ");
                if (int.TryParse(Console.ReadLine(), out int removeIndex) &&
                    removeIndex > 0 && removeIndex <= workouts.Count)
                {
                    // Find correct index in full list and remove it
                    var globalIndex = service.GetAll().IndexOf(workouts[removeIndex - 1]);
                    service.RemoveAt(globalIndex);

                    Console.WriteLine("Workout removed.");
                }
                else
                {
                    Console.WriteLine("Invalid selection.");
                }

                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
            }
        }
    }

    // Uses ML model to predict if comment is positive or negative
    static string PredictSentiment(string text)
    {
        // Create model input from text
        var sample = new SampleClassification.ConsoleApp.SampleClassification.ModelInput
        {
            Col0 = text
        };

        // Run prediction
        var prediction = SampleClassification.ConsoleApp.SampleClassification.Predict(sample);

        // Convert label to readable result
        return prediction.PredictedLabel == 1 ? "Positive" : "Negative";
    }
}