# Panduan Animasi Potret — Alien Love

Semua potret alien dan MC di UI (kartu kandidat, profil, wawancara, menu) dianimasikan **otomatis**
saat Play. Tidak ada scene yang perlu diubah.

## Langsung terlihat (tanpa aset)
`PortraitAnimator` (prosedural):

| Kondisi | Gerakan |
|---|---|
| Diam | bernapas & bergoyang pelan (tiap potret tidak serempak) |
| Klien menjawab pertanyaan | memantul berirama seperti sedang bicara (**Talk**) |
| Pertanyaan diulang | menggeleng kesal (**Annoyed**) |

Reaksi lain yang siap dipakai programmer: **Happy**, **Sad**, **Shock**.

```csharp
PortraitAnimator.React(portraitImage, PortraitReaction.Happy);  // mis. saat pasangan cocok
PortraitAnimator.React(portraitImage, PortraitReaction.Sad);    // mis. saat match gagal
```

Animasi memakai waktu *unscaled*, jadi tetap hidup walau game di-pause.

## Menambah animasi frame-by-frame (kedip, mulut bergerak)
1. Gambar frame di Aseprite / Photoshop, lalu ekspor sebagai sprite sheet
   (atau `.aseprite` langsung, karena package Aseprite Importer sudah terpasang).
2. Di Unity: **Sprite Mode = Multiple**, lalu potong frame di **Sprite Editor**.
3. **Create > AlienLove > Animasi > Portrait Animation Library**, lalu simpan sebagai
   `Assets/AlienLove/Art/Portraits/Resources/AlienPortraitAnimations.asset` (nama & folder harus persis).
4. Isi per ras (`blue`, `red`, `green`, `mainCharacter`):
   - `idleFrames` + `idleFps` → berulang saat diam (napas, kedip)
   - `talkFrames` + `talkFps` → saat klien menjawab
5. Tekan Play. Sprite potret diganti per frame, dan gerakan prosedural tetap berjalan di atasnya.

Tips: frame pertama `idleFrames` sebaiknya sama dengan potret diam. Untuk kedip, ulangi frame mata
terbuka beberapa kali, lalu taruh 1–2 frame mata tertutup.

> Rig tulang (2D Animation / PSD Importer) tidak tampil langsung di Canvas UI. Untuk potret,
> render animasi rig ke frame lalu masukkan ke library di atas.

## File
- `Scripts/UI/Animation/PortraitAnimator.cs` — animasi prosedural + reaksi + frame
- `Scripts/UI/Animation/PortraitAnimationLibrary.cs` — daftar frame per ras
- `Scripts/UI/Animation/PortraitAnimationInstaller.cs` — pemasang otomatis ke semua potret
- Perubahan kecil di `InterviewView.cs`: memicu reaksi Talk/Annoyed saat klien menjawab
