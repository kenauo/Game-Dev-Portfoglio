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
using Arcana.Prompts;
using Arcana.Interface;

namespace Arcana.Engine
{
    class Player : ColBase
    {
        #region Variables
        //Hit info
        //knockDuration = 0, knockLimit = 20;
        protected bool invulnerable = false;//, knockBacked = false;
        protected float invTimer = 0f, invInterval = 500f;
        //knockTimer = 0, knockInterval = 10f;
        //protected Direction knockDirection = Direction.left;

        //shoot info
        protected bool shooting = false, specialShooting = false, shootAnimate = false,
            charging = false, fullCharge = false, chargeAvailable = true;
        protected float shootTimer = 0f, shootInterval = 100f,
            chargeTimer = 0f, chargeInterval = 1000f, chargeSize = 1;
        protected Texture2D sparkle;
        protected float sparkleSpin = 0f, sparkleTimer = 0, sparkleInterval = 200f, fullSpin = 0;
        protected List<Vector2> sparkleLocs = new List<Vector2>();
        protected List<float> sparkleDistance = new List<float>(),
            sparkleSize = new List<float>(), sparkleAngle = new List<float>();

        //Sprite info
        protected Texture2D characterSheet;
        protected float runTimer = 0f, runInterval = 50f,
            idleTimer = 0f, idleInterval = 250f;
        protected Vector2 spriteFrame;
        protected int spriteRunLenght = 7;
        protected int[] spriteIdlePattern = { 0, 1, 2, 1 };
        protected Color spriteColor = Color.White, transperant = new Color(100, 100, 100, 150);

        //Direction info
        protected KeyboardState keyboardState, oldKeyboardState;
        protected GamePadState gamepadState, oldGamepadState;
        protected Keys currentKey;
        protected Buttons currentButton;
        protected bool flying = false;

        //Hitbox info
        protected Vector2 hitLoc = new Vector2();
        protected Rectangle hitBox = new Rectangle();
        protected Vector2 aimLoc = new Vector2();

        //Prompt info
        public bool moveRight = false, moveLeft = false, moveJump = false,
            moveShoot = false, cameraFollow = true;

        //Emblem
        protected Emblems[] eqiuppedEmblems = new Emblems[3];
        protected Texture2D[] emblemPics = new Texture2D[3], emblemBubble = new Texture2D[3];
        protected float emblemCircleSize = 1, emblemCircleTrans = 1, bubbleTrans = 1, bubbleRotate;
        protected Vector2 emblemCircleOffset = new Vector2(), bubbleOffset = new Vector2();
        protected bool emblemCircleAnimate = false, bubbleStart = false;
        protected int emblemCircleNum = 0;
        protected List<Vector2> bubblePos = new List<Vector2>();

        //Ice Vars
        protected bool iceFloor = false, iceSliding = false;
        protected float iceTimer = 0, iceInterval = 0, iceMove = 0;
        protected Direction iceDir = Direction.right;

        #endregion

        public Player(Game game, SpriteBatch spriteBatch, int startX, int startY, 
            Stage levelStage, List<ObstacleBase> obstacles,
            Emblems[] eqiuppedEmblems)
            : base(game,spriteBatch)
        {
            setCharPosition(startX, startY);
            this.eqiuppedEmblems = eqiuppedEmblems;
            this.levelStage = levelStage;
            this.Obstacles = obstacles;

            Initialize();
        }
        protected void setCharPosition(int xGrid, int yGrid)
        {
            spritePosition.X = xGrid * Stage.TileWidth;
            spritePosition.Y = (yGrid * -Stage.TileHeight) - (Stage.TileHeight * 3);
        }


        #region Controls, Accelerate, Shoot/Charge Animate, Level Adjust
        protected virtual void controls(GameTime gameTime)
        {
            checkClimb();

            if (AllowControls)
            {
                if (climable &&
                    (CheckKey(Keys.Up) || CheckKey(Buttons.DPadUp)
                    || CheckKey(Keys.Down) || CheckKey(Buttons.DPadDown)))
                {
                    currentState = State.climbing;
                    jumpLock = false;
                    jumping = false;
                    currentJump = 0;
                    falling = false;
                }
                directionControls(gameTime);
            }
            else
            {
                #region direction
                if (moveRight && !bumpRight)
                {
                    if (!jumping && !shootAnimate)
                    {
                        spriteFrame.Y = 4;
                    }

                    if (currentAccel != 0 && CurrentDirHor == Direction.left)
                    {
                        if (iceFloor && !iceSliding)
                        {
                            iceSliding = true;
                            iceTimer = 0;
                            iceInterval = (int)(acceleration * (currentAccel + 1) * 1.5);
                            iceDir = CurrentDirHor;
                            iceMove = move + 50 + (acceleration * currentAccel);
                        }
                    }

                    CurrentDirHor = Direction.right;
                    spriteMove = new Vector2(+move + (acceleration * currentAccel), 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    moveSprite(spriteMove);
                    moving = true;
                }
                else if (moveLeft && !bumpLeft)
                {
                    if (!jumping && !shootAnimate)
                    {
                        spriteFrame.Y = 9;
                    }


                    if (currentAccel != 0 && CurrentDirHor == Direction.right)
                    {
                        if (iceFloor && !iceSliding)
                        {
                            iceSliding = true;
                            iceTimer = 0;
                            iceInterval = (int)(acceleration * (currentAccel + 1) * 1.5);
                            iceDir = CurrentDirHor;
                            iceMove = move + 50 + (acceleration * currentAccel);
                        }
                    }

                    CurrentDirHor = Direction.left;
                    spriteMove = new Vector2(-move - (acceleration * currentAccel), 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    moveSprite(spriteMove);
                    moving = true;
                }
                checkBumpHor(gameTime, CurrentDirHor);
                #endregion
            }

            if (currentState == State.stationary)
            {
                checkIce();
            }

            if (iceSliding)
            {
                if (iceFloor)
                {
                    iceSlide(gameTime);
                }
                else
                {
                    iceSliding = false;
                }
            }

            if (AllowControls)
            {
                #region jump
                if ((CheckKey(Keys.Z) || CheckKey(Buttons.A)) && !jumping && !jumpLock && !falling)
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

                    if (!jumpRelease && ReleaseKey(Keys.Z) && ReleaseKey(Buttons.A))
                    {
                        currentJump += 4400;
                        jumpRelease = true;
                    }
                }
                #endregion
            }
            else
            {
                #region jump
                if (moveJump && !jumping && !jumpLock && !falling)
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
            }

            if (!flying)
            {
                checkState(gameTime, currentState);
            }


            if (AllowControls)
            {
                #region shoot
                if ((CheckKey(Keys.X) || CheckKey(Buttons.B)) && !shooting && !specialShooting)
                {
                    chargeSize = 1;
                    if (chargeAvailable)
                    {
                        sparkleSpin = 0;
                        sparkleTimer = 0;
                        fullSpin = 0;

                        charging = true;
                        fullCharge = false;
                    }
                    shooting = true;
                }
                else if ((CheckKey(Keys.X) || CheckKey(Buttons.B)) && shooting && chargeAvailable)
                {
                    chargeTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                    if (chargeTimer > chargeInterval && !invulnerable)
                    {
                        chargeSize += 0.5f;
                        chargeTimer = 0;

                        if (chargeSize >= 2)
                        {
                            charging = false;
                            fullCharge = true;
                        }
                    }
                }

                if (shootAnimate)
                {
                    animateShoot(gameTime);
                }
                #endregion
                #region specialShoot
                if ((CheckKey(Keys.A) && !shooting && !specialShooting && !emblemCircleAnimate))
                {
                    specialShooting = true;
                }
                #endregion

                #region releaseDirection
                if (ReleaseKey(Keys.Right) && ReleaseKey(Keys.Left) &&
                    ReleaseKey(Buttons.DPadLeft) && ReleaseKey(Buttons.DPadRight))
                {
                    if (moving)
                    {
                        if (iceFloor && !iceSliding)
                        {
                            iceSliding = true;
                            iceTimer = 0;
                            iceInterval = (int)(acceleration * (currentAccel + 1) * 1.5);
                            iceDir = CurrentDirHor;
                            iceMove = move + 50 + (acceleration * currentAccel);
                        }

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
            else
            {
                #region releaseDirection
                if (!moveRight && !moveLeft)
                {
                    if (moving)
                    {
                        if (iceFloor && !iceSliding)
                        {
                            iceSliding = true;
                            iceTimer = 0;
                            iceInterval = (int)(acceleration * (currentAccel + 1) * 1.5);
                            iceDir = CurrentDirHor;
                            iceMove = move + 50 + (acceleration * currentAccel);
                        }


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


        }
        private void directionControls(GameTime gameTime)
        {
            switch (currentState)
            {
                case State.fall:
                case State.jump:
                case State.stationary:
                case State.hang:
                case State.idle:
                    {
                        #region direction
                        if ((CheckKey(Keys.Right) || CheckKey(Buttons.DPadRight)) && !bumpRight)
                        {
                            if (!jumping && !shootAnimate)
                            {
                                spriteFrame.Y = 4;
                            }

                            if (currentAccel != 0 && CurrentDirHor == Direction.left)
                            {
                                if (iceFloor && !iceSliding)
                                {
                                    iceSliding = true;
                                    iceTimer = 0;
                                    iceInterval = (int)(acceleration * (currentAccel + 1) * 1.5);
                                    iceDir = CurrentDirHor;
                                    iceMove = move + 50 + (acceleration * currentAccel);
                                }
                            }

                            CurrentDirHor = Direction.right;
                            spriteMove = new Vector2(+move + (acceleration * currentAccel), 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            moveSprite(spriteMove);
                            moving = true;
                        }
                        else if ((CheckKey(Keys.Left) || CheckKey(Buttons.DPadLeft)) && !bumpLeft)
                        {
                            if (!jumping && !shootAnimate)
                            {
                                spriteFrame.Y = 9;
                            }

                            if (currentAccel != 0 && CurrentDirHor == Direction.right)
                            {
                                if (iceFloor && !iceSliding)
                                {
                                    iceSliding = true;
                                    iceTimer = 0;
                                    iceInterval = (int)(acceleration * (currentAccel + 1) * 1.5);
                                    iceDir = CurrentDirHor;
                                    iceMove = move + 50 + (acceleration * currentAccel);
                                }
                            }

                            CurrentDirHor = Direction.left;
                            spriteMove = new Vector2(-move - (acceleration * currentAccel), 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            moveSprite(spriteMove);
                            moving = true;
                        }
                        checkBumpHor(gameTime, CurrentDirHor);

                        if (flying)
                        {
                            if ((CheckKey(Keys.Down) || CheckKey(Buttons.DPadDown)) && !bumpDown)
                            {
                                currentDirVer = Direction.down;
                                spriteMove = new Vector2(0, +move + (acceleration * currentAccel)) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                                moveSprite(spriteMove);
                                moving = true;
                            }
                            else if ((CheckKey(Keys.Up) || CheckKey(Buttons.DPadUp)) && !bumpUp)
                            {
                                currentDirVer = Direction.up;
                                spriteMove = new Vector2(0, -move - (acceleration * currentAccel)) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                                moveSprite(spriteMove);
                                moving = true;
                            }
                            checkBumpVer(gameTime, currentDirVer);
                        }


                        #endregion
                        break;
                    }
                case State.climbing:
                    {
                        #region direction
                        if ((CheckKey(Keys.Right) || CheckKey(Buttons.DPadRight)) && !bumpRight)
                        {
                            //if (!jumping && !shootAnimate)
                            //{
                            //    spriteFrame.Y = 4;
                            //}

                            CurrentDirHor = Direction.right;
                            spriteMove = new Vector2(+climbMove, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            moveSprite(spriteMove);
                            moving = true;
                        }
                        else if ((CheckKey(Keys.Left) || CheckKey(Buttons.DPadLeft)) && !bumpLeft)
                        {
                            //if (!jumping && !shootAnimate)
                            //{
                            //    spriteFrame.Y = 9;
                            //}

                            CurrentDirHor = Direction.left;
                            spriteMove = new Vector2(-climbMove, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            moveSprite(spriteMove);
                            moving = true;
                        }
                        checkBumpHor(gameTime, CurrentDirHor);

                        if ((CheckKey(Keys.Down) || CheckKey(Buttons.DPadDown)) && !bumpDown)
                        {
                            currentDirVer = Direction.down;
                            spriteMove = new Vector2(0, +climbMove) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            moveSprite(spriteMove);
                            moving = true;
                        }
                        else if ((CheckKey(Keys.Up) || CheckKey(Buttons.DPadUp)) && !bumpUp)
                        {
                            currentDirVer = Direction.up;
                            spriteMove = new Vector2(0, -climbMove) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                            moveSprite(spriteMove);
                            moving = true;
                        }
                        checkBumpVer(gameTime, currentDirVer);


                        #endregion
                        break;
                    }
                default:
                    break;
            }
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
        private void checkIce()
        {
            iceFloor = false;

            for (int i = 0; i < Obstacles.Count; i++)
            {
                if (Obstacles[i].GetType() == typeof(IceBlock))
                {
                    IceBlock currentblock = (IceBlock)Obstacles[i];
                    if (BorderRecs[(int)borderLoc.fall].Intersects(currentblock.IceRect))
                    {
                        iceFloor = true;
                        return;
                    }
                }
            }
        }
        private void iceSlide(GameTime gameTime)
        {
            Direction tempDir = CurrentDirHor;
            CurrentDirHor = iceDir;
            if (iceDir == Direction.right && !bumpRight)
            {
                spriteMove = new Vector2(iceMove, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                moveSprite(spriteMove);
            }
            else if (iceDir == Direction.left && !bumpLeft)
            {
                spriteMove = new Vector2(-iceMove, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                moveSprite(spriteMove);
            }
            checkBumpHor(gameTime, iceDir);
            CurrentDirHor = tempDir;

            iceTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (iceTimer > iceInterval)
            {
                iceSliding = false;
            }
        }
        private void checkClimb()
        {
            climable = false;
            Rectangle aimRec = new Rectangle((int)aimLoc.X - 1, (int)aimLoc.Y - 1, 2, 2);
            for (int i = 0; i < Obstacles.Count; i++)
            {
                if (Obstacles[i].Climable && aimRec.Intersects(Obstacles[i].ClimbRec))
                {
                    climable = true;
                    return;
                }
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
        private void chargeAnimate(GameTime gameTime)
        {
            sparkleTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (sparkleTimer > sparkleInterval)
            {
                for (int i = 0; i < 6; i++)
                {
                    sparkleDistance.Add(40);
                    sparkleSize.Add(0.7f);
                    sparkleAngle.Add((float)(Math.PI * 2) / 6 * (i + 1));
                    sparkleLocs.Add(new Vector2((float)(Math.Sin(sparkleAngle[i]) * sparkleDistance[i]) + aimLoc.X,
                                        (float)(Math.Cos(sparkleAngle[i]) * sparkleDistance[i]) + aimLoc.Y));
                }
                sparkleTimer = 0;
            }
        }
        public void playerShoot()
        {
            charging = false;
            shootAnimate = true;
            fullCharge = false;
            spriteFrame.X = 0;
            spriteNum = 0;
            if (currentDirHor == Direction.right)
            {
                spriteFrame.Y = 3;
            }
            else if (currentDirHor == Direction.left)
            {
                spriteFrame.Y = 8;
            }
        }
        #endregion

        #region Col States, Movesprite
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
        #endregion

        #region Draw Methods
        protected void drawCharge()
        {
            sparkleSpin += 0.15f;
            for (int i = 0; i < sparkleLocs.Count; i++)
            {
                sparkleAngle[i] -= 0.05f;
                sparkleDistance[i] -= 1;
                sparkleSize[i] -= 0.02f;
                sparkleLocs[i] = new Vector2((float)(Math.Sin(sparkleAngle[i]) * sparkleDistance[i]) + aimLoc.X,
                                (float)(Math.Cos(sparkleAngle[i]) * sparkleDistance[i]) + aimLoc.Y);

                spriteBatch.Draw(sparkle, sparkleLocs[i] + StageOffset, new Rectangle(0, 0, sparkle.Width, sparkle.Height), Color.White, sparkleSpin,
                new Vector2(sparkle.Width / 2, sparkle.Height / 2), sparkleSize[i], SpriteEffects.None, 0);
            }

            for (int i = 0; i < sparkleLocs.Count; i++)
            {
                if (sparkleDistance[i] < 0)
                {
                    sparkleAngle.RemoveAt(i);
                    sparkleDistance.RemoveAt(i);
                    sparkleLocs.RemoveAt(i);
                    sparkleSize.RemoveAt(i);
                    i = 0;
                }
            }

            if (fullCharge)
            {
                for (int i = 0; i < 6; i++)
                {
                    fullSpin -= 0.05f;
                    float sparkleAngleFull = (float)((Math.PI * 2) / 6 * (i + 1)) + fullSpin;
                    Vector2 sparkleLocFull = new Vector2((float)(Math.Sin(sparkleAngleFull) * 15) + aimLoc.X,
                                        (float)(Math.Cos(sparkleAngleFull) * 15) + aimLoc.Y);
                    float sparkleSizeFull = 0.4f;

                    spriteBatch.Draw(sparkle, sparkleLocFull + StageOffset, new Rectangle(0, 0, sparkle.Width, sparkle.Height),
                        Color.Red, sparkleSpin, new Vector2(sparkle.Width / 2, sparkle.Height / 2),
                        sparkleSizeFull, SpriteEffects.None, 0);
                }
            }
        }
        protected void drawEmblem()
        {
            if (emblemCircleAnimate)
            {
                if (emblemCircleOffset.Y < 0)
                {
                    bubbleOffset.Y--;
                    emblemCircleOffset.Y++;
                    emblemCircleSize += 0.04f;
                    emblemCircleTrans += 0.04f;

                    if (emblemCircleOffset.Y == -15)
                    {
                        bubblePos.Add(new Vector2(0, emblemCircleOffset.Y));
                    }
                    if (emblemCircleOffset.Y == -8)
                    {
                        bubblePos.Add(new Vector2(-20, emblemCircleOffset.Y));
                        bubblePos.Add(new Vector2(20, emblemCircleOffset.Y));
                    }
                    if (emblemCircleOffset.Y == -1)
                    {
                        bubblePos.Add(new Vector2(-30, emblemCircleOffset.Y + 10));
                        bubblePos.Add(new Vector2(-10, emblemCircleOffset.Y + 10));
                        bubblePos.Add(new Vector2(10, emblemCircleOffset.Y + 10));
                        bubblePos.Add(new Vector2(30, emblemCircleOffset.Y + 10));
                    }


                    //Random bubbleRandom = new Random();

                    //bubblePos.Add(new Vector2(bubbleRandom.Next((int)emblemCircleOffset.Y,(int)-emblemCircleOffset.Y -1),emblemCircleOffset.Y));
                }
                else
                {
                    if (!bubbleStart)
                    {
                        bubbleStart = true;
                    }
                    emblemCircleTrans -= 0.035f;
                }


                spriteBatch.Draw(emblemPics[emblemCircleNum], new Vector2(20, 5) + emblemCircleOffset + spritePosition + StageOffset,
                null, Color.White * emblemCircleTrans, 0, new Vector2(50, 0), emblemCircleSize, SpriteEffects.None, 1);



                if (emblemCircleTrans <= 0)
                {
                    emblemCircleAnimate = false;
                }

                if (bubbleStart)
                {
                    //bubbleOffset.Y--;
                    //bubbleTrans -= 0.035f;

                    if (bubbleTrans <= 0)
                    {
                        bubbleStart = false;
                        bubblePos.Clear();
                    }
                }


                bubbleRotate += 0.05f;
                for (int i = 0; i < bubblePos.Count; i++)
                {
                    spriteBatch.Draw(emblemBubble[emblemCircleNum],
                      new Vector2(20, 78) + bubblePos[i] + bubbleOffset + spritePosition + StageOffset,
                      null, Color.White * bubbleTrans, bubbleRotate,
                      new Vector2(emblemBubble[emblemCircleNum].Width / 2, 0),
                      1, SpriteEffects.None, 0);
                }

            }
        }
        public void startShotDraw(int currentEmblem)
        {
            emblemCircleAnimate = true;
            emblemCircleOffset.Y = -20;
            emblemCircleSize = 0.2f;
            emblemCircleTrans = 0.2f;
            emblemCircleNum = currentEmblem;
            bubbleStart = false;
            bubblePos.Clear();
            bubbleTrans = 1;
            bubbleOffset = new Vector2();
        }
        #endregion

        #region Base Methods
        public override void Initialize()
        {
            //Load elements
            this.characterSheet = game.Content.Load<Texture2D>("Character\\Fortune");
            this.sparkle = game.Content.Load<Texture2D>("Character\\Sparkle");

            for (int i = 0; i < emblemPics.Length; i++)
            {
                emblemPics[i] = game.Content.Load<Texture2D>("Emblem\\Circle\\" + eqiuppedEmblems[i].ToString() + "Circle");
                emblemBubble[i] = game.Content.Load<Texture2D>("Emblem\\Bubble\\" + eqiuppedEmblems[i].ToString() + "Bubble");
            }

            //Sprite info
            this.SpriteWidth = 40;
            this.SpriteHeight = 80;

            //Direction info
            this.move = 300;
            this.acceleration = 100;
            this.accelLimit = 2;
            this.currentAccel = 0;
            this.fall = 400;
            this.jumpSpeed = 500;
            this.jumpHeight = 8399;
            this.currentJump = 0;
            this.climbMove = 200;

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
            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);

            controls(gameTime);
            #region Invuln
            if (invulnerable)
            {
                //if (false)
                //{
                //    if (!knockBacked)
                //    {
                //        setControls(false);

                //        if (currentDirHor == Direction.right)
                //        {
                //            knockDirection = Direction.left;
                //        }
                //        else if (currentDirHor == Direction.left)
                //        {
                //            knockDirection = Direction.right;
                //        }

                //        knockTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                //        if (knockTimer > knockInterval)
                //        {
                //            if (knockDirection == Direction.left)
                //            {
                //                spriteMove = new Vector2(-move, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                //                currentDirHor = knockDirection;
                //                moveSprite(spriteMove);
                //                checkBumpHor(gameTime, knockDirection);
                //                currentDirHor = Direction.right;
                //            }
                //            else
                //            {
                //                spriteMove = new Vector2(+move, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                //                currentDirHor = knockDirection;
                //                moveSprite(spriteMove);
                //                checkBumpHor(gameTime, knockDirection);
                //                currentDirHor = Direction.left;
                //            }

                //            knockTimer = 0f;
                //            knockDuration++;
                //            setControls(true);
                //            adjustLevel();
                //            setControls(false);
                //        }

                //        if (knockDuration >= knockLimit)
                //        {
                //            knockBacked = true;
                //            setControls(true);
                //            knockDuration = 0;
                //        }
                //    }
                //    else
                //    {
                //        knockBacked = true;
                //    }
                //}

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
            #endregion

            if (charging)
            {
                chargeAnimate(gameTime);
            }

            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(SpriteSortMode.BackToFront, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));

            //spriteBatch.Draw(dot, offsetBorder, Color.Gold);
            //spriteBatch.Draw(dot, stageOffset + borderLocations[4], borderRecs[4], Color.Purple);
            for (int i = 0; i < 4; i++)
            {
                spriteBatch.Draw(dot, StageOffset + borderLocations[i], BorderRecs[i], Color.Red);
            }
            spriteSourceRect = new Rectangle(
                Convert.ToInt32(spriteFrame.X) * SpriteWidth,
                Convert.ToInt32(spriteFrame.Y) * SpriteHeight,
                SpriteWidth,
                SpriteHeight);
            spriteBatch.Draw(characterSheet, new Vector2(0, -1) + spritePosition + StageOffset, spriteSourceRect,
                spriteColor, 0, new Vector2(0, 0), 1, SpriteEffects.None, 0.5f);


            drawCharge();
            drawEmblem();

            //for (int i = 0; i < levelStage.Tiles.Count; i++)
            //{
            //    spriteBatch.Draw(dot, levelStage.Tiles[i].borderLocations[0] + stageOffset, levelStage.Tiles[i].borderRecs[0], Color.White);
            //    spriteBatch.Draw(dot, levelStage.Tiles[i].borderLocations[1] + stageOffset, levelStage.Tiles[i].borderRecs[1], Color.White);
            //    spriteBatch.Draw(dot, levelStage.Tiles[i].borderLocations[2] + stageOffset, levelStage.Tiles[i].borderRecs[2], Color.White);
            //    spriteBatch.Draw(dot, levelStage.Tiles[i].borderLocations[3] + stageOffset, levelStage.Tiles[i].borderRecs[3], Color.White);
            //}

            //spriteBatch.Draw(dot, new Vector2(hitBox.X,hitBox.Y) + stageOffset, hitBox, Color.White);

            spriteBatch.End();
        }
        #endregion

        #region keyChecks
        protected bool CheckTap(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
                oldKeyboardState.IsKeyDown(theKey);
        }
        protected bool CheckKey(Keys theKey)
        {
            currentKey = theKey;
            return oldKeyboardState.IsKeyDown(theKey);
        }
        protected bool ReleaseKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey);
        }
        protected bool CheckTap(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton) &&
                oldGamepadState.IsButtonDown(theButton);
        }
        protected bool CheckKey(Buttons theButton)
        {
            currentButton = theButton;
            return oldGamepadState.IsButtonDown(theButton);
        }
        protected bool ReleaseKey(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton);
        }
        #endregion

        public Vector2 AimLoc
        {
            get { return aimLoc; }
            set { aimLoc = value; }
        }
        public Rectangle HitBox
        {
            get { return hitBox; }
            set { hitBox = value; }
        }
        public bool Invulnerable
        {
            get { return invulnerable; }
            set { invulnerable = value; }
        }
        public float ChargeInterval
        {
            get { return chargeInterval; }
            set { chargeInterval = value; }
        }
        public float InvInterval
        {
            get { return invInterval; }
            set { invInterval = value; }
        }
        public float InvTimer
        {
            get { return invTimer; }
            set { invTimer = value; }
        }
        public float ChargeSize
        {
            get { return chargeSize; }
            set { chargeSize = value; }
        }
        public bool Shooting
        {
            get { return shooting; }
            set { shooting = value; }
        }
        public bool SpecialShooting
        {
            get { return specialShooting; }
            set { specialShooting = value; }
        }
        public bool Flying
        {
            get { return flying; }
            set { flying = value; }
        }
    }
}
