using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

// Service class that handles all logic for workouts
// (saving, loading, adding and removing workouts)
public class WorkoutService
{
    // List that stores all workouts in memory
    private List<WorkoutEntry> workouts = new List<WorkoutEntry>();

    // File where workouts are saved
    private string filePath = "workouts.json";

    // Constructor that loads saved workouts when program starts
    public WorkoutService()
    {
        LoadFromFile();
    }

    // Returns all workouts
    public List<WorkoutEntry> GetAll()
    {
        return workouts;
    }

    // Adds a new workout, predicts sentiment and saves to file
    public void Add(WorkoutEntry workout)
    {
        // Use ML model to predict if comment is positive or negative
        workout.Sentiment = PredictSentiment(workout.Comment);

        workouts.Add(workout);
        SaveToFile();
    }

    // Removes workout by index and saves changes
    public void RemoveAt(int index)
    {
        workouts.RemoveAt(index);
        SaveToFile();
    }

    // Checks if workout list is empty
    public bool IsEmpty()
    {
        return workouts.Count == 0;
    }

    // Saves all workouts to JSON file
    private void SaveToFile()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(workouts, options);
            File.WriteAllText(filePath, json);
        }
        catch
        {
            // If saving fails, program continues without crashing
        }
    }

    // Loads workouts from JSON file if it exists
    private void LoadFromFile()
    {
        if (!File.Exists(filePath))
            return;

        try
        {
            string json = File.ReadAllText(filePath);
            var loaded = JsonSerializer.Deserialize<List<WorkoutEntry>>(json);

            if (loaded != null)
                workouts = loaded;
        }
        catch
        {
            // If loading fails, start with empty list
            workouts = new List<WorkoutEntry>();
        }
    }

    // Uses ML.NET model to predict sentiment from text
    private static string PredictSentiment(string text)
    {
        // Create model input from comment text
        var sample = new SampleClassification.ConsoleApp.SampleClassification.ModelInput
        {
            Col0 = text
        };

        // Run prediction
        var prediction = SampleClassification.ConsoleApp.SampleClassification.Predict(sample);

        // Convert numeric label to readable text
        return prediction.PredictedLabel == 1 ? "Positive" : "Negative";
    }
}