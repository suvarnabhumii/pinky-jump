# 🎮 Pinky Jump!

**Pinky Jump!** adalah game *2D Casual-Platformer* seru dan adiktif yang dikembangkan menggunakan **Unity 6 (6000.3.4f1)**. Di game ini, pemain akan mengendalikan karakter ikonik "Pink Man" untuk melewati berbagai rintangan, mengumpulkan poin, dan menaklukkan tantangan vertikal hingga mencapai garis finish.

Projek ini dibuat sebagai bagian dari pembelajaran praktis dalam pengembangan perangkat lunak dan gim (**PPLG**).

---

## 📸 Gameplay Screenshots

| Main Menu | Level 1 | Level 2 | Level 3 |
| :---: | :---: | :---: | :---: |
| ![Main Menu](Screenshots/Main%20Menu.png) | ![Level 1](Screenshots/Level%201.png) | ![Level 2](Screenshots/Level%202.png) | ![Level 3](Screenshots/Level%203.png) |

---

## ✨ Fitur Utama Game

* **Sistem Pergerakan Smooth:** Implementasi gerakan horizontal dan mekanik lompatan yang presisi menggunakan komponen *Rigidbody2D*, lengkap dengan fitur *Jump Cut Multiplier* (lompatan fleksibel tergantung durasi pencetan tombol).
* **Platform Bergerak (Moving Blocks):** Blok rintangan dinamis yang bergerak secara otomatis (naik-turun / kanan-kiri) menggunakan sistem *Kinematic Rigidbody* dan *Smooth Parenting* agar karakter tidak terpeleset saat menumpang di atasnya.
* **Sistem Checkpoint:** Fitur penyimpanan posisi terakhir pemain secara real-time ketika menyentuh bendera *checkpoint*. Pemain akan *respawn* di titik tersebut jika terjatuh ke *FallZone* selama nyawa (*lives*) masih tersedia.
* **UI/UX & Game State Lengkap:**
    * Pelacakan Skor (*Score*) & Sisa Nyawa (*Lives*) yang diperbarui secara dinamis via *TextMeshPro*.
    * *Pause Menu* yang responsif (bisa diakses kapan saja dengan menekan tombol **ESC**).
    * *Mute/Unmute Audio System* yang terintegrasi dengan UI Button.
    * *Win Screen Panel* yang muncul otomatis saat menyelesaikan level.
* **Manajemen Multi-Level:** Struktur game yang rapi mulai dari *Main Menu*, Level 1, Level 2, hingga Level 3 yang terdaftar secara sistematis di *Build Settings*.

---

## 🛠️ Teknologi & Tools yang Digunakan

* **Game Engine:** Unity 6 LTS (6000.3.4f1)
* **Bahasa Pemrograman:** C# (C-Sharp)
* **Sistem Fisika:** Unity Physics 2D (*Rigidbody2D, BoxCollider2D, Physics Material*)
* **UI System:** Unity UI (Canvas) & TextMeshPro (TMP)
* **Version Control:** Git & GitHub CLI/Terminal

---

## 📁 Struktur Folder Utama Repository

* `📁 Assets/Scripts` : Berisi seluruh logika kodingan C# (seperti `PlayerController.cs` dan `MovingBlock.cs`).
* `📁 Assets/Scenes` : Berisi arsitektur level game (*SampleScene/MainMenu*, *Level1*, *Level2*, *Level3*).
* `📁 ProjectSettings` : Berisi konfigurasi global engine, termasuk pengaturan Input, Tag (*Player, Checkpoint, MovingBlock*), dan urutan *Build Index*.
* `📁 Screenshots`   : Berisi dokumentasi gambar dan cuplikan tampilan visual gameplay.

---

## 🚀 Cara Menjalankan Projek di Unity Editor

1.  **Clone Repository ini:**
    ```bash
    git clone [https://github.com/suvarnabhumii/pinky-jump.git](https://github.com/suvarnabhumii/pinky-jump.git)
    ```
2.  Buka aplikasi **Unity Hub**.
3.  Klik tombol **Add** > pilih **Add project from disk**.
4.  Arahkan ke folder hasil clone (`pinky-jump`).
5.  Pilih versi editor yang sesuai (**Unity 6**) dan tunggu hingga proses *loading library* selesai.
6.  Buka scene `SampleScene` di folder `Assets/Scenes` untuk memulai dari Main Menu, lalu tekan tombol **Play** ▶️.

---

## 👤 Developer

* **Nama:** Suvarna Bhumi
* **Spesialisasi:** Pengembangan Perangkat Lunak dan Gim (PPLG)
* **Sekolah:** SMK Telkom Purwokerto

---
*Projek ini dikembangkan untuk tujuan edukasi dan portofolio pemrograman game 2D.*
