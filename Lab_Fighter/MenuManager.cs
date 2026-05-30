using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Lab_Fighter
{
    public static class MenuManager
    {
        public static int MenuIndex = 0;
        public static int SettingsIndex = 0;
        public static bool IsFullscreen = false;
        public static bool IsExitDialogActive = false;
        public static int ExitDialogIndex = 1; 

        // bulduğumuz assetler burada (Çağan)
        public static Texture2D HowToPlayTexture;

        public static GameState UpdateMainMenu()
        {
            if (IsExitDialogActive)
            {
                // Sağ sol oklarıyla evet/hayır seçmece (Çağan)
                if (InputManager.IsKeyPressed(Keys.Right) || InputManager.IsKeyPressed(Keys.Left))
                {
                    ExitDialogIndex = ExitDialogIndex == 0 ? 1 : 0;
                    AudioManager.PlayNav();
                }
                
                if (InputManager.IsKeyPressed(Keys.Enter))
                {
                    AudioManager.PlaySelect();
                    if (ExitDialogIndex == 0) return GameState.GameOver;
                    IsExitDialogActive = false; 
                }
                return GameState.MainMenu;
            }

            // Menüde aşağı yukarı gezinme mekaniği (Çağan)
            if (InputManager.IsKeyPressed(Keys.Down)) { MenuIndex = (MenuIndex + 1) % 4; AudioManager.PlayNav(); }
            if (InputManager.IsKeyPressed(Keys.Up)) { MenuIndex = (MenuIndex + 3) % 4; AudioManager.PlayNav(); }

            if (InputManager.IsKeyPressed(Keys.Enter))
            {
                AudioManager.PlaySelect();
                if (MenuIndex == 0) return GameState.CharacterSelect;
                if (MenuIndex == 1) return GameState.HowToPlay; 
                if (MenuIndex == 2) return GameState.Settings;
                if (MenuIndex == 3) { IsExitDialogActive = true; ExitDialogIndex = 1; }
            }
            return GameState.MainMenu;
        }

        public static GameState UpdateSettings(GraphicsDeviceManager graphics, GameState previousState)
        {
            if (InputManager.IsKeyPressed(Keys.Down)) { SettingsIndex = (SettingsIndex + 1) % 6; AudioManager.PlayNav(); }
            if (InputManager.IsKeyPressed(Keys.Up)) { SettingsIndex = (SettingsIndex + 5) % 6; AudioManager.PlayNav(); }

            // Ses ayarlarını kısmak için (Çağan)
            if (SettingsIndex == 0)
            {
                if (InputManager.IsKeyPressed(Keys.Right) && AudioManager.MasterVolume < 100) AudioManager.MasterVolume += 10;
                if (InputManager.IsKeyPressed(Keys.Left) && AudioManager.MasterVolume > 0) AudioManager.MasterVolume -= 10;
            }
            else if (SettingsIndex == 1)
            {
                if (InputManager.IsKeyPressed(Keys.Right) && AudioManager.MusicVolume < 100) AudioManager.MusicVolume += 10;
                if (InputManager.IsKeyPressed(Keys.Left) && AudioManager.MusicVolume > 0) AudioManager.MusicVolume -= 10;
            }
            else if (SettingsIndex == 2)
            {
                if (InputManager.IsKeyPressed(Keys.Right) && AudioManager.SfxVolume < 100) AudioManager.SfxVolume += 10;
                if (InputManager.IsKeyPressed(Keys.Left) && AudioManager.SfxVolume > 0) AudioManager.SfxVolume -= 10;
            }

            if (InputManager.IsKeyPressed(Keys.Enter))
            {
                AudioManager.PlaySelect();
                if (SettingsIndex == 3) { IsFullscreen = !IsFullscreen; graphics.IsFullScreen = IsFullscreen; graphics.ApplyChanges(); }
                if (SettingsIndex == 4) { SettingsIndex = 0; return previousState; }
                if (SettingsIndex == 5) { SettingsIndex = 0; IsExitDialogActive = true; ExitDialogIndex = 1; return GameState.MainMenu; }
            }
            return GameState.Settings;
        }

        public static void DrawMainMenu(SpriteBatch sb, SpriteFont font, float centerX, Texture2D pixel)
        {
            UIHelper.DrawShadowTextCentered(sb, font, "LAB FIGHTER", new Vector2(centerX, 100), Color.Crimson, 1.5f);
            
            if (!IsExitDialogActive)
            {
                UIHelper.DrawShadowTextCentered(sb, font, "Start Game", new Vector2(centerX, 300), MenuIndex == 0 ? Color.Gold : Color.LightGray);
                UIHelper.DrawShadowTextCentered(sb, font, "How to Play", new Vector2(centerX, 370), MenuIndex == 1 ? Color.Gold : Color.LightGray);
                UIHelper.DrawShadowTextCentered(sb, font, "Settings", new Vector2(centerX, 440), MenuIndex == 2 ? Color.Gold : Color.LightGray);
                UIHelper.DrawShadowTextCentered(sb, font, "Exit", new Vector2(centerX, 510), MenuIndex == 3 ? Color.Gold : Color.LightGray);
            }
            else
            {
                sb.Draw(pixel, new Rectangle((int)centerX - 300, 250, 600, 300), Color.Black * 0.9f);
                UIHelper.DrawThickHollowRectangle(sb, pixel, new Rectangle((int)centerX - 300, 250, 600, 300), Color.Crimson, 4);
                UIHelper.DrawShadowTextCentered(sb, font, "Are you sure you want to quit?", new Vector2(centerX, 330), Color.White, 0.9f);
                UIHelper.DrawShadowTextCentered(sb, font, "YES", new Vector2(centerX - 100, 450), ExitDialogIndex == 0 ? Color.Gold : Color.Gray);
                UIHelper.DrawShadowTextCentered(sb, font, "NO", new Vector2(centerX + 100, 450), ExitDialogIndex == 1 ? Color.Gold : Color.Gray);
            }
        }

        // kanka burda rehber ekranını ekledim (Çağan)
        public static void DrawHowToPlay(SpriteBatch sb)
        {
            if (HowToPlayTexture != null) sb.Draw(HowToPlayTexture, new Rectangle(0, 0, 1280, 720), Color.White);
        }

        public static void DrawSettings(SpriteBatch sb, SpriteFont font, float centerX, Texture2D pixel)
        {
            sb.Draw(pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.85f); 
            UIHelper.DrawShadowTextCentered(sb, font, "SETTINGS / PAUSE", new Vector2(centerX, 100), Color.DeepSkyBlue, 1.5f);
            
            int textX = 400, barX = 650;
            
            // Kod kalabalığı olmasın diye kısa if'ler kullandım (Çağan)
            UIHelper.DrawShadowText(sb, font, "Master Volume", new Vector2(textX, 230), SettingsIndex == 0 ? Color.Gold : Color.LightGray);
            UIHelper.DrawProgressBar(sb, pixel, new Rectangle(barX, 235, 250, 25), AudioManager.MasterVolume / 100f, SettingsIndex == 0 ? Color.Gold : Color.White);
            
            UIHelper.DrawShadowText(sb, font, "Music Volume", new Vector2(textX, 300), SettingsIndex == 1 ? Color.Gold : Color.LightGray);
            UIHelper.DrawProgressBar(sb, pixel, new Rectangle(barX, 305, 250, 25), AudioManager.MusicVolume / 100f, SettingsIndex == 1 ? Color.Gold : Color.White);
            
            UIHelper.DrawShadowText(sb, font, "SFX Volume", new Vector2(textX, 370), SettingsIndex == 2 ? Color.Gold : Color.LightGray);
            UIHelper.DrawProgressBar(sb, pixel, new Rectangle(barX, 375, 250, 25), AudioManager.SfxVolume / 100f, SettingsIndex == 2 ? Color.Gold : Color.White);
            
            string screenMode = IsFullscreen ? "Fullscreen" : "Windowed";
            UIHelper.DrawShadowText(sb, font, "Screen Mode: " + screenMode, new Vector2(textX, 440), SettingsIndex == 3 ? Color.Gold : Color.LightGray);
            
            UIHelper.DrawShadowTextCentered(sb, font, "Resume", new Vector2(centerX, 540), SettingsIndex == 4 ? Color.Gold : Color.LightGray);
            UIHelper.DrawShadowTextCentered(sb, font, "Exit Game", new Vector2(centerX, 610), SettingsIndex == 5 ? Color.Crimson : Color.LightGray);
        }
    }
}