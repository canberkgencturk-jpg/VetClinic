using System.Drawing;
using System.Windows.Forms;
using System.Globalization;
using VetClinic.Animals;
using VetClinic.Animals.Mammals;

namespace VetClinic.ML;

public sealed class DiseasePredictionForm : Form
{
    private readonly List<Animal> _animals;
    private readonly MLPredictionService _predictionService = new();

    private readonly ComboBox _animalCombo = new();
    private readonly TextBox _breedText = new();
    private readonly NumericUpDown _ageInput = new();
    private readonly NumericUpDown _weightInput = new();
    private readonly ComboBox _genderCombo = new();
    private readonly TextBox _durationText = new();
    private readonly NumericUpDown _temperatureInput = new();
    private readonly NumericUpDown _heartRateInput = new();
    private readonly TextBox[] _symptomInputs = new TextBox[4];
    private readonly Dictionary<string, CheckBox> _flags = new();
    private readonly RichTextBox _resultBox = new();
    private readonly Button _predictButton = new();

    public DiseasePredictionForm(IEnumerable<Animal> animals)
    {
        _animals = animals.ToList();

        Text = "VetClinic - AI Disease Prediction";
        StartPosition = FormStartPosition.CenterParent;
        WindowState = FormWindowState.Maximized;
        Size = new Size(900, 820);
        MinimumSize = new Size(760, 650);

        BuildInterface();
        LoadAnimalSelection();
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(18),
            AutoScroll = true
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var heading = new Label
        {
            Text = "AI Disease Prediction",
            Font = new Font("Segoe UI", 19, FontStyle.Bold),
            AutoSize = true,
            ForeColor = Color.FromArgb(35, 48, 65),
            Margin = new Padding(0, 0, 0, 14)
        };
        root.Controls.Add(heading, 0, 0);

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(4),
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(fields, "Registered animal", _animalCombo);
        AddRow(fields, "Breed", _breedText);
        AddRow(fields, "Age (years)", _ageInput);
        AddRow(fields, "Weight (kg)", _weightInput);
        AddRow(fields, "Gender", _genderCombo);
        AddRow(fields, "Duration (e.g. 3 days)", _durationText);
        AddRow(fields, "Body temperature (°C)", _temperatureInput);
        AddRow(fields, "Heart rate (bpm)", _heartRateInput);

        _genderCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        _genderCombo.Items.AddRange(new object[] { "Male", "Female" });
        _genderCombo.SelectedIndex = 0;

        ConfigureNumber(_ageInput, 0, 100, 2);
        ConfigureNumber(_weightInput, 0, 100000, 2);
        ConfigureNumber(_temperatureInput, 0, 50, 1);
        ConfigureNumber(_heartRateInput, 0, 400, 0);

        for (int i = 0; i < _symptomInputs.Length; i++)
        {
            _symptomInputs[i] = new TextBox { Dock = DockStyle.Fill };
            AddRow(fields, $"Symptom {i + 1}", _symptomInputs[i]);
        }

        string[] flagNames =
        {
            "Appetite_Loss", "Vomiting", "Diarrhea", "Coughing",
            "Labored_Breathing", "Lameness", "Skin_Lesions",
            "Nasal_Discharge", "Eye_Discharge"
        };

        foreach (string name in flagNames)
        {
            var check = new CheckBox { Text = "Yes", AutoSize = true };
            _flags[name] = check;
            AddRow(fields, ToDisplayName(name), check);
        }

        root.Controls.Add(fields, 0, 1);

        var bottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0, 12, 0, 0)
        };
        bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bottom.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _predictButton.Text = "Predict possible diseases";
        _predictButton.Dock = DockStyle.Fill;
        _predictButton.Click += async (_, _) => await PredictAsync();
        bottom.Controls.Add(_predictButton, 0, 0);

        _resultBox.Dock = DockStyle.Fill;
        _resultBox.ReadOnly = true;
        _resultBox.Font = new Font("Segoe UI", 10);
        bottom.Controls.Add(_resultBox, 0, 1);

        var disclaimer = new Label
        {
            Text = "Experimental decision-support output only. It is not a veterinary diagnosis.",
            AutoSize = true,
            ForeColor = Color.DarkRed,
            Padding = new Padding(0, 8, 0, 0)
        };
        bottom.Controls.Add(disclaimer, 0, 2);

        root.Controls.Add(bottom, 0, 2);
        Controls.Add(root);

        _animalCombo.DropDownStyle = ComboBoxStyle.DropDownList;
        _animalCombo.SelectedIndexChanged += (_, _) => FillAnimalDefaults();
    }

    private static void AddRow(TableLayoutPanel panel, string label, Control control)
    {
        int row = panel.RowCount++;
        panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        panel.Controls.Add(new Label
        {
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, row);

        control.Dock = control is CheckBox ? DockStyle.Left : DockStyle.Fill;
        control.Margin = new Padding(3, 3, 3, 5);
        panel.Controls.Add(control, 1, row);
    }

    private static void ConfigureNumber(NumericUpDown input, decimal minimum, decimal maximum, int decimals)
    {
        input.Minimum = minimum;
        input.Maximum = maximum;
        input.DecimalPlaces = decimals;
        input.Increment = decimals == 0 ? 1 : 0.1M;
        input.Dock = DockStyle.Left;
        input.Width = 180;
    }

    private void LoadAnimalSelection()
    {
        foreach (Animal animal in _animals)
            _animalCombo.Items.Add(new AnimalOption(animal));

        if (_animalCombo.Items.Count > 0)
            _animalCombo.SelectedIndex = 0;
    }

    private void FillAnimalDefaults()
    {
        if (_animalCombo.SelectedItem is not AnimalOption option)
            return;

        Animal animal = option.Animal;
        _breedText.Text = animal is Dog dog ? dog.Breed : string.Empty;
        _ageInput.Value = Math.Clamp((decimal)animal.AgeMonths / 12M, _ageInput.Minimum, _ageInput.Maximum);
        _weightInput.Value = Math.Clamp((decimal)animal.WeightKg, _weightInput.Minimum, _weightInput.Maximum);

        string gender = animal.Gender.Trim();
        _genderCombo.SelectedItem = gender.Equals("Dişi", StringComparison.OrdinalIgnoreCase) ||
                                    gender.Equals("Female", StringComparison.OrdinalIgnoreCase)
            ? "Female" : "Male";
    }

    private async Task PredictAsync()
    {
        if (_animalCombo.SelectedItem is not AnimalOption option)
        {
            MessageBox.Show("Select a registered animal first.", "Missing animal",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_weightInput.Value <= 0 || _temperatureInput.Value <= 0 || _heartRateInput.Value <= 0)
        {
            MessageBox.Show("Enter valid weight, body temperature and heart rate values.", "Invalid measurements",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string[] symptoms = _symptomInputs.Select(x => x.Text.Trim()).ToArray();
        if (symptoms.All(string.IsNullOrWhiteSpace))
        {
            MessageBox.Show("Enter at least one symptom.", "Missing symptoms",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(_durationText.Text))
        {
            MessageBox.Show("Enter how long the symptoms have been present.", "Missing duration",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Animal animal = option.Animal;
        string animalType = GetModelAnimalType(animal);
        if (animalType == "Unsupported")
        {
            MessageBox.Show("The current model supports Dog, Cat, Cow, Horse, Sheep, Goat, Pig and Rabbit only.",
                "Unsupported animal type", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var row = new Dictionary<string, object?>
        {
            ["Animal_Type"] = animalType,
            ["Breed"] = string.IsNullOrWhiteSpace(_breedText.Text) ? "Unknown" : _breedText.Text.Trim(),
            ["Age"] = (double)_ageInput.Value,
            ["Gender"] = _genderCombo.SelectedItem?.ToString() ?? "Male",
            ["Weight"] = (double)_weightInput.Value,
            ["Symptom_1"] = ValueOrNo(symptoms[0]),
            ["Symptom_2"] = ValueOrNo(symptoms[1]),
            ["Symptom_3"] = ValueOrNo(symptoms[2]),
            ["Symptom_4"] = ValueOrNo(symptoms[3]),
            ["Duration"] = _durationText.Text.Trim(),
            ["Body_Temperature"] = (double)_temperatureInput.Value,
            ["Heart_Rate"] = (double)_heartRateInput.Value
        };

        foreach (var flag in _flags)
            row[flag.Key] = flag.Value.Checked ? "Yes" : "No";

        _predictButton.Enabled = false;
        _predictButton.Text = "Predicting...";
        _resultBox.Clear();

        try
        {
            List<MLPredictionResult> results = await _predictionService.PredictAsync(row);
            if (results.Count == 0)
            {
                _resultBox.Text = "The model did not return any predictions.";
                return;
            }

            _resultBox.AppendText("Possible diseases (ranked by model score):\n\n");
            for (int i = 0; i < results.Count; i++)
            {
                _resultBox.AppendText($"{i + 1}. {results[i].Disease}  —  {results[i].Score.ToString("F2", CultureInfo.InvariantCulture)}%\n");
            }

            _resultBox.AppendText("\nThese scores are model outputs, not calibrated medical probabilities.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Prediction error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _predictButton.Enabled = true;
            _predictButton.Text = "Predict possible diseases";
        }
    }

    private static string ValueOrNo(string value) =>
        string.IsNullOrWhiteSpace(value) ? "No" : value;

    private static string GetModelAnimalType(Animal animal) => animal switch
    {
        Dog => "Dog",
        Cat => "Cat",
        Cattle => "Cow",
        Horse => "Horse",
        Sheep => "Sheep",
        Goat => "Goat",
        Pig => "Pig",
        Rabbit => "Rabbit",
        _ => "Unsupported"
    };

    private static string ToDisplayName(string name) =>
        name.Replace('_', ' ');

    private sealed class AnimalOption
    {
        public Animal Animal { get; }
        public AnimalOption(Animal animal) => Animal = animal;
        public override string ToString() => $"#{Animal.PatientId} - {Animal.Name} ({Animal.GetType().Name})";
    }
}
