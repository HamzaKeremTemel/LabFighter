using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lab_Fighter
{
    public static class UIHelper
    {
        // Yazılara gölge ekleme fonsiyonu youtube dan buldum (Kerem)
        public static void DrawShadowText(SpriteBatch sb, SpriteFont font, string text, Vector2 pos, Color color)
        {
            sb.DrawString(font, text, pos + new Vector2(3, 3), Color.Black * 0.7f);
            sb.DrawString(font, text, pos, color);
        }

        // Menüleri tam ortalamak için yazının genişliğini ölçüp ikiye bölüyoruz YT'den buldum (Kerem)
        public static void DrawShadowTextCentered(SpriteBatch sb, SpriteFont font, string text, Vector2 centerPos, Color color, float scale = 1f)
        {
            Vector2 origin = font.MeasureString(text) / 2f;
            sb.DrawString(font, text, centerPos + new Vector2(3, 3), Color.Black * 0.8f, 0f, origin, scale, SpriteEffects.None, 0f);
            sb.DrawString(font, text, centerPos, color, 0f, origin, scale, SpriteEffects.None, 0f);
        }

        // O yanıp sönen yazılar için Math.Sin matematiği kullandım ki dümdüz durmasın buda YT den (Kerem)
        public static void DrawPulsingTextCentered(SpriteBatch sb, SpriteFont font, string text, Vector2 centerPos, Color color, GameTime gameTime, float scale = 1f)
        {
            float alpha = 0.8f + 0.2f * (float)Math.Sin(gameTime.TotalGameTime.TotalSeconds * 5.0);
            DrawShadowTextCentered(sb, font, text, centerPos, color * alpha, scale);
        }

        // Can ve Stamina barları Hoca derste Lambda ve Ternary If (Soru İşareti) kullanımına anlatmıştı o yüzden okla ve soru işaretiyle kısalttım (Kerem)
        public static void DrawProgressBar(SpriteBatch sb, Texture2D pixel, Rectangle bounds, float percentage, Color barColor, bool rightToLeft = false)
        {
            sb.Draw(pixel, bounds, Color.DarkSlateGray);
            int filledWidth = (int)(bounds.Width * percentage);
            
            // P2'nin barı sağdan sola azalsın diye tek satırlık pratik if koşulu kullandım (Kerem)
            Rectangle filledRect = rightToLeft 
                ? new Rectangle(bounds.Right - filledWidth, bounds.Y, filledWidth, bounds.Height) 
                : new Rectangle(bounds.X, bounds.Y, filledWidth, bounds.Height);
                
            sb.Draw(pixel, filledRect, barColor);
            
            // Çerçeveyi de aşağıdaki tek fonksiyona bağladım ki kod çorba olmasın (Kerem)
            DrawThickHollowRectangle(sb, pixel, bounds, Color.Black * 0.8f, 2);
        }

        // İçi boş kalın dikdörtgen çizen amelelik önleyici (Kerem)
        public static void DrawThickHollowRectangle(SpriteBatch sb, Texture2D pixel, Rectangle rect, Color color, int t)
        {
            sb.Draw(pixel, new Rectangle(rect.X - t, rect.Y - t, rect.Width + t * 2, t), color); 
            sb.Draw(pixel, new Rectangle(rect.X - t, rect.Bottom, rect.Width + t * 2, t), color); 
            sb.Draw(pixel, new Rectangle(rect.X - t, rect.Y, t, rect.Height), color); 
            sb.Draw(pixel, new Rectangle(rect.Right, rect.Y, t, rect.Height), color); 
        }
    }
}