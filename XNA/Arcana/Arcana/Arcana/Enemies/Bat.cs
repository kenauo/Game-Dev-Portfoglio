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
using Arcana.Enemies;
using Arcana.Shots;
using Arcana.Interactable;
using Arcana.Dialogue;
using Arcana.Plans;

namespace Arcana.Enemies
{
    enum SplitType {None,Dual,Disperse,DualX };
    enum AttackType { Swoop, Vert, Home };

    class Bat : EnemyBase
    {
        protected int[] batPattern = { 1, 2, 3, 1, 2, 1, 3 };
        protected float batTimer = 0, batInterval = 60f,
            devTimer = 0f, devInterval = 60f,
            devPartTimer = 0f, devPartInterval = 60f,
            currentDev = 8, partCurrentDev = 8;
        protected bool attacking = false, splitting = false;
        protected SpriteEffects flip = SpriteEffects.None;
        protected int moveLimit = 4;
        protected float currentMove = 0;
        protected AttackType attackType = AttackType.Swoop;
        protected SplitType splitType = SplitType.DualX;

        //Part info
        protected List<SpriteEffects> partFlip = new List<SpriteEffects>();
        protected List<Direction> partDirHor = new List<Direction>();
        protected List<Direction> partDirVer = new List<Direction>();
        protected List<float> partDev = new List<float>(), partTimer = new List<float>();
        protected int splits = 0;
        protected float splitTimer, splitInterval = 300;

        public Bat(Game game, SpriteBatch spriteBatch,Stage levelStage, List<ObstacleBase> obstacles, int xGrid, int yGrid,
            int HP, int damage, int defence, int loot)
            : base(game,spriteBatch,levelStage,obstacles,xGrid,yGrid, HP, damage, defence, loot)
        {
            this.originX = 20;
            this.originY = 20;
        }
        public Bat(Game game, SpriteBatch spriteBatch, Stage levelStage, float scale, int xGrid, int yGrid,
           int HP, int damage, int defence, int loot)
            : base(game, spriteBatch, levelStage, scale, xGrid, yGrid, HP, damage, defence, loot)
        {
            this.originX = 20;
            this.originY = 20;
        }

        public override void setStats(object[] stats)
        {
            base.setStats(stats);
            this.spritePosition.Y -= 4;

            this.moveLimit = Convert.ToInt16(stats[0]);
            this.attackType = (AttackType) stats[1];
            this.splitType = (SplitType) stats[2];

            if (splitType == SplitType.Dual || splitType == SplitType.DualX)
            {
                splits = 2;
            }
            else if (splitType == SplitType.Disperse)
            {
                splits = 4;
            }
        }
        private void animateBat(GameTime gameTime)
        {
            if (attacking)
            {
                batTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (batTimer > batInterval)
                {
                    if (spriteNum < batPattern.Length - 1)
                    {
                        spriteNum++;
                    }
                    else
                    {
                        spriteNum = 0;
                    }
                    spriteSourceRect.X = batPattern[spriteNum] * 40;
                    batTimer = 0f;
                }
            }
            else
            {
                spriteSourceRect.X = 0;
                spriteNum = 0;
                batTimer = 0f;
            }
        }
        private void attack()
        {
            switch (attackType)
            {
                case AttackType.Swoop:
                case AttackType.Vert: 
                    {
                        #region Swoop/Vert
                        attacking = true;
                        currentMove = 0;
                        currentDev = 8;
                        partCurrentDev = 8;
                        devTimer = 0;
                        if (aimLoc.X > spritePosition.X)
                        {
                            CurrentDirHor = Direction.right;
                            flip = SpriteEffects.FlipHorizontally;
                        }
                        else
                        {
                            CurrentDirHor = Direction.left;
                            flip = SpriteEffects.None;
                        }

                        if (splitType != SplitType.None)
                        {
                            splitBat();
                        }
                        break;
                        #endregion
                    }
                case AttackType.Home:
                    {
                        #region Home
                        attacking = true;
                        CurrentDirHor = Direction.left;
                        currentDirVer = Direction.down;
                        currentDev = 1;
                        partCurrentDev = 8;
                        devInterval = 100;

                        if (splitType != SplitType.None)
                        {
                            splitBat();
                        }
                        break;
                        #endregion
                    }
                default:
                    {
                        break;
                    }
            }
        }
        private void attackUpdate(GameTime gameTime)
        {
            switch (attackType)
            {
                case AttackType.Swoop:
                    {
                        #region Swoop
                        if (currentMove < moveLimit * 40)
                        {
                            currentDirVer = Direction.down;
                            spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            currentMove += spriteMove.Y;
                            spriteMove.X = 0;
                            moveSprite(spriteMove);
                            checkBumpVer(gameTime, currentDirVer);

                            if (CurrentDirHor == Direction.left)
                            {
                                spriteMove.X = -(move * (float)gameTime.ElapsedGameTime.TotalSeconds) / currentDev;
                            }
                            else if (CurrentDirHor == Direction.right)
                            {
                                spriteMove.X = (move * (float)gameTime.ElapsedGameTime.TotalSeconds) / currentDev;
                            }
                            spriteMove.Y = 0;
                            moveSprite(spriteMove);
                            checkBumpHor(gameTime, CurrentDirHor);

                            devTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                            if (devTimer > devInterval)
                            {
                                if (currentDev > 1)
                                {
                                    currentDev *= 0.75f;
                                }
                                else
                                {
                                    currentDev = 0.5f;
                                }

                                devTimer = 0f;
                            }
                            
                        }
                        else
                        {
                            currentDirVer = Direction.up;
                            spriteMove.Y = -move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            spriteMove.X = 0;
                            moveSprite(spriteMove);
                            checkBumpVer(gameTime, currentDirVer);

                            if (CurrentDirHor == Direction.left)
                            {
                                spriteMove.X = -(move * (float)gameTime.ElapsedGameTime.TotalSeconds) / currentDev;
                            }
                            else if (CurrentDirHor == Direction.right)
                            {
                                spriteMove.X = (move * (float)gameTime.ElapsedGameTime.TotalSeconds) / currentDev;
                            }
                            spriteMove.Y = 0;
                            moveSprite(spriteMove);
                            checkBumpHor(gameTime, CurrentDirHor);

                            devTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                            if (devTimer > devInterval)
                            {
                                if (currentDev < 8)
                                {
                                    currentDev *= 1.25f;
                                }
                                else
                                {
                                    currentDev = 8;
                                }

                                devTimer = 0f;
                            }
                        }
                        break;
                        #endregion
                    }
                case AttackType.Vert: 
                    {
                        #region Vert
                        if (currentMove < moveLimit * 40)
                        {
                            currentDirVer = Direction.down;
                            spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            currentMove += spriteMove.Y;
                            spriteMove.X = 0;
                            moveSprite(spriteMove);
                            checkBumpVer(gameTime, currentDirVer);
                        }
                        else
                        {
                            currentDirVer = Direction.up;
                            spriteMove.Y = -move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            spriteMove.X = 0;
                            moveSprite(spriteMove);
                            checkBumpVer(gameTime, currentDirVer);
                        }
                        break;
                        #endregion
                    }
                case AttackType.Home:
                    {
                        #region Home
                        if (CurrentDirHor == Direction.left)
                        {
                            if (spritePosition.X > aimLoc.X + 120)
                            {
                                CurrentDirHor = Direction.right;
                            }
                        }
                        else
                        {
                            if (spritePosition.X < aimLoc.X - 120)
                            {
                                CurrentDirHor = Direction.left;
                            }
                        }

                        if (CurrentDirHor == Direction.left)
                        {
                            spriteMove.X = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            flip = SpriteEffects.FlipHorizontally;
                        }
                        else
                        {
                            spriteMove.X = -move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            flip = SpriteEffects.None;
                        }



                        devTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                        if (devTimer > devInterval)
                        {
                            if (currentDev < 1.5)
                            {
                                currentDev += 0.3f;
                            }
                            else
                            {
                                currentDev = 1.5f;
                            }
                            devTimer = 0f;
                        }

                        if (currentDirVer == Direction.down)
                        {
                            if (spritePosition.Y > aimLoc.Y + 80)
                            {
                                currentDev = 0.5f;
                                currentDirVer = Direction.up;
                                devTimer = 0;
                            }
                        }
                        else
                        {
                            if (spritePosition.Y < aimLoc.Y - 80)
                            {
                                currentDev = 0.5f;
                                currentDirVer = Direction.down;
                                devTimer = 0;
                            }
                        }

                        if (currentDirVer == Direction.down)
                        {
                            spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds * currentDev;
                        }
                        else
                        {
                            spriteMove.Y = -move * (float)gameTime.ElapsedGameTime.TotalSeconds * currentDev;
                        }

                        moveSprite(spriteMove);
                        break;
                        #endregion
                    }
                default:
                    {
                        break;
                    }
            }
        }
        private void partUpdate(GameTime gameTime)
        {
            switch (splitType)
            {
                case SplitType.Disperse:
                    {
                        if (partCurrentDev > 1)
                        {
                            spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        }
                        else
                        {
                            spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds / 4;
                        }
                        spriteMove.X = (move * (float)gameTime.ElapsedGameTime.TotalSeconds) / partCurrentDev;
                        movePart(gameTime, spriteMove, 0);
                        spriteMove.X = -(move * (float)gameTime.ElapsedGameTime.TotalSeconds) / partCurrentDev;
                        movePart(gameTime, spriteMove, 1);

                        devPartTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                        if (devPartTimer > devPartInterval)
                        {
                            if (partCurrentDev > 1)
                            {
                                partCurrentDev *= 0.75f;
                            }
                            else
                            {
                                partCurrentDev = 0.5f;
                            }

                            devPartTimer = 0f;
                        }

                        spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        spriteMove.X = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        movePart(gameTime, spriteMove, 2);
                        spriteMove.X = -move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        movePart(gameTime, spriteMove, 3);

                        break;
                    }
                case SplitType.DualX:
                    {
                        for (int i = 0; i < partRecs.Count; i++)
                        {
                            int horDev = 90;

                            if (i == 1)
                            {
                                horDev = 110;
                            }

                            if (partDirHor[i] == Direction.left)
                            {
                                if (partLocs[i].X > aimLoc.X + horDev)
                                {
                                    partDirHor[i] = Direction.right;
                                }
                            }
                            else
                            {
                                if (partLocs[i].X < aimLoc.X - horDev)
                                {
                                    partDirHor[i] = Direction.left;
                                }
                            }

                            if (partDirHor[i] == Direction.left)
                            {
                                spriteMove.X = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                                partFlip[i] = SpriteEffects.FlipHorizontally;
                            }
                            else
                            {
                                spriteMove.X = -move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                                partFlip[i] = SpriteEffects.None;
                            }



                            partTimer[i] += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                            if (partTimer[i] > devInterval)
                            {
                                if (partDev[i] < 1.5)
                                {
                                    partDev[i] += 0.3f;
                                }
                                else
                                {
                                    partDev[i] = 1.5f;
                                }
                                partTimer[i] = 0f;
                            }

                            int vertDev = 110;
                            if (i == 1)
                            {
                                vertDev = 90;
                            }


                            if (partDirVer[i] == Direction.down)
                            {
                                if (partLocs[i].Y > aimLoc.Y + vertDev)
                                {
                                    partDev[i] = 0.5f;
                                    partDirVer[i] = Direction.up;
                                    partTimer[i] = 0;
                                }
                            }
                            else
                            {
                                if (partLocs[i].Y < aimLoc.Y - vertDev)
                                {
                                    partDev[i] = 0.5f;
                                    partDirVer[i] = Direction.down;
                                    partTimer[i] = 0;
                                }
                            }

                            if (partDirVer[i] == Direction.down)
                            {
                                spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds * partDev[i];
                            }
                            else
                            {
                                spriteMove.Y = -move * (float)gameTime.ElapsedGameTime.TotalSeconds * partDev[i];
                            }



                            movePart(gameTime, spriteMove, i);
                        }

                        break;
                    }
                default:
                    break;
            }
        }
        private void splitUpdate(GameTime gameTime)
        {
            switch (splitType)
            {
                case SplitType.Dual:
                    {
                        spriteMove.X = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        spriteMove.Y = 0;
                        movePart(gameTime, spriteMove, 0);
                        movePart(gameTime, -spriteMove, 1);

                        splitTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                        if (splitTimer > splitInterval)
                        {
                            splitting = false;
                            splitTimer = 0f;
                        }
                        break;
                    }
                case SplitType.Disperse:
                    {
                        spriteMove.X = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        spriteMove.Y = 0;
                        movePart(gameTime, spriteMove, 0);
                        movePart(gameTime, -spriteMove, 1);

                        spriteMove.X = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        movePart(gameTime, spriteMove, 3);
                        spriteMove.X = -move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        movePart(gameTime, spriteMove, 2);

                        splitTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                        if (splitTimer > splitInterval)
                        {
                            splitting = false;
                            splitTimer = 0f;
                        }
                        break;
                    }
                case SplitType.DualX:
                    {
                        spriteMove.Y = move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        spriteMove.X = 0;
                        movePart(gameTime, spriteMove, 0);
                        movePart(gameTime, -spriteMove, 1);

                        splitTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                        if (splitTimer > splitInterval)
                        {
                            splitting = false;
                            splitTimer = 0f;
                        }
                        break;
                    }

                default:
                    {
                        break;
                    }
            }
        }
        private void splitBat()
        {
            splitting = true;

            for (int i = 0; i < splits; i++)
            {
                SpriteEffects currentFlip = SpriteEffects.None;
                bool currentRelative = true;

                if (splitType == SplitType.Disperse)
                {
                    if (IsOdd(i))
                    {
                        currentFlip = SpriteEffects.None;
                    }
                    else
                    {
                        currentFlip = SpriteEffects.FlipHorizontally;
                    }
                    currentRelative = false;
                }
                if (splitType == SplitType.DualX)
                {
                    currentRelative = false;
                }

                addPartRec(currentRelative, (int)spritePosition.X - originX, (int)spritePosition.Y - originY, SpriteWidth, SpriteHeight);

                if (splitType == SplitType.Disperse)
                {
                    partFlip[i] = currentFlip;
                }
            }
        }

        protected override void addPartRec(bool relative, int X, int Y, int width, int height)
        {
            base.addPartRec(relative, X, Y, width, height);
            partFlip.Add(SpriteEffects.None);
            partDirHor.Add(Direction.left);
            partDirVer.Add(Direction.down);
            partDev.Add(1);
            partTimer.Add(0);
        }
        protected override void removePart(int index)
        {
            base.removePart(index);
            partFlip.RemoveAt(index);
            partDirHor.RemoveAt(index);
            partDirVer.RemoveAt(index);
            partDev.RemoveAt(index);
            partTimer.RemoveAt(index);
        }
        public override void reset()
        {
            partFlip.Clear();
            partDirHor.Clear();
            partDirVer.Clear();
            partDev.Clear();
            partTimer.Clear();
            base.reset();
        }

        public override void Initialize()
        {
            if (!set)
            {
                this.enemySheet = game.Content.Load<Texture2D>("Enemy\\Bat");
                this.SpriteWidth = 40;
                this.SpriteHeight = 40;
                this.spriteSourceRect = new Rectangle(0, 0, SpriteWidth, SpriteHeight);
                this.borderInsetLR = 6;
                this.borderInsetUD = 4;
                this.move = 300;
                this.currentState = State.idle;
                this.currentMove = 0;

                base.Initialize();

                addHitRec(true,
                    BorderRecs[(int)borderLoc.up].X,
                    BorderRecs[(int)borderLoc.up].Y,
                    BorderRecs[(int)borderLoc.right].X - BorderRecs[(int)borderLoc.left].X + 1,
                    BorderRecs[(int)borderLoc.down].Y - BorderRecs[(int)borderLoc.up].Y + 1);

                int alertSizeX = 500;
                int alertSizeY = 200;
                addAlertRec(true,
                    (int)spritePosition.X - (alertSizeX / 2),
                    (int)spritePosition.Y + 50,
                    alertSizeX,
                    alertSizeY);

                set = true;
            }
        }
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
            if (AllowControls)
            {
                animateBat(gameTime);
                if (alertTrigers[0] && !attacking)
                {
                    attack();
                }
                if (attacking)
                {
                    if (splitting)
                    {
                        splitUpdate(gameTime);
                    }
                    else
                    {
                        attackUpdate(gameTime);
                        partUpdate(gameTime);
                    }

                    if (bumpUp)
                    {
                        attacking = false;
                        bumpUp = false;

                        int count = partRecs.Count;
                        for (int i = 0; i < count; i++)
                        {
                            removePart(0);
                        }
                    }
                }
            }
        }
        public override void Draw(GameTime gameTime)
        {
            drawBefore();

            spriteBatch.Draw(enemySheet, spritePosition + StageOffset, spriteSourceRect, Color.White, 0, new Vector2(originX, originY), 1, flip, 0);
            for (int i = 0; i < partRecs.Count; i++)
            {
                SpriteEffects currentFlip = flip;

                if (splitType == SplitType.Disperse)
                {
                    currentFlip = partFlip[i];
                }

                spriteBatch.Draw(enemySheet, StageOffset + partLocs[i], spriteSourceRect, new Color(255, 255, 255, 230), 0, new Vector2(0,0), 1, currentFlip, 0);
            }


            drawAfter(gameTime);
        }

        public AttackType AttackType
        {
            get { return attackType; }
            set { attackType = value; }
        }
        public SplitType SplitType
        {
            get { return splitType; }
            set { splitType = value; }
        }
        public int MoveLimit
        {
            get { return moveLimit; }
            set { moveLimit = value; }
        }
    }
}
