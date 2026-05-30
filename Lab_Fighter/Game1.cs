using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Audio;

namespace Lab_Fighter
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private SpriteFont font;
        private Texture2D pixelTexture;
        
        private GameState currentState = GameState.MainMenu;
        private GameState previousState = GameState.MainMenu; 

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this) 
            { 
                PreferredBackBufferWidth = 1280, 
                PreferredBackBufferHeight = 720 
            };
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            FightManager.Content = Content;
            
            font = Content.Load<SpriteFont>("OyunFontu");
            
            pixelTexture = new Texture2D(GraphicsDevice, 1, 1);
            pixelTexture.SetData(new[] { Color.White });

            MenuManager.HowToPlayTexture = Content.Load<Texture2D>("HowToPlayScreen");

            FightManager.HocaTextures = new Texture2D[] {
                Content.Load<Texture2D>("Selman"),
                Content.Load<Texture2D>("Can"),
                Content.Load<Texture2D>("Efe"),
                Content.Load<Texture2D>("Onur")
            };
            FightManager.HocaNames = new string[] { "Selman", "Can", "Efe", "Onur" };
            
            FightManager.Background = Content.Load<Texture2D>("LabBackground");
            FightManager.PixelatedBg = new RenderTarget2D(GraphicsDevice, 320, 180);
            
            GraphicsDevice.SetRenderTarget(FightManager.PixelatedBg);
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp);
            _spriteBatch.Draw(FightManager.Background, new Rectangle(0, 0, 320, 180), Color.White);
            _spriteBatch.End();
            GraphicsDevice.SetRenderTarget(null);

            AudioManager.NavSound = Content.Load<SoundEffect>("NavSound");
            AudioManager.SelectSound = Content.Load<SoundEffect>("SelectSound");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Play(Content.Load<Song>("BGM"));
        }

        protected override void Update(GameTime gameTime)
        {
            InputManager.Update();
            AudioManager.UpdateMusicVolume();

            if (InputManager.IsKeyPressed(Keys.Escape))
            {
                if (currentState == GameState.HowToPlay) 
                    currentState = GameState.MainMenu; 
                else if (currentState != GameState.Settings) 
                { 
                    previousState = currentState; 
                    currentState = GameState.Settings; 
                }
                else 
                    currentState = previousState;
            }

            switch (currentState)
            {
                case GameState.MainMenu:
                    GameState nextMenuState = MenuManager.UpdateMainMenu();
                    if (nextMenuState == GameState.GameOver) Exit(); 
                    else currentState = nextMenuState;
                    break;
                case GameState.HowToPlay:
                    if (InputManager.IsKeyPressed(Keys.Enter) || InputManager.IsKeyPressed(Keys.Space))
                        currentState = GameState.MainMenu;
                    break;
                case GameState.Settings:
                    currentState = MenuManager.UpdateSettings(_graphics, previousState);
                    break;
                case GameState.CharacterSelect:
                    currentState = FightManager.UpdateCharacterSelect();
                    break;
                case GameState.Playing:
                    currentState = FightManager.UpdatePlaying(gameTime); 
                    break;
                case GameState.GameOver:
                    if (InputManager.IsKeyPressed(Keys.R)) 
                    {
                        FightManager.P1Locked = false; 
                        FightManager.P2Locked = false;
                        currentState = GameState.CharacterSelect;
                    }
                    break;
            }
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(15, 15, 20)); 
            
            _spriteBatch.Begin(samplerState: SamplerState.PointClamp); 
            float centerX = _graphics.PreferredBackBufferWidth / 2f; 

            if (currentState == GameState.HowToPlay)
            {
                _spriteBatch.End();
                _spriteBatch.Begin(samplerState: SamplerState.LinearClamp); 
                MenuManager.DrawHowToPlay(_spriteBatch);
            }
            else if (currentState == GameState.Settings)
            {
                if (previousState == GameState.Playing) FightManager.DrawPlaying(_spriteBatch, font, centerX, pixelTexture, gameTime);
                else if (previousState == GameState.CharacterSelect) FightManager.DrawCharacterSelect(_spriteBatch, font, centerX, pixelTexture, gameTime);
                else if (previousState == GameState.MainMenu) MenuManager.DrawMainMenu(_spriteBatch, font, centerX, pixelTexture);
                else if (previousState == GameState.GameOver) FightManager.DrawGameOver(_spriteBatch, font, centerX, pixelTexture, gameTime);
                
                MenuManager.DrawSettings(_spriteBatch, font, centerX, pixelTexture);
            }
            else
            {
                switch (currentState)
                {
                    case GameState.MainMenu: MenuManager.DrawMainMenu(_spriteBatch, font, centerX, pixelTexture); break;
                    case GameState.CharacterSelect: FightManager.DrawCharacterSelect(_spriteBatch, font, centerX, pixelTexture, gameTime); break;
                    case GameState.Playing: FightManager.DrawPlaying(_spriteBatch, font, centerX, pixelTexture, gameTime); break;
                    case GameState.GameOver: FightManager.DrawGameOver(_spriteBatch, font, centerX, pixelTexture, gameTime); break;
                }
            }
            
            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}