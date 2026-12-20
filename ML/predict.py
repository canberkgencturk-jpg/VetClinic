import json
import sys
from pathlib import Path

import joblib
import pandas as pd

FEATURES = [
    "Animal_Type", "Breed", "Age", "Gender", "Weight",
    "Symptom_1", "Symptom_2", "Symptom_3", "Symptom_4",
    "Duration", "Appetite_Loss", "Vomiting", "Diarrhea",
    "Coughing", "Labored_Breathing", "Lameness", "Skin_Lesions",
    "Nasal_Discharge", "Eye_Discharge", "Body_Temperature", "Heart_Rate"
]

def main():
    model_path = Path(__file__).resolve().parent / "vetclinic_model.pkl"
    if not model_path.exists():
        raise FileNotFoundError(
            f"Model file not found: {model_path}. Copy vetclinic_model.pkl into the ML folder."
        )

    payload = json.load(sys.stdin)
    row = {name: payload.get(name) for name in FEATURES}
    missing = [name for name, value in row.items() if value is None]
    if missing:
        raise ValueError("Missing model inputs: " + ", ".join(missing))

    frame = pd.DataFrame([row], columns=FEATURES)
    model = joblib.load(model_path)

    probabilities = model.predict_proba(frame)[0]
    classes = model.classes_
    best = probabilities.argsort()[::-1][:3]

    results = [
        {
            "disease": str(classes[index]),
            "score": round(float(probabilities[index]) * 100, 2)
        }
        for index in best
    ]
    print(json.dumps(results, ensure_ascii=False))

if __name__ == "__main__":
    try:
        main()
    except Exception as exc:
        print(str(exc), file=sys.stderr)
        sys.exit(1)
