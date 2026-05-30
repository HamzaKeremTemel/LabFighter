using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Lab_Fighter
{
    public enum PlayerState { Idle, Walk, Jump, Punch, Hit, Skill1, Skill2 }

    public class Player
    {
        // Kapsül makarasıyla her şeye private set koydum (Kerem)
        public Texture2D PortraitTexture { get; private set; } 
        public AnimationManager AnimManager { get; private set; }
        public Vector2 Position { get; set; } 
        
        public int MaxHealth { get; private set; }
        public int Health { get; private set; }
        public int PunchDamage { get; private set; }
        public int SkillDamage { get; private set; }
        public float StaminaRegenRate { get; private set; } 
        
        // Başlangıç değerlerini direkt burada atadım çorba olmasın (Kerem)
        public float Speed { get; private set; } = 6f; 
        public int Width { get; private set; } = 140;
        public int Height { get; private set; } = 260;
        public Collider Hitbox { get; private set; } = new Collider();

        public PlayerState State { get; private set; }
        public SpriteEffects Facing { get; private set; } 
        
        public float ShieldStamina { get; private set; } = 100f;
        public bool IsAttackingThisFrame { get; private set; }
        public int CurrentAttackType { get; private set; }

        public bool IsProjectileActive { get; set; }
        public Vector2 ProjectilePos { get; set; }
        public int ProjectileDir { get; private set; }

        public bool IsSkill1ProjActive { get; set; }
        public Vector2 Skill1ProjPos { get; set; }
        public int Skill1ProjDir { get; private set; }

        // Maç sonu ekranında çıkacak statlar (Kerem)
        public int RoundDamageDealt, RoundShieldUses, RoundSkill1Uses, RoundSkill2Uses;

        // Fizik ve yerçekimi değişkenleri (Kerem)
        private float VelocityY = 0f, gravity = 0.5f, jumpStrength = -19f, groundLevel = 460f; 
        private bool isJumping = false, isPunching = false, isSkill1 = false, isSkill2 = false, isHit = false;

        // Ulti TP değişkenleri ve küre gecikmesi (Kerem)
        private float preSkill2PosX, skill1Timer = 0f;
        private bool isTeleported = false, hasFiredSkill1ThisAnim = false;

        public Player(Texture2D portrait, AnimationManager animManager, Vector2 startPos, SpriteEffects startFacing)
        {
            PortraitTexture = portrait; AnimManager = animManager; Position = startPos; Facing = startFacing; 
            State = PlayerState.Idle; AnimManager.Play("Idle");
        }

        public void SetStats(int maxHp, int punchDmg, int skillDmg, float staminaRegen)
        {
            MaxHealth = maxHp; Health = maxHp; PunchDamage = punchDmg; SkillDamage = skillDmg; StaminaRegenRate = staminaRegen;
        }

        public void ResetForNewRound(Vector2 startPos, SpriteEffects startFacing)
        {
            if (isTeleported) Position = new Vector2(preSkill2PosX, Position.Y); // TP bug'ı önlemi (Kerem)
            Position = startPos; Facing = startFacing; Health = MaxHealth; ShieldStamina = 100f;
            State = PlayerState.Idle; AnimManager.Play("Idle");
            
            // Bütün bool ları tek satırda sıfırladım (Kerem)
            isPunching = isSkill1 = isSkill2 = isHit = isJumping = IsProjectileActive = IsSkill1ProjActive = isTeleported = hasFiredSkill1ThisAnim = false;
            VelocityY = skill1Timer = 0f;
            RoundDamageDealt = RoundShieldUses = RoundSkill1Uses = RoundSkill2Uses = 0;
        }

        public void Update(GameTime gameTime, bool btnLeft, bool btnRight, bool btnJump, bool btnPunch, bool btnShield, bool btnSkill1, bool btnSkill2)
        {
            IsAttackingThisFrame = false;
            float dt = (float)gameTime.ElapsedGameTime.TotalSeconds;

            // Stamina yenilenmesi (Kerem)
            ShieldStamina = MathHelper.Clamp(ShieldStamina + StaminaRegenRate * dt, 0, 100f);

            // Kalkan fırlatma (Kerem)
            if (btnShield && ShieldStamina >= 25f && !isHit && !isPunching && !isSkill1 && !isSkill2 && !isJumping && !IsProjectileActive)
            {
                IsProjectileActive = true; ShieldStamina -= 25f; ProjectileDir = Facing == SpriteEffects.None ? 1 : -1;
                ProjectilePos = new Vector2(Position.X + (Facing == SpriteEffects.None ? Width : -20), Position.Y + 20);
                RoundShieldUses++;
            }

            if (IsProjectileActive)
            {
                ProjectilePos = new Vector2(ProjectilePos.X + (ProjectileDir * 12f), ProjectilePos.Y);
                if (ProjectilePos.X < -100 || ProjectilePos.X > 1380) IsProjectileActive = false;
            }

            // Küre gecikme matematiği (Kerem)
            if (isSkill1 && !hasFiredSkill1ThisAnim)
            {
                skill1Timer += dt;
                if (skill1Timer >= 0.35f) 
                {
                    hasFiredSkill1ThisAnim = true; IsSkill1ProjActive = true; Skill1ProjDir = Facing == SpriteEffects.None ? 1 : -1;
                    Skill1ProjPos = new Vector2(Position.X + (Facing == SpriteEffects.None ? Width - 40 : -20), Position.Y + (Height / 2) - 20); 
                }
            }

            if (IsSkill1ProjActive)
            {
                Skill1ProjPos = new Vector2(Skill1ProjPos.X + (Skill1ProjDir * 15f), Skill1ProjPos.Y);
                if (Skill1ProjPos.X < -100 || Skill1ProjPos.X > 1380) IsSkill1ProjActive = false;
            }

            // Animasyon bitim kontrolleri (Kerem)
            if (isHit) { AnimManager.Play("Hit"); if (AnimManager.IsAnimationFinished()) { isHit = false; State = PlayerState.Idle; } }
            else if (isPunching) { AnimManager.Play("Punch"); if (AnimManager.IsAnimationFinished()) { isPunching = false; State = PlayerState.Idle; } }
            else if (isSkill1) { AnimManager.Play("Skill1"); if (AnimManager.IsAnimationFinished()) { isSkill1 = false; State = PlayerState.Idle; } }
            else if (isSkill2) 
            { 
                AnimManager.Play("Skill2"); 
                if (AnimManager.IsAnimationFinished()) 
                { 
                    isSkill2 = false; State = PlayerState.Idle; 
                    Position = new Vector2(preSkill2PosX, Position.Y); // Işınlanma geri dönüş
                    isTeleported = false;
                } 
            }
            else 
            {
                // Hareket ve yetenek tetikleyiciler (Kerem)
                bool isMoving = false;
                if (btnLeft) { Position = new Vector2(Position.X - Speed, Position.Y); Facing = SpriteEffects.FlipHorizontally; isMoving = true; }
                else if (btnRight) { Position = new Vector2(Position.X + Speed, Position.Y); Facing = SpriteEffects.None; isMoving = true; }

                if (btnJump && !isJumping && ShieldStamina >= 15f) { VelocityY = jumpStrength; isJumping = true; ShieldStamina -= 15f; }

                if (btnPunch && !isJumping) { isPunching = true; AnimManager.Reset("Punch"); State = PlayerState.Punch; IsAttackingThisFrame = true; CurrentAttackType = 0; }
                else if (btnSkill1 && !isJumping && !IsSkill1ProjActive && ShieldStamina >= 45f) { isSkill1 = true; AnimManager.Reset("Skill1"); State = PlayerState.Skill1; RoundSkill1Uses++; hasFiredSkill1ThisAnim = false; skill1Timer = 0f; ShieldStamina -= 45f; }
                else if (btnSkill2 && !isJumping && ShieldStamina >= 100f) { isSkill2 = true; AnimManager.Reset("Skill2"); State = PlayerState.Skill2; IsAttackingThisFrame = true; CurrentAttackType = 2; RoundSkill2Uses++; preSkill2PosX = Position.X; Position = new Vector2(Position.X + (Facing == SpriteEffects.None ? 150 : -150), Position.Y); isTeleported = true; ShieldStamina = 0f; }
                else { State = isJumping ? PlayerState.Jump : (isMoving ? PlayerState.Walk : PlayerState.Idle); }

                // Enum'u string'e çevirip uzun if/else ameleliğinden kurtulduk (Kerem)
                AnimManager.Play(State.ToString()); 
            }

            // Yerçekimi ve sınırlar (Kerem)
            VelocityY += gravity;
            Position = new Vector2(MathHelper.Clamp(Position.X, -20, 1140), Position.Y + VelocityY);

            if (Position.Y >= groundLevel) { Position = new Vector2(Position.X, groundLevel); VelocityY = 0f; isJumping = false; }

            Hitbox.Update(Position, Width, Height);
            AnimManager.Update(gameTime); 
        }

        public void TakeDamage(int damage)
        {
            if (isHit) return; // Zaten hasar yiyorsa tekrar yemesin (Çağan)
            Health = MathHelper.Max(0, Health - damage); // Sıfırın altına düşmesini engelleyen efsane metod (Kerem)
            isHit = true; isPunching = isSkill1 = isSkill2 = false;
            AnimManager.Reset("Hit"); State = PlayerState.Hit;
            if (isTeleported) { Position = new Vector2(preSkill2PosX, Position.Y); isTeleported = false; } // Ultideyken dayak yerse iptal olur
        }

        // Hitbox ları lambda ile tek satıra indirdim (Kerem)
        public Rectangle GetProjectileBounds() => new Rectangle((int)ProjectilePos.X, (int)ProjectilePos.Y, 35, Height - 40);
        public Rectangle GetSkill1ProjBounds() => new Rectangle((int)Skill1ProjPos.X, (int)Skill1ProjPos.Y, 40, 40);

        public Rectangle GetAttackBounds()
        {
            int reach = CurrentAttackType == 2 ? 80 : 50; 
            int pCenter = (int)Position.X + (Width / 2);
            return Facing == SpriteEffects.None 
                ? new Rectangle(pCenter, (int)Position.Y, (Width / 2) + reach, Height)
                : new Rectangle(pCenter - (Width / 2) - reach, (int)Position.Y, (Width / 2) + reach, Height);
        }

        public void Draw(SpriteBatch sb) => AnimManager.Draw(sb, Position, Facing, 13);
    }
}