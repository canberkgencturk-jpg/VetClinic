# VetClinic

#### Veteriner Girişi
Kullanıcı Adı: vet  
Şifre: 1234
#### Sekreter Girişi
Kullanıcı Adı: sekreter  
Şifre: 1234

VetClinic, veteriner kliniklerinin hayvan, sahip, veteriner, aşı, randevu, muayene ve tedavi kayıtlarını yönetmesini sağlayan Windows masaüstü uygulamasıdır. Projede ayrıca, girilen hayvan ve semptom bilgilerine göre olası hastalıkları sıralayan deneysel bir yapay zekâ destekli tahmin modülü bulunur.

> Yapay zekâ çıktıları yalnızca karar destek amacı taşır; veteriner hekim tanısının yerine geçmez.

## Özellikler

- Hayvan kayıtlarını oluşturma ve yönetme
- Hayvan sahiplerini ve veterinerleri takip etme
- Randevu oluşturma ve listeleme
- Muayene, tedavi ve aşı kayıtlarını yönetme
- Mikroçip bilgilerini saklama
- SQLite veritabanı kullanımı
- Hayvan türlerine göre sınıflandırılmış model yapısı
- Semptom bilgileriyle deneysel hastalık tahmini
- Tahmin sonuçlarını olasılık skorlarına göre sıralama

## Kullanılan teknolojiler

- C#
- .NET 8
- Windows Forms
- Microsoft.Data.Sqlite
- Python 3.10 veya üzeri
- pandas
- scikit-learn 1.6.1
- joblib

## Gereksinimler

Uygulamayı çalıştırmak için:

- Windows
- .NET 8 SDK veya Runtime
- Python 3.10 veya üzeri
- Python komutunun PATH ortam değişkeninde bulunması
- Yapay zekâ tahmini kullanılacaksa internet bağlantısı

Python kurulumunu doğrulamak için PowerShell'de:

```powershell
python --version
```

## Kurulum

1. Depoyu klonlayın:

```powershell
git clone https://github.com/canberkgencturk-jpg/VetClinic.git
cd VetClinic
```

2. Projeyi Visual Studio ile açın veya .NET CLI ile çalıştırın:

```powershell
dotnet restore
dotnet build
dotnet run
```

3. Yapay zekâ tahmin ekranını kullanın.

İlk tahmin çalıştırıldığında `ML/predict.py`, eksik Python paketlerini otomatik olarak kurar. Model uyumluluğu için `scikit-learn` sürümü `1.6.1` olarak sabitlenmiştir.

İsterseniz paketleri önceden manuel olarak da kurabilirsiniz:

```powershell
python -m pip install -r ML/requirements.txt
```

## Yapay zekâ tahmin modülü

Tahmin modülü aşağıdaki dosyaları kullanır:

- `ML/predict.py` — Python tahmin scripti
- `ML/vetclinic_model.pkl` — Eğitilmiş makine öğrenmesi modeli
- `ML/requirements.txt` — Python bağımlılıkları
- `ML/MLPredictionService.cs` — C# ile Python arasındaki bağlantı
- `ML/DiseasePredictionForm.cs` — Tahmin ekranı

Model; hayvan türü, ırk, yaş, cinsiyet, kilo, semptomlar, semptom süresi, vücut sıcaklığı, kalp atış hızı ve çeşitli klinik belirtileri kullanır.

Desteklenen hayvan türleri:

- Dog
- Cat
- Cow
- Horse
- Sheep
- Goat
- Pig
- Rabbit

## Proje yapısı

```text
VetClinic/
├── Animals/              Hayvan sınıfları
├── Data/                 SQLite ve veri erişim katmanı
├── Domain/               Alan modelleri
├── Interfaces/           Ortak arayüzler
├── ML/                   Yapay zekâ tahmin modülü ve model dosyası
├── Repositories/         Repository katmanı
├── Form1.cs              Ana Windows Forms ekranı
├── Program.cs            Uygulama başlangıç noktası
└── VetClinic.csproj      .NET proje dosyası
```

## Notlar

- Python bilgisayarda kurulu değilse bağımlılıkların otomatik kurulması mümkün değildir.
- İlk yapay zekâ tahmininde Python paketlerinin kurulması internet hızına bağlı olarak zaman alabilir.
- Model skorları kalibre edilmiş klinik olasılıklar değildir.
