# RouteDrawingApp

WPF tabanlı, kullanıcı etkileşimli bir çizim uygulamasıdır. Kullanıcılar canvas üzerine noktalar ve çizgiler çizebilir, bu çizimleri G-code formatında dışa aktarabilir. Ayrıca köşelere yay (fillet) ekleyebilir ve çizgileri kesikli hale getirebilir.

---

## ✨ Özellikler

- Nokta ve çizgi çizimi (mouse ile)
- Fillet (yay) ekleme
- Kesikli çizgi moduna alma
- G-code dışa aktarımı
- İzgaralı arka plan

---

## 📁 Proje Yapısı

```
RouteDrawingApp/
|
|-- MainWindow.xaml            // Arayüz tasarımı
|-- MainWindow.xaml.cs        // UI olaylarını yöneten mantık
|
|-- Helpers/
|   |-- DrawingHelper.cs      // Çizimle ilgili tüm görsel fonksiyonlar
|   |-- GeometryHelper.cs     // Geometrik hesaplamalar (mesafe, vektör vb.)
|   |-- GCodeExporter.cs      // G-code oluşturma ve dosyaya yazma
```

---

## ⚖️ Kullanım

### 1. Çizim Modu
- "Çizime Başla" butonuna tıkla.
- Canvas'a tıklayarak noktalar ekle.
- İki nokta arasına otomatik çizgi eklenir.

### 2. Fillet (Yay) Ekleme
- "Fillet" butonuna tıkla.
- Canvas'ta iki çizginin kesiştiği noktaya tıkla.
- Sistem yay çizer ve eski çizgileri kısaltır.

### 3. Kesikli Çizgiler
- Çizgiyi tıkla (yeşil olur = seçildi).
- "Kesikli Yap" butonuna bas.
- Seçili çizgiler kesikli hale gelir.

### 4. G-code Kaydetme
- "G-code Kaydet" butonuna tıkla.
- .gcode dosyası olarak kaydedilir.

### 5. Temizleme
- "Temizle" butonuna basarak canvası ve noktaları sıfırla.

---

## ✍️ Katkı
Yeni fonksiyonlar eklemek için:
- Yeni fonksiyonları `Helpers/` klasörü altında ilgili dosyada tut.
- UI tarafından bağlantıları `MainWindow.xaml.cs` içinden yap.

---

## 📚 Notlar
- G-code çıktısı sadece çizgileri (`G1`) destekler. Yaylar şu an için görsel olarak eklenir ama G2/G3 ile çıkmaz.
- Noktalar, yay uçları dahil olacak şekilde G-code'a dahil edilir.
- Gelecekte yayları da `G2`/`G3` komutlarına çevirmek için geliştirilebilir.

---

## 🚀 Yapılacaklar
- [ ] Yayları G2/G3 komutuna dönüştürme
- [ ] Snap-to-grid (noktaları ızgara ya da başka noktaya hizalama)
- [ ] Undo/Redo sisteminin eklenmesi
- [ ] Katman desteği (Layer Manager)