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
using Arcana.Enemies;
using Arcana.Shots;
using Arcana.Interactable;
using Arcana.Obstacles;

namespace Arcana.Engine
{
    class CharacterBase : ColBase
    {
        //Elements
        protected List<EnemyBase> enemies = new List<EnemyBase>();
        protected List<ShotBase> shots = new List<ShotBase>();

        //Hit info
        protected int maxHP = 300;
        protected int HP = 300;
        protected bool invulnerable = false;
        protected float invTimer = 0f, invInterval = 500f;

        //shoot info
        protected bool shooting = false, shootAnimate = false;
        protected float shootTimer = 0f, shootInterval = 100f;

        //Sprite info
        protected Texture2D characterSheet;
        protected float runTimer = 0f, runInterval = 100f,
            idleTimer = 0f, idleInterval = 250f;
        protected Vector2 spriteFrame;
        protected int spriteRunLenght = 7;
        protected int[] spriteIdlePattern = { 0, 1, 2, 1 };
        protected Color spriteColor = Color.White, transperant = new Color(100, 100, 100, 150);

        //Hitbox info
        protected Vector2 hitLoc = new Vector2();
        protected Rectangle hitBox = new Rectangle();
        protected Vector2 aimLoc = new Vector2();

        //Prompt info
        public bool moveRight = false, moveLeft = false, moveJump = false, 
            moveShoot = false;

        public CharacterBase(Game game, SpriteBatch spriteBatch, int startX, int startY, String sprite)
            : base(game, spriteBatch)
        {
            setCharPosition(startX, startY);
            this.characterSheet = game.Content.Load<Texture2D>("Character\\" + sprite);
        }

        public void setStage(Stage levelStage)
        {
            this.levelStage = levelStage;
        }
        public void setEnemies(List<EnemyBase> enemies)
        {
            this.enemies = enemies;
        }
        public void setObstacles(List<ObstacleBase> obstacles)
        {
            this.Obstacles = obstacles;
        }
        public void setStageOffset(Vector2 stageOffset)
        {
            this.StageOffset = stageOffset;
        }
        protected void setCharPosition(int xGrid, int yGrid)
        {
            spritePosition.X = xGrid * Stage.TileWidth;
            spritePosition.Y = (yGrid * -Stage.TileHeight) - (Stage.TileHeight * 3);
        }

        private void controls(GameTime gameTime)
        {
            #region direction
            if (moveRight && !bumpRight)// check right
            {
                if (!jumping && !shootAnimate)
                {
                    spriteFrame.Y = 4;
                }

                CurrentDirHor = Direction.right;
                spriteMove = new Vector2(+move + (acceleration * currentAccel), 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                moveSprite(spriteMove);
                moving = true;
            }
            else if (moveLeft && !bumpLeft)//check left
            {
                if (!jumping && !shootAnimate)
                {
                    spriteFrame.Y = 9;
                }

                CurrentDirHor = Direction.left;
                spriteMove = new Vector2(-move - (acceleration * currentAccel), 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                moveSprite(spriteMove);
                moving = true;
            }
            #endregion
            checkBumpHor(gameTime, CurrentDirHor);

            #region jump
            if (moveJump && !jumping && !jumpLock && !falling)//check jump
            {
                jumping = true;
                currentState = State.jump;
                jumpLock = true;

                spriteFrame.X = 0;
                spriteNum = 0;
                if (CurrentDirHor == Direction.right)
                {
                    spriteFrame.Y = 2;
                }
                else if (CurrentDirHor == Direction.left)
                {
                    spriteFrame.Y = 7;
                }
            }

            if (jumping)
            {
                if (currentJump < jumpHeight)
                {
                    if (!bumpTop)
                    {
                        spriteMove = new Vector2(0, -jumpSpeed) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        moveSprite(spriteMove);
                        currentJump += jumpSpeed;
                    }
                    else
                    {
                        currentJump += jumpHeight;
                    }
                }
                else
                {
                    currentState = State.hang;
                }
            }
            #endregion
            checkState(gameTime, currentState);

            #region shoot
            if (moveShoot && !shooting)//check shoot
            {
                shoot();
                shooting = true;
                shootAnimate = true;
                spriteFrame.X = 0;
                spriteNum = 0;
                if (CurrentDirHor == Direction.right)
                {
                    spriteFrame.Y = 3;
                }
                else if (CurrentDirHor == Direction.left)
                {
                    spriteFrame.Y = 8;
                }
            }
            if (shootAnimate)
            {
                animateShoot(gameTime);
            }
            //if (ReleaseKey(Keys.X))
            //{
            //    shooting = false;
            //}
            #endregion

            #region releaseDirection
            if (!moveRight && !moveLeft)//stop move
            {
                if (moving)
                {
                    if (!falling)
                    {
                        spriteFrame.X = 0;
                    }
                    moving = false;
                }
                currentAccel = 0;
            }
            #endregion
        }
        private void accelerateMove(GameTime gameTime)
        {
            accelTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (accelTimer > accelInterval)
            {
                if (currentAccel < accelLimit)
                {
                    currentAccel++;
                }
                accelTimer = 0f;
            }
        }
        private void animateShoot(GameTime gameTime)
        {
            shootTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (shootTimer > shootInterval && !invulnerable)
            {
                shootAnimate = false;
                shootTimer = 0;
            }
        }
        private void adjustOffset()
        {
            if ((spritePosition.Y + StageOffset.Y + SpriteHeight) > OffsetBorder.Bottom)
            {
                int borderDimension = OffsetBorder.Bottom;
                int spriteDimension = Convert.ToInt32(spritePosition.Y + StageOffset.Y + SpriteHeight);
                int difference = spriteDimension - borderDimension;
                StageOffset = new Vector2(StageOffset.X, StageOffset.Y - difference);
            }
            if ((spritePosition.Y + StageOffset.Y) < OffsetBorder.Top)
            {
                int borderDimension = OffsetBorder.Top;
                int spriteDimension = Convert.ToInt32(spritePosition.Y + StageOffset.Y);
                int difference = spriteDimension - borderDimension;
                StageOffset = new Vector2(StageOffset.X, StageOffset.Y - difference);
            }
            if ((spritePosition.X + StageOffset.X + SpriteWidth) > OffsetBorder.Right)
            {
                int borderDimension = OffsetBorder.Right;
                int spriteDimension = Convert.ToInt32(spritePosition.X + StageOffset.X + SpriteWidth);
                int difference = spriteDimension - borderDimension;
                StageOffset = new Vector2(StageOffset.X - difference, StageOffset.Y);
            }
            if ((spritePosition.X + StageOffset.X) < OffsetBorder.Left)
            {
                int borderDimension = OffsetBorder.Left;
                int spriteDimension = Convert.ToInt32(spritePosition.X + StageOffset.X);
                int difference = spriteDimension - borderDimension;
                StageOffset = new Vector2(StageOffset.X - difference, StageOffset.Y);
            }
        }

        protected override void jumpState(GameTime gameTime)
        {
            base.jumpState(gameTime);
            spriteFrame.X = 0;
        }
        protected override void fallState(GameTime gameTime)
        {
            if (falling)
            {
                spriteMove = new Vector2(0, +fall) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                moveSprite(spriteMove);
            }

            base.fallState(gameTime);

            if (!invulnerable && !shootAnimate)
            {
                if (CurrentDirHor == Direction.right)
                {
                    spriteFrame.Y = 2;
                }
                else if (CurrentDirHor == Direction.left)
                {
                    spriteFrame.Y = 7;
                }
                spriteFrame.X = 0;
            }
        }
        protected override void stationaryState(GameTime gameTime)
        {
            base.stationaryState(gameTime);
            moveJump = false;

            if (!shootAnimate)
            {
                if (moving)
                {
                    runTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                    if (runTimer > runInterval && !invulnerable)
                    {
                        if (spriteNum < spriteRunLenght)
                        {
                            spriteNum++;
                        }
                        else
                        {
                            spriteNum = 0;
                        }
                        spriteFrame.X = spriteNum;
                        runTimer = 0f;
                    }
                    accelerateMove(gameTime);
                }
                else
                {
                    if (spriteFrame.X > 2)
                    {
                        spriteNum = 0;
                        spriteFrame.X = spriteIdlePattern[spriteNum];
                    }

                    if (CurrentDirHor == Direction.right)
                    {
                        spriteFrame.Y = 0;
                    }
                    else if (CurrentDirHor == Direction.left)
                    {
                        spriteFrame.Y = 5;
                    }

                    idleTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                    if (idleTimer > idleInterval)
                    {
                        if (spriteNum < spriteIdlePattern.Length - 1 && !invulnerable)
                        {
                            spriteNum++;
                        }
                        else
                        {
                            spriteNum = 0;
                        }
                        spriteFrame.X = spriteIdlePattern[spriteNum];
                        idleTimer = 0f;
                    }
                }
            }
        }
        public override void moveSprite(Vector2 spriteMove)
        {
            base.moveSprite(spriteMove);
            hitLoc += spriteMove;
            aimLoc += spriteMove;
            hitBox = new Rectangle((int)hitLoc.X, (int)hitLoc.Y, hitBox.Width, hitBox.Height);
        }

        private void enemyInteract(GameTime gameTime)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                if (!invulnerable)
                {
                    for (int a = 0; a < enemies[i].getHitRecs().Count; a++)
                    {
                        if (hitBox.Intersects(enemies[i].getHitRecs()[a]))
                        {
                            HP -= 1;
                            invulnerable = true;
                            spriteNum = 0;
                            spriteFrame.X = 0;
                            if (CurrentDirHor == Direction.right)
                            {
                                spriteFrame.Y = 1;
                            }
                            else if (CurrentDirHor == Direction.left)
                            {
                                spriteFrame.Y = 6;
                            }
                            break;
                        }
                    }

                    for (int a = 0; a < enemies[i].getPartRecs().Count; a++)
                    {
                        if (hitBox.Intersects(enemies[i].getPartRecs()[a]))
                        {
                            HP -= 1;
                            invulnerable = true;
                            break;
                        }
                    }
                }

                enemies[i].resetTrigers();
                for (int a = 0; a < enemies[i].getAlertRecs().Count; a++)
                {
                    if (hitBox.Intersects(enemies[i].getAlertRecs()[a]))
                    {
                        enemies[i].trigerAlert(a);
                    }
                }
            }

            //enemyHit();

            if (invulnerable)
            {
                spriteNum = 0;
                spriteFrame.X = 0;
                if (CurrentDirHor == Direction.right)
                {
                    spriteFrame.Y = 1;
                }
                else if (CurrentDirHor == Direction.left)
                {
                    spriteFrame.Y = 6;
                }

                invTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (spriteColor == Color.White)
                {
                    spriteColor = transperant;
                }
                else
                {
                    spriteColor = Color.White;
                }
                if (invTimer > invInterval)
                {
                    invulnerable = false;
                    spriteColor = Color.White;
                    invTimer = 0f;
                }
            }
        }
        //private void enemyHit()
        //{
        //    for (int i = 0; i < shots.Count; i++)
        //    {
        //        for (int a = 0; a < enemies.Count; a++)
        //        {
        //            for (int b = 0; b < enemies[a].getHitRecs().Count; b++)
        //            {
        //                if (shots[i].getShotRec().Intersects(enemies[a].getHitRecs()[b]))
        //                {
        //                    enemies[a].HP1 -= 1;
        //                    removeShot(i);
        //                    i--;
        //                    break;
        //                }
        //            }

        //            if (enemies[a].HP1 <= 0)
        //            {
        //                game.Components.Remove(enemies[a]);
        //                enemies.RemoveAt(a);
        //                a--;
        //            }
        //        }
        //    }
        //}
        private void shoot()
        {
            int counter = shots.Count;
            //shots.Add(new BasicShot(game, spriteBatch,stats, levelStage, aimLoc, currentDirHor, 1,1));
            game.Components.Add(shots[counter]);
        }
        private void removeShot(int index)
        {
            game.Components.Remove(shots[index]);
            shots.RemoveAt(index);
        }
        private void removeShotCheck()
        {
            for (int i = 0; i < shots.Count; i++)
            {
                if (shots[i].getRemoveFlag())
                {
                    game.Components.Remove(shots[i]);
                    shots.RemoveAt(i);
                    i--;
                }
            }
        }

        public override void Initialize()
        {
            adjustOffset();

            //Sprite info
            this.SpriteWidth = 40;
            this.SpriteHeight = 80;

            //Direction info
            this.move = 100;
            this.acceleration = 100;
            this.accelLimit = 2;
            this.currentAccel = 0;
            this.fall = 400;
            this.jumpSpeed = 500;
            this.jumpHeight = 8399;
            this.currentJump = 0;

            //Border inset
            this.borderInsetUD = 2;
            this.borderInsetLR = 4;

            base.Initialize();

            int hitInset = 3;

            hitLoc = new Vector2(BorderRecs[(int)borderLoc.up].X + hitInset, BorderRecs[(int)borderLoc.up].Y + hitInset);
            hitBox = new Rectangle(BorderRecs[(int)borderLoc.up].X + hitInset,
               BorderRecs[(int)borderLoc.up].Y + hitInset,
               BorderRecs[(int)borderLoc.right].X - BorderRecs[(int)borderLoc.left].X + 1 - (hitInset * 2),
               BorderRecs[(int)borderLoc.down].Y - BorderRecs[(int)borderLoc.up].Y + 1 - (hitInset * 2));
            aimLoc = new Vector2(BorderRecs[(int)borderLoc.up].X + (BorderRecs[(int)borderLoc.up].Width / 2),
                BorderRecs[(int)borderLoc.left].Y + (BorderRecs[(int)borderLoc.left].Height / 2));
        }
        public override void Update(GameTime gameTime)
        {
            if (AllowControls)
            {
                controls(gameTime);
                //adjustOffset();
                enemyInteract(gameTime);
                removeShotCheck();
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));

            for (int i = 0; i < 4; i++)
            {
                spriteBatch.Draw(dot, StageOffset + borderLocations[i], BorderRecs[i], Color.Red);
            }
            spriteSourceRect = new Rectangle(Convert.ToInt32(spriteFrame.X) * SpriteWidth, Convert.ToInt32(spriteFrame.Y) * SpriteHeight, SpriteWidth, SpriteHeight);
            spriteBatch.Draw(characterSheet, new Vector2(0, -1) + spritePosition + StageOffset, spriteSourceRect, spriteColor, 0, new Vector2(0, 0), 1, SpriteEffects.None, 0);

            spriteBatch.End();
        }

        public Rectangle HitBox
        {
            get { return hitBox; }
            set { hitBox = value; }
        }
    }
}
