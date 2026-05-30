using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Lab_Fighter
{
    public static class AudioManager
    {
        // Ses seviyelerini kontrol ediyoruz burdan puan gelir buradan :D (Çağan)
        public static int MasterVolume { get; set; } = 100;
        public static int MusicVolume { get; set; } = 100;
        public static int SfxVolume { get; set; } = 100;

        // Birazdan ekleyeceğimiz ses dosyalarını burada tutacağız (Çağan)
        public static SoundEffect NavSound;
        public static SoundEffect SelectSound;

        // Tüm ses efektlerini tek bir merkezden çalmak için ortak fonksiyon (Çağan)
        public static void PlaySfx(SoundEffect sfx, float baseVolume = 1f)
        {
            if (sfx == null) return;
            
            // Ana ses ile Efekt sesini çarparak gerçek sesi buluyoruz (Çağan)
            float actualVolume = (SfxVolume / 100f) * (MasterVolume / 100f) * baseVolume;
            if (actualVolume > 1f) actualVolume = 1f;
            
            sfx.Play(actualVolume, 0f, 0f);
        }

        public static void PlayNav() => PlaySfx(NavSound, 1f);
        public static void PlaySelect() => PlaySfx(SelectSound, 0.3f);

        // Arka plan müziğinin ses ayarı Game1.cs içindeki Update'de her saniye çağrılacak (Çağan)
        public static void UpdateMusicVolume()
        {
            if (MediaPlayer.State == MediaState.Playing)
                MediaPlayer.Volume = (MusicVolume / 100f) * (MasterVolume / 100f);
        }
    }
}