using Microsoft.Xna.Framework;

namespace Lab_Fighter
{
    public class Collider
    {
        // Kapsülleme mantığı hoca puan kırar yoksa private set yapmazsak (Çağan)
        public Rectangle Bounds { get; private set; }
        
        // Ekran sınırını ayarladım denerken 1280 tam yetti bir sıkıtnı olursa tekrar kontrol edersin (Çağan)
        private readonly int screenWidth = 1280;

        // Hitbox olayını güncelledim expression body ile tek satıra indirdim temiz dursun (Çağan)
        public void Update(Vector2 pos, int w, int h) => Bounds = new Rectangle((int)pos.X, (int)pos.Y, w, h);

        // Karakterler laboratuvardan dışarı kaçmasın diye sınır kontrolü :D (Çağan)
        public Vector2 ClampToScreen(Vector2 pos, int w)
        {
            // Uzun if'ler yerine MathHelper.Clamp ile kısalttım, VS 2022 de bunu öneriyordu zaten (Çağan)
            pos.X = MathHelper.Clamp(pos.X, 0, screenWidth - w); 
            return pos;
        }

        // Mermi ve yumruk çarpışmaları için test ettim hatasız çalışıyor (Çağan)
        public bool IsColliding(Collider other) => Bounds.Intersects(other.Bounds);
    }
}