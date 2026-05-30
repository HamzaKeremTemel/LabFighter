using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;

namespace Lab_Fighter
{
    public class AnimationManager
    {
        private Dictionary<string, Animation> _animations;
        private string _currentKey;

        public AnimationManager()
        {
            _animations = new Dictionary<string, Animation>();
        }

        public void AddAnimation(string key, Animation animation)
        {
            _animations[key] = animation;
            if (_currentKey == null) _currentKey = key; 
        }

        public void Play(string key)
        {
            if (_currentKey == key) return; 
            
            _currentKey = key;
            _animations[_currentKey].CurrentFrame = 0; 
            _animations[_currentKey].Timer = 0f;
        }

        // Yumruk gibi tek seferlik eylemlerde animasyonu zorla baştan başlatır
        public void Reset(string key)
        {
            _animations[key].CurrentFrame = 0;
            _animations[key].Timer = 0f;
        }

        // Oynayan animasyonun (Örn: Yumruk) 1 turu bitirip bitirmediğini kontrol eder
        public bool IsAnimationFinished()
        {
            if (_currentKey == null) return false;
            return _animations[_currentKey].IsFinished;
        }

        public void Update(GameTime gameTime)
        {
            if (_currentKey != null)
                _animations[_currentKey].Update(gameTime);
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 position, SpriteEffects spriteEffect, int scale = 4)
        {
            if (_currentKey == null) return;

            Animation anim = _animations[_currentKey];
            
            Rectangle sourceRect = new Rectangle(anim.CurrentFrame * anim.FrameWidth, 0, anim.FrameWidth, anim.FrameHeight);
            Rectangle destRect = new Rectangle((int)position.X, (int)position.Y, anim.FrameWidth * scale, anim.FrameHeight * scale);

            // SpriteEffects özelliği sayesinde Player 2 sola bakarken resmi otomatik ayna (flip) yapacağız!
            spriteBatch.Draw(anim.Texture, destRect, sourceRect, Color.White, 0f, Vector2.Zero, spriteEffect, 0f);
        }
    }
}