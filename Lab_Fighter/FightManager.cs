using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Lab_Fighter
{
    public static class FightManager
    {
        public static Player Player1, Player2;
        public static Texture2D[] HocaTextures;
        public static string[] HocaNames;
        public static string P1Name = "", P2Name = "", WinnerName = "", RoundEndMessage = "";
        public static Texture2D WinnerPortrait, Background;
        public static RenderTarget2D PixelatedBg;
        public static Microsoft.Xna.Framework.Content.ContentManager Content;

        public static int P1X = 0, P1Y = 0, P2X = 0, P2Y = 0;
        public static bool P1Locked = false, P2Locked = false;

        public static int P1Score = 0, P2Score = 0, CurrentRound = 1, TotalRoundsPlayed = 0;
        public static float RoundTimer = 90f, RoundOverTimer = 0f;
        public static bool IsRoundOver = false;

        public static int[,] P1Stats = new int[3, 4], P2Stats = new int[3, 4];

        public static GameState UpdateCharacterSelect()
        {
            if (!P1Locked)
            {
                if (InputManager.IsKeyPressed(Keys.D) && P1X < 1) { P1X++; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.A) && P1X > 0) { P1X--; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.S) && P1Y < 1) { P1Y++; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.W) && P1Y > 0) { P1Y--; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.Space)) { P1Locked = true; AudioManager.PlaySelect(); }
            }

            if (!P2Locked)
            {
                if (InputManager.IsKeyPressed(Keys.Right) && P2X < 1) { P2X++; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.Left) && P2X > 0) { P2X--; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.Down) && P2Y < 1) { P2Y++; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.Up) && P2Y > 0) { P2Y--; AudioManager.PlayNav(); }
                if (InputManager.IsKeyPressed(Keys.Enter)) { P2Locked = true; AudioManager.PlaySelect(); }
            }

            if (P1Locked && P2Locked)
            {
                var p1Anim = new AnimationManager();
                p1Anim.AddAnimation("Idle", new Animation(Content.Load<Texture2D>("P1_Idle"), 7, 0.15f));
                p1Anim.AddAnimation("Walk", new Animation(Content.Load<Texture2D>("P1_Walk"), 7, 0.1f));
                p1Anim.AddAnimation("Jump", new Animation(Content.Load<Texture2D>("P1_Jump"), 5, 0.15f));
                p1Anim.AddAnimation("Punch", new Animation(Content.Load<Texture2D>("P1_Punch"), 7, 0.06f));
                p1Anim.AddAnimation("Hit", new Animation(Content.Load<Texture2D>("P1_Hit"), 3, 0.15f));
                p1Anim.AddAnimation("Skill1", new Animation(Content.Load<Texture2D>("P1_Skill1"), 7, 0.08f)); 
                p1Anim.AddAnimation("Skill2", new Animation(Content.Load<Texture2D>("P1_Skill2"), 7, 0.08f)); 

                var p2Anim = new AnimationManager();
                p2Anim.AddAnimation("Idle", new Animation(Content.Load<Texture2D>("P2_Idle"), 7, 0.15f));
                p2Anim.AddAnimation("Walk", new Animation(Content.Load<Texture2D>("P2_Walk"), 7, 0.1f));
                p2Anim.AddAnimation("Jump", new Animation(Content.Load<Texture2D>("P2_Jump"), 5, 0.15f));
                p2Anim.AddAnimation("Punch", new Animation(Content.Load<Texture2D>("P2_Punch"), 7, 0.06f));
                p2Anim.AddAnimation("Hit", new Animation(Content.Load<Texture2D>("P2_Hit"), 3, 0.15f));
                p2Anim.AddAnimation("Skill1", new Animation(Content.Load<Texture2D>("P2_Skill1"), 7, 0.08f)); 
                p2Anim.AddAnimation("Skill2", new Animation(Content.Load<Texture2D>("P2_Skill2"), 7, 0.08f)); 

                int p1Index = P1Y * 2 + P1X, p2Index = P2Y * 2 + P2X;
                P1Name = HocaNames[p1Index];
                P2Name = HocaNames[p2Index];

                Player1 = new Player(HocaTextures[p1Index], p1Anim, new Vector2(250, 460), SpriteEffects.None);
                Player2 = new Player(HocaTextures[p2Index], p2Anim, new Vector2(850, 460), SpriteEffects.FlipHorizontally);

                AssignStats(Player1, P1Name);
                AssignStats(Player2, P2Name);
                
                P1Locked = P2Locked = false;
                P1Score = P2Score = TotalRoundsPlayed = 0; 
                CurrentRound = 1; RoundTimer = 90f; IsRoundOver = false;

                return GameState.Playing;
            }
            return GameState.CharacterSelect;
        }

        private static void AssignStats(Player p, string name)
        {
            if (name == "Selman") p.SetStats(200, 5, 10, 4f);
            else if (name == "Can") p.SetStats(100, 20, 40, 9f);
            else if (name == "Efe") p.SetStats(150, 12, 25, 6f);
            else if (name == "Onur") p.SetStats(120, 15, 30, 7.5f);
        }

        public static void DrawCharacterSelect(SpriteBatch sb, SpriteFont font, float centerX, Texture2D pixel, GameTime gameTime)
        {
            if (PixelatedBg != null) sb.Draw(PixelatedBg, new Rectangle(0, 0, 1280, 720), Color.White);
            sb.Draw(pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.5f);

            sb.End(); sb.Begin(samplerState: SamplerState.LinearClamp);

            UIHelper.DrawShadowTextCentered(sb, font, "CHARACTER SELECT", new Vector2(centerX, 80), Color.White, 1.2f);
            
            int p1StartX = 200, p2StartX = 880, startY = 180, boxSize = 120, spacing = 20; 

            for (int x = 0; x < 2; x++)
            {
                for (int y = 0; y < 2; y++)
                {
                    int index = y * 2 + x;
                    int bX = x * (boxSize + spacing), bY = y * (boxSize + spacing);

                    Rectangle boxP1 = new Rectangle(p1StartX + bX, startY + bY, boxSize, boxSize);
                    sb.Draw(HocaTextures[index], boxP1, Color.White); 
                    UIHelper.DrawShadowTextCentered(sb, font, HocaNames[index], new Vector2(boxP1.Center.X, boxP1.Bottom + 15), Color.LightGray, 0.8f);

                    Rectangle boxP2 = new Rectangle(p2StartX + bX, startY + bY, boxSize, boxSize);
                    sb.Draw(HocaTextures[index], boxP2, Color.White);
                    UIHelper.DrawShadowTextCentered(sb, font, HocaNames[index], new Vector2(boxP2.Center.X, boxP2.Bottom + 15), Color.LightGray, 0.8f);
                }
            }

            Rectangle p1Box = new Rectangle(p1StartX + P1X * (boxSize + spacing), startY + P1Y * (boxSize + spacing), boxSize, boxSize);
            UIHelper.DrawThickHollowRectangle(sb, pixel, p1Box, P1Locked ? Color.DarkRed : Color.Red, 4);
            UIHelper.DrawShadowTextCentered(sb, font, "P1", new Vector2(p1Box.Center.X, p1Box.Top - 20), Color.Red, 1.1f);

            Rectangle p2Box = new Rectangle(p2StartX + P2X * (boxSize + spacing), startY + P2Y * (boxSize + spacing), boxSize, boxSize);
            UIHelper.DrawThickHollowRectangle(sb, pixel, p2Box, P2Locked ? Color.DarkBlue : Color.DeepSkyBlue, 4);
            UIHelper.DrawShadowTextCentered(sb, font, "P2", new Vector2(p2Box.Center.X, p2Box.Top - 20), Color.DeepSkyBlue, 1.1f);

            UIHelper.DrawPulsingTextCentered(sb, font, "P1 (WASD) - SPACE to Lock", new Vector2(p1StartX + boxSize + 10, 580), Color.Red, gameTime, 0.9f);
            UIHelper.DrawPulsingTextCentered(sb, font, "P2 (ARROWS) - ENTER to Lock", new Vector2(p2StartX + boxSize + 10, 580), Color.DeepSkyBlue, gameTime, 0.9f);
            
            sb.End(); sb.Begin(samplerState: SamplerState.PointClamp);
        }

        public static GameState UpdatePlaying(GameTime gameTime)
        {
            if (IsRoundOver)
            {
                RoundOverTimer -= (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (RoundOverTimer <= 0)
                {
                    if (P1Score >= 2 || P2Score >= 2)
                    {
                        WinnerName = P1Score >= 2 ? P1Name : P2Name;
                        WinnerPortrait = P1Score >= 2 ? Player1.PortraitTexture : Player2.PortraitTexture;
                        return GameState.GameOver;
                    }
                    
                    CurrentRound++; RoundTimer = 90f; IsRoundOver = false;
                    Player1.ResetForNewRound(new Vector2(250, 460), SpriteEffects.None);
                    Player2.ResetForNewRound(new Vector2(850, 460), SpriteEffects.FlipHorizontally);
                }
                return GameState.Playing; 
            }

            RoundTimer = Math.Max(0, RoundTimer - (float)gameTime.ElapsedGameTime.TotalSeconds);

            Player1.Update(gameTime, InputManager.IsKeyDown(Keys.A), InputManager.IsKeyDown(Keys.D), InputManager.IsKeyPressed(Keys.W), InputManager.IsKeyPressed(Keys.R), InputManager.IsKeyDown(Keys.T), InputManager.IsKeyPressed(Keys.F), InputManager.IsKeyPressed(Keys.G));
            Player2.Update(gameTime, InputManager.IsKeyDown(Keys.Left), InputManager.IsKeyDown(Keys.Right), InputManager.IsKeyPressed(Keys.Up), InputManager.IsKeyPressed(Keys.NumPad0) || InputManager.IsKeyPressed(Keys.D0), InputManager.IsKeyDown(Keys.NumPad1) || InputManager.IsKeyDown(Keys.D1), InputManager.IsKeyPressed(Keys.NumPad2) || InputManager.IsKeyPressed(Keys.D2), InputManager.IsKeyPressed(Keys.NumPad3) || InputManager.IsKeyPressed(Keys.D3));

            if (Player1.Hitbox.IsColliding(Player2.Hitbox) && Player1.State != PlayerState.Jump && Player2.State != PlayerState.Jump)
            {
                float p1Center = Player1.Position.X + (Player1.Width / 2f), p2Center = Player2.Position.X + (Player2.Width / 2f);
                float push = 8f;
                if (p1Center < p2Center) { Player1.Position = new Vector2(Player1.Position.X - push, Player1.Position.Y); Player2.Position = new Vector2(Player2.Position.X + push, Player2.Position.Y); }
                else { Player1.Position = new Vector2(Player1.Position.X + push, Player1.Position.Y); Player2.Position = new Vector2(Player2.Position.X - push, Player2.Position.Y); }
            }

            CheckCollisions();

            if ((Player1.Health <= 0 || Player2.Health <= 0 || RoundTimer <= 0) && !IsRoundOver)
            {
                int r = CurrentRound - 1;
                if (r < 3) 
                {
                    P1Stats[r, 0] = Player1.RoundDamageDealt; P1Stats[r, 1] = Player1.RoundShieldUses;
                    P1Stats[r, 2] = Player1.RoundSkill1Uses; P1Stats[r, 3] = Player1.RoundSkill2Uses;
                    P2Stats[r, 0] = Player2.RoundDamageDealt; P2Stats[r, 1] = Player2.RoundShieldUses;
                    P2Stats[r, 2] = Player2.RoundSkill1Uses; P2Stats[r, 3] = Player2.RoundSkill2Uses;
                    TotalRoundsPlayed++;
                }

                if (Player1.Health > Player2.Health) { P1Score++; RoundEndMessage = $"{P1Name} WINS ROUND {CurrentRound}!"; }
                else if (Player2.Health > Player1.Health) { P2Score++; RoundEndMessage = $"{P2Name} WINS ROUND {CurrentRound}!"; }
                else { RoundEndMessage = $"ROUND {CurrentRound} DRAW!"; }

                IsRoundOver = true; RoundOverTimer = 3f; 
            }

            return GameState.Playing;
        }

        private static void CheckCollisions()
        {
            if (Player1.IsSkill1ProjActive && Player2.IsProjectileActive && Player1.GetSkill1ProjBounds().Intersects(Player2.GetProjectileBounds())) { Player1.IsSkill1ProjActive = Player2.IsProjectileActive = false; AudioManager.PlaySelect(); }
            if (Player2.IsSkill1ProjActive && Player1.IsProjectileActive && Player2.GetSkill1ProjBounds().Intersects(Player1.GetProjectileBounds())) { Player2.IsSkill1ProjActive = Player1.IsProjectileActive = false; AudioManager.PlaySelect(); }

            if (Player1.IsProjectileActive && Player1.GetProjectileBounds().Intersects(Player2.Hitbox.Bounds)) { Player2.TakeDamage(5); Player1.RoundDamageDealt += 5; Player2.Position = new Vector2(Player2.Position.X + (Player1.ProjectileDir * 120f), Player2.Position.Y); Player1.IsProjectileActive = false; AudioManager.PlaySelect(); }
            if (Player2.IsProjectileActive && Player2.GetProjectileBounds().Intersects(Player1.Hitbox.Bounds)) { Player1.TakeDamage(5); Player2.RoundDamageDealt += 5; Player1.Position = new Vector2(Player1.Position.X + (Player2.ProjectileDir * 120f), Player1.Position.Y); Player2.IsProjectileActive = false; AudioManager.PlaySelect(); }

            if (Player1.IsSkill1ProjActive && Player1.GetSkill1ProjBounds().Intersects(Player2.Hitbox.Bounds)) { Player2.TakeDamage(Player1.SkillDamage); Player1.RoundDamageDealt += Player1.SkillDamage; Player1.IsSkill1ProjActive = false; AudioManager.PlaySelect(); }
            if (Player2.IsSkill1ProjActive && Player2.GetSkill1ProjBounds().Intersects(Player1.Hitbox.Bounds)) { Player1.TakeDamage(Player2.SkillDamage); Player2.RoundDamageDealt += Player2.SkillDamage; Player2.IsSkill1ProjActive = false; AudioManager.PlaySelect(); }

            if (Player1.IsAttackingThisFrame && Player1.GetAttackBounds().Intersects(Player2.Hitbox.Bounds)) { int dmg = Player1.CurrentAttackType == 2 ? (int)(Player1.SkillDamage * 1.5f) : Player1.PunchDamage; Player2.TakeDamage(dmg); Player1.RoundDamageDealt += dmg; AudioManager.PlaySelect(); }
            if (Player2.IsAttackingThisFrame && Player2.GetAttackBounds().Intersects(Player1.Hitbox.Bounds)) { int dmg = Player2.CurrentAttackType == 2 ? (int)(Player2.SkillDamage * 1.5f) : Player2.PunchDamage; Player1.TakeDamage(dmg); Player2.RoundDamageDealt += dmg; AudioManager.PlaySelect(); }
        }

        public static void DrawPlaying(SpriteBatch sb, SpriteFont font, float centerX, Texture2D pixel, GameTime gameTime)
        {
            if (PixelatedBg != null) sb.Draw(PixelatedBg, new Rectangle(0, 0, 1280, 720), Color.White);

            Player1.Draw(sb); Player2.Draw(sb);

            if (Player1.IsProjectileActive) { var r = Player1.GetProjectileBounds(); UIHelper.DrawThickHollowRectangle(sb, pixel, r, Color.Cyan, 3); sb.Draw(pixel, r, Color.Cyan * 0.6f); }
            if (Player2.IsProjectileActive) { var r = Player2.GetProjectileBounds(); UIHelper.DrawThickHollowRectangle(sb, pixel, r, Color.Orange, 3); sb.Draw(pixel, r, Color.Orange * 0.6f); }
            if (Player1.IsSkill1ProjActive) { var r = Player1.GetSkill1ProjBounds(); UIHelper.DrawThickHollowRectangle(sb, pixel, r, Color.Magenta, 4); sb.Draw(pixel, r, Color.Magenta * 0.9f); }
            if (Player2.IsSkill1ProjActive) { var r = Player2.GetSkill1ProjBounds(); UIHelper.DrawThickHollowRectangle(sb, pixel, r, Color.LimeGreen, 4); sb.Draw(pixel, r, Color.LimeGreen * 0.9f); }

            sb.Draw(pixel, new Rectangle(0, 0, 1280, 110), Color.Black * 0.5f);
            sb.End(); sb.Begin(samplerState: SamplerState.LinearClamp);

            DrawPlayerUI(sb, font, pixel, Player1, P1Name, P1Score, 20, 15, Color.Red, Color.Cyan, false);
            DrawPlayerUI(sb, font, pixel, Player2, P2Name, P2Score, 1280 - 20 - 80, 15, Color.DeepSkyBlue, Color.Orange, true);

            Rectangle timeBox = new Rectangle((int)centerX - 80, 10, 160, 90);
            sb.Draw(pixel, timeBox, Color.Black * 0.85f); UIHelper.DrawThickHollowRectangle(sb, pixel, timeBox, Color.Gold, 3);
            UIHelper.DrawShadowTextCentered(sb, font, $"ROUND {CurrentRound}", new Vector2(centerX, 30), Color.Gold, 0.9f);
            UIHelper.DrawShadowTextCentered(sb, font, Math.Max(0, (int)RoundTimer).ToString("D2"), new Vector2(centerX, 70), Color.White, 1.6f);

            if (IsRoundOver)
            {
                sb.Draw(pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.6f);
                UIHelper.DrawPulsingTextCentered(sb, font, RoundEndMessage, new Vector2(centerX, 300), Color.Gold, gameTime, 2f);
            }

            sb.End(); sb.Begin(samplerState: SamplerState.PointClamp);
        }

        private static void DrawPlayerUI(SpriteBatch sb, SpriteFont font, Texture2D pixel, Player p, string name, int score, int portX, int topY, Color hpColor, Color stColor, bool isP2)
        {
            Rectangle portRect = new Rectangle(portX, topY, 80, 80);
            sb.Draw(p.PortraitTexture, portRect, Color.White); 
            UIHelper.DrawThickHollowRectangle(sb, pixel, portRect, hpColor, 2);
            
            int barX = isP2 ? portRect.Left - 15 - 400 : portRect.Right + 15; 
            int barY = topY + 25; 
            
            UIHelper.DrawProgressBar(sb, pixel, new Rectangle(barX, barY, 400, 30), p.Health / (float)p.MaxHealth, hpColor, isP2);
            UIHelper.DrawProgressBar(sb, pixel, new Rectangle(barX, barY + 35, 400, 10), p.ShieldStamina / 100f, stColor, isP2);
            
            Vector2 namePos = isP2 ? new Vector2(portRect.Left - 15 - font.MeasureString(name).X, topY - 2) : new Vector2(barX, topY - 2);
            UIHelper.DrawShadowText(sb, font, name, namePos, Color.White); 
            
            int winBoxX = isP2 ? barX + 400 - 120 : barX;
            sb.Draw(pixel, new Rectangle(winBoxX, barY + 50, 120, 25), Color.Black * 0.7f);
            UIHelper.DrawThickHollowRectangle(sb, pixel, new Rectangle(winBoxX, barY + 50, 120, 25), Color.Gold, 1);
            
            string scoreTxt = $"WINS: {score}";
            Vector2 scorePos = isP2 ? new Vector2(barX + 400 - font.MeasureString(scoreTxt).X - 10, barY + 53) : new Vector2(barX + 10, barY + 53);
            UIHelper.DrawShadowText(sb, font, scoreTxt, scorePos, Color.Gold);
        }

        public static void DrawGameOver(SpriteBatch sb, SpriteFont font, float centerX, Texture2D pixel, GameTime gameTime)
        {
            if (PixelatedBg != null) sb.Draw(PixelatedBg, new Rectangle(0, 0, 1280, 720), Color.White);
            sb.End(); sb.Begin(samplerState: SamplerState.LinearClamp);

            sb.Draw(pixel, new Rectangle(0, 0, 1280, 720), Color.Black * 0.8f);
            UIHelper.DrawPulsingTextCentered(sb, font, "MATCH OVER", new Vector2(centerX, 50), Color.Crimson, gameTime, 1.5f);
            
            if (WinnerPortrait != null)
            {
                Rectangle portraitRect = new Rectangle((int)centerX - 40, 90, 80, 80);
                sb.Draw(WinnerPortrait, portraitRect, Color.White);
                UIHelper.DrawThickHollowRectangle(sb, pixel, portraitRect, Color.Gold, 3);
            }
            UIHelper.DrawShadowTextCentered(sb, font, $"{WinnerName} WINS!", new Vector2(centerX, 200), Color.Gold, 1.2f);

            Rectangle statBox = new Rectangle(140, 240, 1000, 380);
            sb.Draw(pixel, statBox, Color.Black * 0.9f);
            UIHelper.DrawThickHollowRectangle(sb, pixel, statBox, Color.Gold, 4);

            UIHelper.DrawShadowTextCentered(sb, font, $"{P1Name} STATS", new Vector2(350, 280), Color.Red, 1.2f);
            UIHelper.DrawShadowTextCentered(sb, font, $"{P2Name} STATS", new Vector2(930, 280), Color.DeepSkyBlue, 1.2f);

            for(int i = 0; i < TotalRoundsPlayed; i++)
            {
                int yPos = 340 + (i * 90);
                UIHelper.DrawShadowTextCentered(sb, font, $"ROUND {i+1}", new Vector2(centerX, yPos), Color.LightGray, 1f);
                UIHelper.DrawShadowTextCentered(sb, font, $"DMG: {P1Stats[i,0]}   |   SHIELD: {P1Stats[i,1]}\nSKILL: {P1Stats[i,2]}   |   ULT: {P1Stats[i,3]}", new Vector2(350, yPos + 10), Color.White, 0.8f);
                UIHelper.DrawShadowTextCentered(sb, font, $"DMG: {P2Stats[i,0]}   |   SHIELD: {P2Stats[i,1]}\nSKILL: {P2Stats[i,2]}   |   ULT: {P2Stats[i,3]}", new Vector2(930, yPos + 10), Color.White, 0.8f);
            }

            UIHelper.DrawPulsingTextCentered(sb, font, "Press R to Rematch", new Vector2(centerX, 650), Color.White, gameTime, 0.9f);
            UIHelper.DrawShadowTextCentered(sb, font, "Press ESC for Settings", new Vector2(centerX, 690), Color.LightGray, 0.7f);

            sb.End(); sb.Begin(samplerState: SamplerState.PointClamp);
        }
    }
}