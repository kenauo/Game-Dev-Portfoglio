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
    class BasicShot : ShotBase
    {
        private float maxShotSize = 1;

        public BasicShot(Game game, SpriteBatch spriteBatch, Stage levelStage, Stats stats, Vector2 aimLoc, Direction currentDir, float maxShotSize)
            : base(game, spriteBatch, levelStage, stats)
        {
            //Set info
            this.shot = game.Content.Load<Texture2D>("Character\\FIRE");
            this.shotSpeed = 800;
            this.shotLimit = 200;
            this.inset = 10;

            //Parameter info
            this.shotOrigin = new Vector2(shot.Width / 2, shot.Height / 2);
            this.shotLoc = new Vector2(aimLoc.X - (shot.Width / 4) + shotOrigin.X, aimLoc.Y - (shot.Height / 2) + shotOrigin.Y);
            this.shotRec = new Rectangle((int)(shotLoc.X - shotOrigin.X) + inset, (int)(shotLoc.Y - shotOrigin.Y) + inset,
                shot.Width / 2 - (inset * 2), shot.Height - (inset * 2));
            this.shotDir = currentDir;
            this.shotSource = new Rectangle(shotFrame * (shot.Width / 2), 0, shot.Width / 2, shot.Height);

            if (maxShotSize >= 2)
            {
                this.maxShotSize = 2;
                this.damage *= 3;
            }
            else if (maxShotSize >= 1.5f)
            {
                this.maxShotSize = 1.5f;
                this.damage *= 2;
            }
        }

        public override void Update(GameTime gameTime)
        {
            bool removed = false;

            if (!Pierce)
            {
                for (int a = 0; a < levelStage.Tiles.Count; a++)
                {
                    if (shotRec.Intersects(levelStage.Tiles[a].TileRec))
                    {
                        removeFlag = true;
                        removed = true;
                        break;
                    }
                }
            }

            if (!removed)
            {
                shotTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (shotTimer > shotInterval)
                {
                    if (shotFrame == 0)
                    {
                        shotFrame = 1;
                    }
                    else
                    {
                        shotFrame = 0;
                    }
                    shotTimer = 0f;
                }

                if (shotSize < maxShotSize)
                {
                    shotSize += 0.25f;
                }

                shotSource = new Rectangle(shotFrame * (shot.Width / 2), 0, shot.Width / 2, shot.Height);

                if (shotDir == Direction.right)
                {
                    movePart(gameTime, new Vector2(shotSpeed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                }
                else if (shotDir == Direction.left)
                {
                    movePart(gameTime, new Vector2(-shotSpeed, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds);
                }

                shotCurrentMove++;
                if (shotCurrentMove > shotLimit)
                {
                    removeFlag = true;
                }
            }
        }

        public float MaxShotSize
        {
            get { return maxShotSize; }
            set { maxShotSize = value; }
        }
    }
}
