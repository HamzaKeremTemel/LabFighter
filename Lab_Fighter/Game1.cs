using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;

namespace Lab_Fighter
{
    public enum GameState
    {
        MainMenu,
        Settings,
        CharacterSelect,
        Playing,
        GameOver
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        
        private SpriteFont font;
        private Texture2D dummyTexture;
        private Texture2D pixelTexture;

        private Player hoca1;
        private Player hoca2;

        private GameState currentState = GameState.MainMenu;

        private KeyboardState currentKey;
        private KeyboardState previousKey;

        private int menuIndex = 0;
        private int settingsIndex = 0;

        private int masterVolume = 100;
        private int musicVolume = 100;
        private int sfxVolume = 100;
        private bool isFullscreen = false;

        private Song bgm;
        private SoundEffect navSound;
        private SoundEffect selectSound;

        private int p1X = 0;
        private int p1Y = 0;
        private bool p1Locked = false;

        private int p2X = 0;
        private int p2Y = 0;
        private bool p2Locked = false;

        private Texture2D[] hocaTextures;
        private string[] hocaNames;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            
            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
        }

        protected override void Initialize()
        {
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            
            font = Content.Load<SpriteFont>("OyunFontu");

            dummyTexture = new Texture2D(GraphicsDevice, 100, 100);
            Color[] data = new Color[100 * 100];
            for (int i = 0; i < data.Length; ++i) data[i] = Color.White;
            dummyTexture.SetData(data);

            pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            pixelTexture.SetData(new[] { Color.White });

            hocaTextures = new Texture2D[4];
            hocaTextures[0] = Content.Load<Texture2D>("Selman");
            hocaTextures[1] = Content.Load<Texture2D>("Can");
            hocaTextures[2] = Content.Load<Texture2D>("Efe");
            hocaTextures[3] = Content.Load<Texture2D>("Onur");

            hocaNames = new string[4] { "Selman", "Can", "Efe", "Onur" };

            bgm = Content.Load<Song>("BGM");
            navSound = Content.Load<SoundEffect>("NavSound");
            selectSound = Content.Load<SoundEffect>("SelectSound");

            MediaPlayer.IsRepeating = true;
            MediaPlayer.Play(bgm);
        }

        private bool IsKeyPressed(Keys key)
        {
            return currentKey.IsKeyDown(key) && previousKey.IsKeyUp(key);
        }

        private void PlaySfx(SoundEffect sfx, float baseVolume = 1f)
        {
            float actualVolume = (sfxVolume / 100f) * (masterVolume / 100f) * baseVolume;
            if (actualVolume > 1f) actualVolume = 1f;
            sfx.Play(actualVolume, 0f, 0f);
        }

        protected override void Update(GameTime gameTime)
        {
            previousKey = currentKey;
            currentKey = Keyboard.GetState();

            MediaPlayer.Volume = (musicVolume / 100f) * (masterVolume / 100f);

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || currentKey.IsKeyDown(Keys.Escape))
                Exit();

            switch (currentState)
            {
                case GameState.MainMenu:
                    if (IsKeyPressed(Keys.Down))
                    {
                        menuIndex++;
                        if (menuIndex > 2) menuIndex = 0;
                        PlaySfx(navSound, 1f);
                    }
                    if (IsKeyPressed(Keys.Up))
                    {
                        menuIndex--;
                        if (menuIndex < 0) menuIndex = 2;
                        PlaySfx(navSound, 1f);
                    }

                    if (IsKeyPressed(Keys.Enter))
                    {
                        PlaySfx(selectSound, 0.3f);
                        if (menuIndex == 0) currentState = GameState.CharacterSelect;
                        if (menuIndex == 1) currentState = GameState.Settings;
                        if (menuIndex == 2) Exit();
                    }
                    break;

                case GameState.Settings:
                    if (IsKeyPressed(Keys.Down))
                    {
                        settingsIndex++;
                        if (settingsIndex > 4) settingsIndex = 0;
                        PlaySfx(navSound, 1f);
                    }
                    if (IsKeyPressed(Keys.Up))
                    {
                        settingsIndex--;
                        if (settingsIndex < 0) settingsIndex = 4;
                        PlaySfx(navSound, 1f);
                    }

                    if (settingsIndex == 0)
                    {
                        if (IsKeyPressed(Keys.Right) && masterVolume < 100) masterVolume += 10;
                        if (IsKeyPressed(Keys.Left) && masterVolume > 0) masterVolume -= 10;
                    }
                    else if (settingsIndex == 1)
                    {
                        if (IsKeyPressed(Keys.Right) && musicVolume < 100) musicVolume += 10;
                        if (IsKeyPressed(Keys.Left) && musicVolume > 0) musicVolume -= 10;
                    }
                    else if (settingsIndex == 2)
                    {
                        if (IsKeyPressed(Keys.Right) && sfxVolume < 100) sfxVolume += 10;
                        if (IsKeyPressed(Keys.Left) && sfxVolume > 0) sfxVolume -= 10;
                    }

                    if (IsKeyPressed(Keys.Enter))
                    {
                        PlaySfx(selectSound, 0.3f);
                        if (settingsIndex == 3)
                        {
                            isFullscreen = !isFullscreen;
                            _graphics.IsFullScreen = isFullscreen;
                            _graphics.ApplyChanges();
                        }
                        if (settingsIndex == 4)
                        {
                            currentState = GameState.MainMenu;
                            settingsIndex = 0;
                        }
                    }
                    break;

                case GameState.CharacterSelect:
                    if (IsKeyPressed(Keys.Back))
                    {
                        PlaySfx(selectSound, 0.3f);
                        currentState = GameState.MainMenu;
                        p1Locked = false;
                        p2Locked = false;
                    }

                    if (!p1Locked)
                    {
                        if (IsKeyPressed(Keys.D) && p1X < 1) { p1X++; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.A) && p1X > 0) { p1X--; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.S) && p1Y < 1) { p1Y++; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.W) && p1Y > 0) { p1Y--; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.Space)) { p1Locked = true; PlaySfx(selectSound, 0.3f); }
                    }

                    if (!p2Locked)
                    {
                        if (IsKeyPressed(Keys.Right) && p2X < 1) { p2X++; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.Left) && p2X > 0) { p2X--; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.Down) && p2Y < 1) { p2Y++; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.Up) && p2Y > 0) { p2Y--; PlaySfx(navSound, 1f); }
                        if (IsKeyPressed(Keys.Enter)) { p2Locked = true; PlaySfx(selectSound, 0.3f); }
                    }

                    if (p1Locked && p2Locked)
                    {
                        Texture2D p1Texture = hocaTextures[p1Y * 2 + p1X];
                        Texture2D p2Texture = hocaTextures[p2Y * 2 + p2X];
                        
                        hoca1 = new Player(p1Texture, new Vector2(250, 400));
                        hoca2 = new Player(p2Texture, new Vector2(850, 400));
                        
                        p1Locked = false;
                        p2Locked = false;
                        currentState = GameState.Playing;
                    }
                    break;

                case GameState.Playing:
                    if (IsKeyPressed(Keys.G))
                    {
                        currentState = GameState.GameOver;
                    }

                    hoca1.Update(currentKey, Keys.W, Keys.S, Keys.A, Keys.D);
                    hoca2.Update(currentKey, Keys.Up, Keys.Down, Keys.Left, Keys.Right);
                    break;

                case GameState.GameOver:
                    if (IsKeyPressed(Keys.R))
                    {
                        currentState = GameState.MainMenu;
                    }
                    break;
            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            _spriteBatch.Begin();

            switch (currentState)
            {
                case GameState.MainMenu:
                    _spriteBatch.DrawString(font, "LAB FIGHTER", new Vector2(550, 100), Color.Red);
                    
                    _spriteBatch.DrawString(font, "Start Game", new Vector2(550, 300), menuIndex == 0 ? Color.Yellow : Color.White);
                    _spriteBatch.DrawString(font, "Settings", new Vector2(550, 350), menuIndex == 1 ? Color.Yellow : Color.White);
                    _spriteBatch.DrawString(font, "Exit", new Vector2(550, 400), menuIndex == 2 ? Color.Yellow : Color.White);
                    break;

                case GameState.Settings:
                    _spriteBatch.DrawString(font, "SETTINGS", new Vector2(550, 100), Color.Red);

                    _spriteBatch.DrawString(font, "Master Volume", new Vector2(350, 250), settingsIndex == 0 ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(600, 255, 200, 20), Color.Gray);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(600, 255, masterVolume * 2, 20), settingsIndex == 0 ? Color.Yellow : Color.White);

                    _spriteBatch.DrawString(font, "Music Volume", new Vector2(350, 300), settingsIndex == 1 ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(600, 305, 200, 20), Color.Gray);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(600, 305, musicVolume * 2, 20), settingsIndex == 1 ? Color.Yellow : Color.White);

                    _spriteBatch.DrawString(font, "SFX Volume", new Vector2(350, 350), settingsIndex == 2 ? Color.Yellow : Color.White);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(600, 355, 200, 20), Color.Gray);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(600, 355, sfxVolume * 2, 20), settingsIndex == 2 ? Color.Yellow : Color.White);
                    
                    string screenMode = isFullscreen ? "Fullscreen" : "Windowed";
                    _spriteBatch.DrawString(font, "Screen Mode: " + screenMode, new Vector2(350, 400), settingsIndex == 3 ? Color.Yellow : Color.White);
                    
                    _spriteBatch.DrawString(font, "Back", new Vector2(350, 450), settingsIndex == 4 ? Color.Yellow : Color.White);
                    break;

                case GameState.CharacterSelect:
                    _spriteBatch.DrawString(font, "CHARACTER SELECT", new Vector2(500, 50), Color.White);

                    int p1StartX = 210;
                    int p2StartX = 850;
                    int startY = 180;
                    int boxSize = 100;
                    int spacing = 20;

                    for (int x = 0; x < 2; x++)
                    {
                        for (int y = 0; y < 2; y++)
                        {
                            int hocaIndex = y * 2 + x;
                            Rectangle boxP1 = new Rectangle(p1StartX + x * (boxSize + spacing), startY + y * (boxSize + spacing), boxSize, boxSize);
                            _spriteBatch.Draw(hocaTextures[hocaIndex], boxP1, Color.Gray);
                            _spriteBatch.DrawString(font, hocaNames[hocaIndex], new Vector2(boxP1.X + 10, boxP1.Bottom - 25), Color.White, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);

                            Rectangle boxP2 = new Rectangle(p2StartX + x * (boxSize + spacing), startY + y * (boxSize + spacing), boxSize, boxSize);
                            _spriteBatch.Draw(hocaTextures[hocaIndex], boxP2, Color.Gray);
                            _spriteBatch.DrawString(font, hocaNames[hocaIndex], new Vector2(boxP2.X + 10, boxP2.Bottom - 25), Color.White, 0f, Vector2.Zero, 0.8f, SpriteEffects.None, 0f);
                        }
                    }

                    Rectangle p1Box = new Rectangle(p1StartX + p1X * (boxSize + spacing), startY + p1Y * (boxSize + spacing), boxSize, boxSize);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p1Box.X - 5, p1Box.Y - 5, boxSize + 10, 5), p1Locked ? Color.DarkRed : Color.Red);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p1Box.X - 5, p1Box.Bottom, boxSize + 10, 5), p1Locked ? Color.DarkRed : Color.Red);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p1Box.X - 5, p1Box.Y - 5, 5, boxSize + 10), p1Locked ? Color.DarkRed : Color.Red);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p1Box.Right, p1Box.Y - 5, 5, boxSize + 10), p1Locked ? Color.DarkRed : Color.Red);
                    _spriteBatch.DrawString(font, "P1", new Vector2(p1Box.X + 10, p1Box.Y + 10), Color.Red);

                    Rectangle p2Box = new Rectangle(p2StartX + p2X * (boxSize + spacing), startY + p2Y * (boxSize + spacing), boxSize, boxSize);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p2Box.X - 5, p2Box.Y - 5, boxSize + 10, 5), p2Locked ? Color.DarkBlue : Color.Blue);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p2Box.X - 5, p2Box.Bottom, boxSize + 10, 5), p2Locked ? Color.DarkBlue : Color.Blue);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p2Box.X - 5, p2Box.Y - 5, 5, boxSize + 10), p2Locked ? Color.DarkBlue : Color.Blue);
                    _spriteBatch.Draw(pixelTexture, new Rectangle(p2Box.Right, p2Box.Y - 5, 5, boxSize + 10), p2Locked ? Color.DarkBlue : Color.Blue);
                    _spriteBatch.DrawString(font, "P2", new Vector2(p2Box.Right - 40, p2Box.Bottom - 40), Color.Blue);

                    _spriteBatch.DrawString(font, "P1 (WASD) - Press SPACE to Lock", new Vector2(150, 550), Color.Red);
                    _spriteBatch.DrawString(font, "P2 (ARROWS) - Press ENTER to Lock", new Vector2(750, 550), Color.Blue);
                    _spriteBatch.DrawString(font, "Press BACKSPACE to return Menu", new Vector2(450, 620), Color.Yellow);
                    break;

                case GameState.Playing:
                    _spriteBatch.DrawString(font, "FIGHT STARTED!", new Vector2(550, 50), Color.Red);
                    
                    hoca1.Draw(_spriteBatch);
                    hoca2.Draw(_spriteBatch);
                    break;

                case GameState.GameOver:
                    _spriteBatch.DrawString(font, "WINNER DECIDED", new Vector2(500, 300), Color.White);
                    _spriteBatch.DrawString(font, "Press R to Restart", new Vector2(450, 400), Color.Yellow);
                    break;
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}