# YMH219-ImageClassifier

**Nesne Tabanlı Programlama (YMH 219) – Ek Uygulama Ödevi: ML.NET ile Görüntü Sınıflandırma**

ML.NET kullanarak, kullanıcının seçtiği bir görüntünün hangi kategoriye ait olduğunu tahmin eden bir **Windows Forms** uygulaması. Model kodla eğitilir (transfer learning), kaydedilir ve uygulama tarafından yüklenerek tahmin üretilir. Tahmin edilen sınıf ve güven skoru (olasılık) arayüzde gösterilir.

> **Öğrenci:** `Sıla Ağgül` — **Öğrenci No:** `250541020`

## Ekran Görüntüleri

| Tekil tahmin | Toplu tahmin |
|---|---|
| ![Tekil tahmin](docs/screenshots/ekran1.png) | ![Toplu tahmin](docs/screenshots/ekran2.png) |

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10, Windows Forms (Visual Studio)
- `Microsoft.ML` – ML.NET çekirdeği (veri yükleme, eğitim, değerlendirme, model kaydetme)
- `Microsoft.ML.ImageAnalytics` – görüntü yükleme, yeniden boyutlandırma, piksel çıkarma
- `Microsoft.ML.OnnxTransformer` – ONNX modelini ML.NET hattında çalıştırma
- `Microsoft.ML.OnnxRuntime` – ONNX çalışma zamanı
- `Microsoft.ML.DnnImageFeaturizer.ResNet18` – önceden eğitilmiş ResNet18 (özellik çıkarıcı)

## Veri Seti ve Eğitim Ortamı

- **Veri seti:** `Data/Dataset/` içinde, `tools/generate_dataset.py` ile üretilmiş **sentetik** görüntüler. 3 kategori (`Daire`, `Kare`, `Ucgen`), kategori başına 120 adet, 64x64 piksel PNG. Renk, boyut, konum, dönüş ve bulanıklık rastgele değiştirilmiştir.
- **Kategori sayısı:** 3
- **Eğitim ortamı:** CPU (GPU gerekmez). Eğitim süresi bilgisayara göre değişir.
- **Ölçümler:** Eğitim bitince uygulama doğruluk (MicroAccuracy / MacroAccuracy) ve LogLoss değerlerini gösterir. Benim çalıştırmamda: `MicroAccuracy: %100, MacroAccuracy: %100, LogLoss: 0.004 (288 eğitim / 72 test görüntüsü)`

## Nasıl Çalışır?

```
Görüntü dosyası → 224x224 piksel → ResNet18 (hazır, 512 özellik) → LbfgsMaximumEntropy → sınıf + olasılıklar
```

Eğitim verisinin %80'i eğitim, %20'si test için ayrılır. ResNet18 yalnızca özellik çıkarıcıdır; yalnızca son sınıflandırıcı katman bu veri setiyle eğitilir.

## Kurulum ve Çalıştırma

1. Visual Studio (.NET 10 destekli sürüm) ile `YMH219-ImageClassifier.sln` dosyasını açın. (Windows gerekir.)
2. NuGet paketleri otomatik geri yüklenir (internet bağlantısı gerekir).
3. Başlangıç projesi olarak `ImageClassifier.App` seçili olsun ve **F5** ile çalıştırın.
4. İlk açılışta model yoksa **Modeli Eğit** düğmesine basın (CPU'da birkaç dakika sürebilir). Model `Model/model.zip` olarak kaydedilir ve otomatik yüklenir; sonraki açılışlarda yeniden eğitmek gerekmez.
5. **Görüntü Seç...** ile bir görüntü seçin; tahmin ve güven skoru sağda görünür.

**GitHub Actions:** `.github/workflows/build-and-screenshots.yml` Windows sanal makinesinde projeyi derler, modeli eğitir (`ImageClassifier.exe --train`), uygulamayı otomatik demo modunda açar (`--screenshots <klasör>`) ve ekran görüntülerini ve eğitim günlüğünü *Artifacts* olarak yükler.

Kendi veri setinizi kullanmak için `Data/Dataset/` altına, her kategori için ayrı bir alt klasör açıp görüntüleri koyun ve modeli yeniden eğitin.

## Uygulamanın Temel Özellikleri

- Görüntü seçme ve `PictureBox` içinde önizleme
- Tahmin edilen kategori + güven skoru (yüzde ve ilerleme çubuğu)
- Tüm sınıfların olasılıklarının listelenmesi
- Bir klasördeki tüm görüntüleri toplu tahmin etme ve sonuçları CSV dosyasına kaydetme
- Uygulama içinden model eğitimi (arayüz donmaz; durum çubuğunda ilerleme gösterilir)
- Hata yönetimi: model dosyası yok/bozuk, görüntü dosyası yok/desteklenmiyor/bozuk, veri seti eksik

## Proje Yapısı

```
src/ImageClassifier.Core/   Model sınıfları, eğitim (ModelTrainer), tahmin (ImageClassifierService),
                            veri seti okuma, CSV dışa aktarma, özel hata sınıfları
src/ImageClassifier.App/    Windows Forms arayüzü (MainForm)
Data/Dataset/               Etiketli görüntü veri seti (klasör adı = kategori)
tools/generate_dataset.py   Sentetik veri seti üretici
```

## Bilinen Sınırlamalar / Geliştirme Notları

- Veri seti sentetik ve basit şekillerden oluşur; gerçek fotoğraflar için doğruluk garanti edilmez. Gerçek veriyle kullanmak için `Data/Dataset/` içeriği değiştirilmelidir.
- Model dosyası (~45 MB, ResNet18 içerir) depoya eklenmemiştir; ilk çalıştırmada eğitilir.
- Uygulama yalnızca Windows'ta çalışır (Windows Forms).
- Desteklenen görüntü türleri: png, jpg, jpeg, bmp.
- Geliştirme fikri: ImageClassification (TensorFlow) eğitmeni ile uçtan uca ince ayar, daha büyük veri seti, GPU desteği.
