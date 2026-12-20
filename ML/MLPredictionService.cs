using System.Diagnostics;
using System.Text.Json;

namespace VetClinic.ML;

public sealed class MLPredictionResult
{
    public string Disease { get; set; } = string.Empty;
    public double Score { get; set; }
}

public sealed class MLPredictionService
{
    public async Task<List<MLPredictionResult>> PredictAsync(
        Dictionary<string, object?> modelInput,
        CancellationToken cancellationToken = default)
    {
        string mlFolder = Path.Combine(AppContext.BaseDirectory, "ML");
        string scriptPath = Path.Combine(mlFolder, "predict.py");
        string modelPath = Path.Combine(mlFolder, "vetclinic_model.pkl");

        if (!File.Exists(scriptPath))
            throw new FileNotFoundException("ML/predict.py was not found in the application output folder.", scriptPath);

        if (!File.Exists(modelPath))
            throw new FileNotFoundException(
                "ML/vetclinic_model.pkl was not found. Copy your trained model into the project's ML folder.",
                modelPath);

        var startInfo = new ProcessStartInfo
        {
            FileName = "python",
            Arguments = $"\"{scriptPath}\"",
            WorkingDirectory = mlFolder,
            UseShellExecute = false,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();

        string jsonInput = JsonSerializer.Serialize(modelInput);
        await process.StandardInput.WriteAsync(jsonInput);
        process.StandardInput.Close();

        Task<string> outputTask = process.StandardOutput.ReadToEndAsync(cancellationToken);
        Task<string> errorTask = process.StandardError.ReadToEndAsync(cancellationToken);

        await process.WaitForExitAsync(cancellationToken);

        string output = await outputTask;
        string error = await errorTask;

        if (process.ExitCode != 0)
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(error) ? "The Python prediction process failed." : error.Trim());

        var results = JsonSerializer.Deserialize<List<MLPredictionResult>>(
            output,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return results ?? new List<MLPredictionResult>();
    }
}
