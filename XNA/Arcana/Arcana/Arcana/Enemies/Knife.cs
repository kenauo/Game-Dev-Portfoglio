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

namespace Arcana.Enemies
{
    enum ShotType{Normal, sHome};

    class Knife : EnemyBase
    {
        private float knifeSpin = 0f, spinSpeed = 0.15f, partInterval = 200, currentMove = 0, shotDisperse = 6;
        private int moveLimit = 4, partLimit = 200;
        private bool startRight = true, goRight = true;
        private int shots = 3;
        protected Vector2 partOrigins = new Vector2(15, 15);
        protected List<int> partCurrentMove = new List<int>(),partSpeed = new List<int>();
        protected List<float> partDistance = new List<float>(), partAngle = new List<float>(), partSpin = new List<float>(),
            partTimer = new List<float>();
        protected List<Vector2> partPoint = new List<Vector2>();
        protected List<bool> distanceReached = new List<bool>(), stopSpin = new List<bool>();
        private ShotType shotType = ShotType.Normal;

        //MSG shots
        protected int currentShot = 0;
        protected float msgTimer = 0, msgInterval = 400;
        protected bool msg = false, blast = false;

        public Knife(Game game, SpriteBatch spriteBatch,Stage levelStage,List<ObstacleBase> obstacles, int xGrid, int yGrid, 
            int HP, int damage, int defence, int loot)
            : base(game,spriteBatch,levelStage, obstacles,xGrid,yGrid, HP, damage,defence,loot)
        {
            this.originX = 20;
            this.originY = 20;
        }
        public Knife(Game game, SpriteBatch spriteBatch, Stage levelStage, float scale, int xGrid, int yGrid,
            int HP, int damage, int defence, int loot)
            : base(game, spriteBatch, levelStage, scale, xGrid, yGrid, HP, damage,defence,loot)
        {
            this.originX = 20;
            this.originY = 20;
        }

        public override void setStats(object[] stats)
        {
            base.setStats(stats);
            this.shots = Convert.ToInt16(stats[0]);
            this.shotDisperse = (float) Convert.ToDecimal(stats[1]);
            this.startRight = Convert.ToBoolean(stats[2]);
            this.shotType = (ShotType) stats[3];
            this.moveLimit = Convert.ToInt16(stats[4]);
            this.msg = Convert.ToBoolean(stats[5]);
            this.blast = Convert.ToBoolean(stats[6]);
            this.msgInterval = (float) Convert.ToDecimal(stats[7]);
        }
        protected override void hangState(GameTime gameTime)
        {
            hangTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (hangTimer > hangInterval)
            {
                spinSpeed = 0.15f;

                if (goRight)
                {
                    goRight = false;
                }
                else
                {
                    goRight = true;
                }
                currentState = State.idle;
                currentMove = 0;
                hangTimer = 0;
            }
        }

        private void partUpdate(GameTime gameTime)
        {
            switch (shotType)
            {
                case ShotType.Normal:
                    {
                        #region shotType1
                        for (int i = 0; i < partRecs.Count; i++)
                        {
                            bool removed = false;

                            for (int a = 0; a < levelStage.Tiles.Count; a++)
                            {
                                if (partRecs[i].Intersects(levelStage.Tiles[a].TileRec))
                                {
                                    removePart(i);
                                    removed = true;
                                    break;
                                }
                            }

                            if (!removed)
                            {
                                partDistance[i] += partSpeed[i] * (float)gameTime.ElapsedGameTime.TotalSeconds;

                                partLocs[i] = new Vector2((float)(Math.Sin(partAngle[i]) * partDistance[i]) + partPoint[i].X,
                                    (float)(Math.Cos(partAngle[i]) * partDistance[i]) + partPoint[i].Y);

                                partRecs[i] = new Rectangle((int)partLocs[i].X - (int)partOrigins.X,
                                (int)partLocs[i].Y - (int)partOrigins.Y,
                                partRecs[i].Width, partRecs[i].Height);

                                partCurrentMove[i]++;
                                spinPart(i);

                                if (partCurrentMove[i] > partLimit)
                                {
                                    removePart(i);
                                }
                            }
                        }

                        

                        break;
                        #endregion
                    }
                case ShotType.sHome:
                    {
                        #region shotType2
                        for (int i = 0; i < partRecs.Count; i++)
                        {
                            bool removed = false;

                            for (int a = 0; a < levelStage.Tiles.Count; a++)
                            {
                                if (partRecs[i].Intersects(levelStage.Tiles[a].TileRec))
                                {
                                    removePart(i);
                                    removed = true;
                                    break;
                                }
                            }

                            if (!removed)
                            {
                                if (!distanceReached[i]  && partDistance[i] < 100)
                                {
                                    partDistance[i] += partSpeed[i] * (float)gameTime.ElapsedGameTime.TotalSeconds;

                                    partLocs[i] = new Vector2((float)(Math.Sin(partAngle[i]) * partDistance[i]) + partPoint[i].X,
                                        (float)(Math.Cos(partAngle[i]) * partDistance[i]) + partPoint[i].Y);
                                    partCurrentMove[i]++;
                                }
                                else
                                {
                                    if (partTimer[i] > partInterval)
                                    {
                                        stopSpin[i] = true;
                                        partSpeed[i] = 600;
                                        partDistance[i] += partSpeed[i] * (float)gameTime.ElapsedGameTime.TotalSeconds;

                                        partLocs[i] = new Vector2((float)(Math.Sin(partAngle[i]) * partDistance[i]) + partPoint[i].X,
                                            (float)(Math.Cos(partAngle[i]) * partDistance[i]) + partPoint[i].Y);
                                        partCurrentMove[i]++;
                                    }
                                    else
                                    {
                                        distanceReached[i] = true;
                                        partPoint[i] = partLocs[i];
                                        partDistance[i] = 0;
                                        partAngle[i] = ((float)Math.Atan2(-(partLocs[i].X - aimLoc.X), -(partLocs[i].Y - aimLoc.Y)));

                                        partTimer[i] += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                                    }
                                }

                                partRecs[i] = new Rectangle((int)partLocs[i].X - (int)partOrigins.X,
                                (int)partLocs[i].Y - (int)partOrigins.Y,
                                partRecs[i].Width, partRecs[i].Height);

                                
                                spinPart(i);

                                if (partCurrentMove[i] > partLimit)
                                {
                                    removePart(i);
                                }
                            }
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
        private void shoot(int shots)
        {
            for (int i = 0; i < shots; i++)
            {
                addPartRec(false,
               (int)spritePosition.X,
               (int)spritePosition.Y,
               spriteSourceRect.Width,
               spriteSourceRect.Height);

                float dev = 0;
                if (!IsOdd(shots))
                {
                    dev = (float)Math.Floor((double)i / 2);
                    dev += 0.5f;
                }
                else
                {
                    dev = (float)Math.Floor((double)(i + 1) / 2);
                }
                if (IsOdd(i))
                {
                    dev = -dev;
                }


                if (!blast)
                {
                    currentShot++;
                    if (currentShot >= this.shots)
                    {
                        currentShot = 0;
                    }
                    partAngle.Add(((float) (Math.PI * 2) / this.shots) * currentShot);
                }
                else
                {
                    partAngle.Add(((float)Math.Atan2(-(spritePosition.X - aimLoc.X), -(spritePosition.Y - aimLoc.Y))) + (float)(dev * (Math.PI / shotDisperse)));
                }
            }
        }
        private void spinPart(int index)
        {
            switch (shotType)
            {
                case ShotType.Normal:
                    {
                        #region shotType1
                        if (partSpin[index] < (Math.PI * 2))
                        {
                            partSpin[index] += 0.2f;
                        }
                        else
                        {
                            partSpin[index] = 0;
                        }
                        break;
                        #endregion
                    }
                case ShotType.sHome:
                    {
                        #region shotType2

                        if (!distanceReached[index])
                        {
                            if (partSpin[index] < (Math.PI * 2))
                            {
                                partSpin[index] += 0.2f;
                            }
                            else
                            {
                                partSpin[index] = 0;
                            }
                        }
                        else if (!stopSpin[index])
                        {
                            partSpin[index] = ((float)Math.Atan2((partLocs[index].X - aimLoc.X), -(partLocs[index].Y - aimLoc.Y))) + (float)((Math.PI * 1.5));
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
        protected override void removePart(int index)
        {
            base.removePart(index);
            partCurrentMove.RemoveAt(index);
            partDistance.RemoveAt(index);
            partAngle.RemoveAt(index);
            partPoint.RemoveAt(index);
            partSpin.RemoveAt(index);
            partTimer.RemoveAt(index);
            distanceReached.RemoveAt(index);
            partSpeed.RemoveAt(index);
            stopSpin.RemoveAt(index);
        }
        public override void reset()
        {
            partCurrentMove.Clear();
            partDistance.Clear();
            partAngle.Clear();
            partPoint.Clear();
            partSpin.Clear();
            partTimer.Clear();
            distanceReached.Clear();
            partSpeed.Clear();
            stopSpin.Clear();
            base.reset();
        }

        protected override void addPartRec(bool relative, int X, int Y, int width, int height)
        {
            base.addPartRec(relative, X - 20, Y - 20, width - 10, height - 10);
            
            partPoint.Add(new Vector2(X, Y));
            partCurrentMove.Add(0);
            partDistance.Add(0);
            partSpin.Add(0);
            partTimer.Add(0);
            distanceReached.Add(false);
            partSpeed.Add(200);
            stopSpin.Add(false);
        }

        public override void Initialize()
        {
            if (!set)
            {
                this.goRight = startRight;
                this.enemySheet = game.Content.Load<Texture2D>("Enemy\\Knife");
                this.SpriteWidth = 40;
                this.SpriteHeight = 40;
                this.spriteSourceRect = new Rectangle(0, 0, SpriteWidth, SpriteHeight);
                this.borderInsetLR = 4;
                this.borderInsetUD = 4;
                this.move = 100;
                this.currentState = State.idle;
                this.currentMove = 0;
                this.currentShot = 0;
                this.msgTimer = 0;
                this.spinSpeed = 0.15f;
                this.knifeSpin = 0f;

                base.Initialize();
                int alertSizeX = 1100;
                int alertSizeY = 600;
                addHitRec(true,
                    BorderRecs[(int)borderLoc.up].X,
                    BorderRecs[(int)borderLoc.up].Y,
                    BorderRecs[(int)borderLoc.right].X - BorderRecs[(int)borderLoc.left].X + 1,
                    BorderRecs[(int)borderLoc.down].Y - BorderRecs[(int)borderLoc.up].Y + 1);
                addAlertRec(true,
                    (int)spritePosition.X - (alertSizeX / 2),
                    (int)spritePosition.Y - (alertSizeY / 2),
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
                if (knifeSpin < (Math.PI * 2))
                {
                    knifeSpin += spinSpeed;
                }
                else
                {
                    knifeSpin = 0;
                }


                spriteMove = new Vector2(0, 0);
                if (currentState == State.idle)
                {
                    if (goRight)
                    {
                        CurrentDirHor = Direction.right;
                        spriteMove = new Vector2(move, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        currentMove += move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (currentMove >= moveLimit * 40)
                        {
                            spinSpeed = 0.3f;
                            currentState = State.hang;
                            if (alertTrigers[0] && !msg)
                            {
                                shoot(shots);
                            }
                        }
                    }
                    else
                    {
                        CurrentDirHor = Direction.left;
                        spriteMove = new Vector2(-move, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        currentMove += move * (float)gameTime.ElapsedGameTime.TotalSeconds;
                        if (currentMove >= moveLimit * 40)
                        {
                            spinSpeed = 0.3f;
                            currentState = State.hang;
                            if (alertTrigers[0] && !msg)
                            {
                                shoot(shots);
                            }
                        }
                    }
                }

                msgTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (alertTrigers[0] && msg && msgTimer > msgInterval)
                {
                    if (blast)
                    {
                        shoot(shots);
                    }
                    else
                    {
                        shoot(1);
                    }
                    msgTimer = 0;
                }

                moveSprite(spriteMove);
                checkBumpHor(gameTime, CurrentDirHor);
                checkState(gameTime, currentState);

                partUpdate(gameTime);
            }
        }
        public override void Draw(GameTime gameTime)
        {
            drawBefore();


            spriteBatch.Draw(enemySheet, spritePosition + StageOffset, spriteSourceRect, Color.White, knifeSpin, new Vector2(originX, originY), 1, SpriteEffects.None, 0);
            for (int i = 0; i < partRecs.Count; i++)
            {
                spriteBatch.Draw(enemySheet, StageOffset + partLocs[i], spriteSourceRect, new Color(150, 150, 150, 255), partSpin[i], new Vector2(originX, originY), 1, SpriteEffects.None, 0);
            }

            drawAfter(gameTime);
        }

        public int Shots
        {
            get { return shots; }
            set { shots = value; }
        }
        public float ShotDisperse
        {
            get { return shotDisperse; }
            set { shotDisperse = value; }
        }
        public int MoveLimit
        {
            get { return moveLimit; }
            set { moveLimit = value; }
        }
        public bool StartRight
        {
            get { return startRight; }
            set { startRight = value; }
        }
        public ShotType ShotType
        {
            get { return shotType; }
            set { shotType = value; }
        }
        public bool Msg
        {
            get { return msg; }
            set { msg = value; }
        }
        public bool Blast
        {
            get { return blast; }
            set { blast = value; }
        }
        public float MsgInterval
        {
            get { return msgInterval; }
            set { msgInterval = value; }
        }
    }
}
