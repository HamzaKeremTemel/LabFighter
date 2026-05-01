using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab_Fighter
{
    public class Player
    {
        public Texture2D Texture;
        public Vector2 Position;
        public int Health;
        public int Stamina;
        public float Speed;
        
        // Karakterin arenadaki genişlik ve yüksekliği
        public int Width = 200;
        public int Height = 250;

        public Player(Texture2D texture, Vector2 startPosition)
        {
            Texture = texture;
            Position = startPosition;
            Health = 100;
            Stamina = 100;
            Speed = 5f;
        }

        public void Update(KeyboardState keyboardState, Keys up, Keys down, Keys left, Keys right)
        {
            if (keyboardState.IsKeyDown(left)) 
                Position.X -= Speed;
            if (keyboardState.IsKeyDown(right)) 
                Position.X += Speed;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            if (Texture != null)
            {
                // Resim ne kadar büyük olursa olsun, Width ve Height içine sığdırır
                Rectangle destRect = new Rectangle((int)Position.X, (int)Position.Y, Width, Height);
                spriteBatch.Draw(Texture, destRect, Color.White);
            }
        }
    }
}