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
    class EmblemBuff : ShotBase
    {
        protected Texture2D emblemPic;
        protected SpriteFont baseFont;
        protected Emblems emblem;
        protected float timer = 0, limit = 0;
        protected List<ShotBase> allBuffs = new List<ShotBase>();
        protected Vector2 buffPosition = new Vector2(200, 90),
            buffOffset = new Vector2();

        public EmblemBuff(Game game, SpriteBatch spriteBatch, Stage levelStage, Stats stats,
            Emblems emblem, int level, List<ShotBase> allBuffs)
            : base(game, spriteBatch, levelStage, stats)
        {
            this.emblem = emblem;
            this.level = level;
            this.baseFont = game.Content.Load<SpriteFont>("Fonts\\testFont");
            this.allBuffs = allBuffs;
            this.emblemPic = game.Content.Load<Texture2D>("Emblem\\Buff\\" +  emblem.ToString() + "Buff");
        }

        protected virtual void OnRemove()
        {
            removeFlag = true;
            this.Dispose();
        }

        public virtual bool CheckUnique(ShotBase buff)
        {
            EmblemBuff trueBuff = (EmblemBuff)buff;
            if (this.emblem == trueBuff.emblem)
            {
                this.timer = 0;
                return false;
            }
            return true;
        }

        public override void Update(GameTime gameTime)
        {
            timer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (timer > limit && !removeFlag)
            {
                OnRemove();
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            buffOffset.X = allBuffs.IndexOf(this) * 40;

            if (emblemPic != null)
            {
                spriteBatch.Draw(emblemPic,buffPosition + buffOffset, null, Color.White,
                    0,new Vector2(emblemPic.Width/2,emblemPic.Height/2),0.8f,SpriteEffects.None,0);
            }

            int remainingTime = (int)Math.Ceiling((limit - timer) / 1000);
            spriteBatch.DrawString(baseFont, (remainingTime).ToString(), buffPosition + buffOffset, Color.Black,
                0, new Vector2(baseFont.MeasureString(remainingTime.ToString()).X/2, baseFont.MeasureString(remainingTime.ToString()).Y/2), 
                1f, SpriteEffects.None, 0);

            spriteBatch.End();
        }
        public override void Initialize()
        {
            switch (level)
            {
                case 1:
                    {
                        limit = 10000;
                        break;
                    }
                case 2:
                    {
                        limit = 15000;
                        break;
                    }
                case 3:
                    {
                        limit = 20000;
                        break;
                    }
                case 4:
                    {
                        limit = 25000;
                        break;
                    }
                case 5:
                    {
                        limit = 30000;
                        break;
                    }
                default:
                    break;
            }
        }
    }
}
