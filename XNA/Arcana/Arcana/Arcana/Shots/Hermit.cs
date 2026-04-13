using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Arcana.Engine;

namespace Arcana.Shots
{
    class Hermit : EmblemBuff
    {
        private LevelBase levelBase;
        private int shieldHP = 0, maxHP = 0;
        private Vector2 shieldSize = new Vector2(40,80);
        private Rectangle horRect = new Rectangle(), vertRect = new Rectangle();

        //Damage Show
        private int damagedNo = 0;
        private bool damageDisplay = false, damageStart = false;
        protected Vector2 damageDev = new Vector2();
        protected float damageDisplayTimer = 0f, damageDisplayInterval = 20f;

        public Hermit(Game game, SpriteBatch spriteBatch, Stage levelStage, Stats stats,
        Emblems emblem, int level, List<ShotBase> allBuffs, LevelBase levelBase)
            : base(game, spriteBatch, levelStage, stats, emblem, level, allBuffs)
        {
            MpCost = level * 20;
            this.levelBase = levelBase;
            levelBase.HermitShielded = true;

            if (level > 3)
            {
                levelBase.HermitRetri = true;
                levelBase.HermitRetriValue = 20;
                if (level == 5)
                {
                    levelBase.HermitRetriValue = 50;
                }
            }
            setShieldPos();
        }

        private void setShieldPos()
        {
            horRect = new Rectangle((int)(levelBase.Player.AimLoc.X - (shieldSize.Y / 2)),
                (int)(levelBase.Player.AimLoc.Y - (shieldSize.X / 2)), 
                (int)shieldSize.Y, (int)shieldSize.X);
            vertRect = new Rectangle((int)(levelBase.Player.AimLoc.X - (shieldSize.X / 2)),
                (int)(levelBase.Player.AimLoc.Y - (shieldSize.Y / 2)),
                (int)shieldSize.X, (int)shieldSize.Y);
        }
        protected void displayDamage(GameTime gameTime)
        {
            Rectangle hpBaseRec = new Rectangle(
                 horRect.X + (int) levelStage.StageOffset.X,
                 vertRect.Y + (int)levelStage.StageOffset.Y - 10,
                 (int) shieldSize.Y, 5);
            spriteBatch.Draw(dot, hpBaseRec, Color.White);
            hpBaseRec.Width = (int)(((float)shieldHP / maxHP) * shieldSize.Y);
            spriteBatch.Draw(dot, hpBaseRec, Color.Blue);

            if (damageStart)
            {
                damageDev = new Vector2();
                damageStart = false;
            }

            damageDisplayTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (damageDisplayTimer > damageDisplayInterval)
            {
                damageDev.Y += 2;
                damageDisplayTimer = 0f;
            }

            if (damageDev.Y >= 10)
            {
                damageDisplay = false;
            }

            //Vector2 damagePosition = new Vector2(0, (spritePosition.Y + (spriteHeight / 2) -
            //        (baseFont.MeasureString(damagedNo.ToString()).Y) / 2));


            //damagePosition.X = spritePosition.X - (spriteWidth / 2) + (baseFont.MeasureString(damagedNo.ToString()).X / 2) + 3;


            //spriteBatch.DrawString(baseFont, damagedNo.ToString(), damagePosition + damageDev + levelStage.StageOffset, Color.Red);
        }
        protected override void OnRemove()
        {
            levelBase.HermitShielded = false;
            levelBase.HermitRetri = false;
            levelBase.HermitInvuln = false;
            levelBase.HermitRetriValue = 0;
            base.OnRemove();
        }
        public void hitShield(int damage)
        {
            shieldHP -= damage;
            damagedNo = damage;
            damageDisplay = true;
            damageStart = true;
            if (shieldHP <= 0)
            {
                OnRemove();
            }
        }

        public override bool CheckUnique(ShotBase buff)
        {
            if (!base.CheckUnique(buff))
            {
                shieldHP = maxHP;
            }
            return base.CheckUnique(buff);
        }
        public override void Initialize()
        {
            base.Initialize();

            switch (level)
            {
                case 1:
                    {
                        shieldHP = (int)Math.Round((double) stats.StatValue[(int)statName.HP] / 2);
                        break;
                    }
                case 2:
                    {
                        shieldHP = stats.StatValue[(int)statName.HP];
                        break;
                    }
                case 3:
                    {
                        shieldHP = stats.StatValue[(int)statName.HP] * 2;
                        break;
                    }
                case 4:
                    {
                        shieldHP = stats.StatValue[(int)statName.HP] * 4;
                        break;
                    }
                case 5:
                    {
                        shieldHP = stats.StatValue[(int)statName.HP] * 8;
                        break;
                    }
                default:
                    break;
            }

            maxHP = shieldHP;
        }
        public override void Update(GameTime gameTime)
        {
            setShieldPos();
            base.Update(gameTime);
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));

            spriteBatch.Draw(dot, new Vector2(horRect.X, horRect.Y) + levelBase.Player.StageOffset, horRect, new Color(0, 0, 255, 50));
            spriteBatch.Draw(dot, new Vector2(vertRect.X, vertRect.Y) + levelBase.Player.StageOffset, vertRect, new Color(255, 0, 0, 50));

            if (damageDisplay)
            {
                displayDamage(gameTime);
            }
            
            spriteBatch.End();
            base.Draw(gameTime);
        }

        public Rectangle HorRect
        {
            get { return horRect; }
            set { horRect = value; }
        }
        public Rectangle VertRect
        {
            get { return vertRect; }
            set { vertRect = value; }
        }
    }
}
