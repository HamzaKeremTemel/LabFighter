using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lab_Fighter
{
    public class Animation
    {
        // Hoca kapsülleme çok önemli dediği için bunlara private set koydum (Kerem)
        public Texture2D Texture { get; private set; }
        public int FrameCount { get; private set; }
        public int CurrentFrame { get; set; }
        public float FrameTime { get; private set; }
        public float Timer { get; set; } // Kanka buradaki private set'i bilerek kaldırdım, yoksa saldırı atarken süreyi sıfırlayamıyoruz
        
        public bool IsFinished { get; private set; } 
        
        // Uzun uzun yazmak yerine ok işaretiyle tek satıra indirdim (Kerem)
        public int FrameWidth => Texture.Width / FrameCount;
        public int FrameHeight => Texture.Height;

        public Animation(Texture2D texture, int frameCount, float frameSpeed = 0.1f)
        {
            Texture = texture;
            FrameCount = frameCount;
            FrameTime = frameSpeed;
            CurrentFrame = 0;
            Timer = 0f;
            IsFinished = false;
        }

        // Oyunun her karesinde animasyonun süresini güncelliyoruz (Kerem)
        public void Update(GameTime gameTime)
        {
            IsFinished = false;
            Timer += (float)gameTime.ElapsedGameTime.TotalSeconds;
            
            if (Timer >= FrameTime)
            {
                CurrentFrame++;
                if (CurrentFrame >= FrameCount)
                {
                    CurrentFrame = 0; 
                    IsFinished = true; // Animasyonun bir turu bittiğini buradan anlıyoruz (Kerem)
                }
                Timer = 0f;
            }
        }
    }
}