# LiftCut Studio — Hướng Dẫn Biên Dịch APK (Android) & EXE (Windows)

Chào mừng bạn đến với **Native Build Kit** của **LiftCut Studio**!
Bộ mã nguồn này giúp bạn sở hữu đồng thời file cài đặt **Android (.apk)** viết bằng **Java Native Bridge** và phần mềm **Windows (.exe)** viết bằng **C# WPF + WebView2** chạy siêu mượt 60fps mà **không cần cài đặt Android Studio hay Visual Studio** trên máy cá nhân.

---

## Cách 1: Tự động biên dịch miễn phí bằng GitHub Actions (3 bước — Khuyên dùng)

1. **Bước 1:** Truy cập [GitHub](https://github.com) và tạo một Repository mới (chọn Public hoặc Private đều được).
2. **Bước 2:** Giải nén file `.zip` này và tải toàn bộ thư mục (`web/`, `android-java/`, `windows-csharp/`, `.github/`) lên nhánh `main` của Repository đó.
3. **Bước 3:** Vào tab **Actions** trên GitHub -> đợi khoảng 2-3 phút cho luồng **Build LiftCut Studio** chạy xong dấu tích xanh -> kéo xuống mục **Artifacts** để tải trực tiếp:
   - `LiftCut-Studio-Android-APK` (chép vào điện thoại Android và bấm cài đặt luôn)
   - `LiftCut-Studio-Windows-EXE` (mở chạy thẳng trên Windows 10/11)

---

## Cách 2: Tự build trực tiếp trên máy tính (dành cho lập trình viên)

### Android (Java)
- Mở thư mục `android-java/` bằng **Android Studio** -> chọn **Build > Build Bundle(s) / APK(s) > Build APK(s)**.

### Windows (C# WPF + WebView2)
- Mở terminal trong thư mục `windows-csharp/` và chạy lệnh:
  ```bash
  dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
  ```
- File `LiftCutStudio.exe` hoàn chỉnh sẽ nằm trong `bin/Release/net8.0-windows/win-x64/publish/`.
