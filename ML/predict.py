import json
import importlib.util
from importlib.metadata import PackageNotFoundError, version
import subprocess
import sys
from pathlib import Path

REQUIRED_PACKAGES = {
    "pandas": "pandas",
    "sklearn": "scikit-learn==1.6.1",
    "joblib": "joblib",
}


def ensure_dependencies():
    missing_packages = [
        package_name
        for module_name, package_name in REQUIRED_PACKAGES.items()
        if importlib.util.find_spec(module_name) is None
        or not is_compatible_version(package_name)
    ]

    if not missing_packages:
        return

    try:
        subprocess.check_call([
            sys.executable,
            "-m",
            "pip",
            "install",
            "--disable-pip-version-check",
            *missing_packages,
        ], stdout=subprocess.DEVNULL)
    except subprocess.CalledProcessError as exc:
        raise RuntimeError(
            "Eksik Python kütüphaneleri otomatik kurulamadı: "
            + ", ".join(missing_packages)
            + ". İnternet bağlantısını veya Python pip kurulumunu kontrol edin."
        ) from exc


def is_compatible_version(package_spec):
    package_name, separator, required_version = package_spec.partition("==")
    if not separator:
        return True

    try:
        return version(package_name) == required_version
    except PackageNotFoundError:
        return False


ensure_dependencies()
import pandas as pd
import joblib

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
