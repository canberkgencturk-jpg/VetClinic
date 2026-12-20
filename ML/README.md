# VetClinic ML disease prediction

This folder connects the existing WinForms application to the trained scikit-learn model.

## Required model file

Copy the trained file named `vetclinic_model.pkl` into this folder:

`VetClinic/ML/vetclinic_model.pkl`

The model file is not included in this source change because it must be exported from the training notebook that produced the model.

## Python setup

Install Python 3.10+ and then run:

```powershell
python -m pip install -r ML/requirements.txt
```

Check that the command `python --version` works in the Visual Studio terminal.

## Model input

The current trained model uses four symptom columns (`Symptom_1` through `Symptom_4`). The form therefore accepts up to four symptoms. To support five symptoms, retrain the pipeline with a fifth symptom column first.

The supported animal labels are Dog, Cat, Cow, Horse, Sheep, Goat, Pig and Rabbit. The existing C# class `Cattle` is mapped to the model label `Cow`.

The model scores are not calibrated clinical probabilities. This feature is an experimental decision-support prototype, not a veterinary diagnosis.
