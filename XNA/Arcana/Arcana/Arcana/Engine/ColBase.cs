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

namespace Arcana.Engine
{
    enum Direction { left, right, up, down};
    enum State { fall, jump, stationary, hang, idle, climbing};
    enum borderLoc { up = 0, down = 1, left = 2, right = 3, fall = 4 };

    class ColBase : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected SpriteBatch spriteBatch;
        protected Texture2D dot;
        protected bool allowControls = true;
        protected bool phase = false;
        protected SpriteFont baseFont;

        //Elements
        protected Stage levelStage;
        private List<ObstacleBase> obstacles = new List<ObstacleBase>();

        //Sprite info
        protected int spriteNum = 0, spriteWidth = 0, spriteHeight = 0;
        protected Vector2 spritePosition, spriteMove = new Vector2();
        protected Rectangle spriteSourceRect;

        //Origin info
        protected int originX = 0;
        protected int originY = 0;

        //Direction info
        protected bool moving = false, jumpLock = false, climable = false;
        protected float accelTimer = 0f, accelInterval = 400f;
        protected float hangTimer = 0f, hangInterval = 100f;
        protected int move = 0, acceleration = 0, accelLimit = 0, currentAccel = 0, 
            fall = 0,jumpSpeed = 0, jumpHeight = 0, currentJump = 0, climbMove = 0;
        protected Direction currentDirHor = Direction.right, currentDirVer = Direction.down;
        protected State currentState = State.fall;

        //View info
        private Vector2 stageOffset = new Vector2(381, 452);
        protected Rectangle offsetBorder = new Rectangle(262, 150, 275, 300);

        //Collision info
        protected bool falling = false, jumping = false, jumpRelease = false, bumpTop = false,
            bumpLeft = false, bumpRight = false, bumpUp = false, bumpDown = false ;
        protected int borderInsetLR = 0, borderInsetUD = 0;
        protected Rectangle newSpritePosDirHor = new Rectangle(), oldSpritePosDirHor = new Rectangle(),
            newSpritePosDirVer = new Rectangle(), oldSpritePosDirVer = new Rectangle(),
        newSpritePosState = new Rectangle(), oldSpritePosState = new Rectangle();
        private Rectangle[] borderRecs = new Rectangle[5];
        protected Vector2[] borderLocations = new Vector2[5];

        public ColBase(Game game, SpriteBatch spriteBatch)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.dot = game.Content.Load<Texture2D>("Dot");
        }

        public override void Initialize()
        {
            this.baseFont = game.Content.Load<SpriteFont>("Fonts\\testFont");

            borderLocations[(int)borderLoc.up] = new Vector2(spritePosition.X + borderInsetLR, spritePosition.Y + borderInsetUD);
            borderLocations[(int)borderLoc.down] = new Vector2(spritePosition.X + borderInsetLR, spritePosition.Y + spriteHeight - 1 - borderInsetUD);
            borderLocations[(int)borderLoc.left] = new Vector2(spritePosition.X + borderInsetLR, spritePosition.Y + (borderInsetUD + 1));
            borderLocations[(int)borderLoc.right] = new Vector2(spritePosition.X + spriteWidth - (borderInsetLR + 1), spritePosition.Y + (borderInsetUD + 1));
            borderLocations[(int)borderLoc.fall] = new Vector2(spritePosition.X + borderInsetLR, spritePosition.Y + spriteHeight - 1 - borderInsetUD);

            for (int i = 0; i < borderLocations.Length; i++)
            {
                borderLocations[i].X -= originX;
                borderLocations[i].Y -= originY;
            }

            borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X, (int)borderLocations[(int)borderLoc.up].Y, spriteWidth - (borderInsetLR * 2), 1);
            borderRecs[(int)borderLoc.down] = new Rectangle((int)borderLocations[(int)borderLoc.down].X, (int)borderLocations[(int)borderLoc.down].Y, spriteWidth - (borderInsetLR * 2), 1);
            borderRecs[(int)borderLoc.left] = new Rectangle((int)borderLocations[(int)borderLoc.left].X, (int)borderLocations[(int)borderLoc.left].Y, 1, spriteHeight - 2 - (borderInsetUD * 2));
            borderRecs[(int)borderLoc.right] = new Rectangle((int)borderLocations[(int)borderLoc.right].X, (int)borderLocations[(int)borderLoc.right].Y, 1, spriteHeight - 2 - (borderInsetUD * 2));
            borderRecs[(int)borderLoc.fall] = new Rectangle((int)borderLocations[(int)borderLoc.fall].X, (int)borderLocations[(int)borderLoc.fall].Y, spriteWidth - (borderInsetLR * 2), 4);
        }
        public virtual void moveSprite(Vector2 spriteMove)
        {
            setOldSpritePos();
            spritePosition += spriteMove;
            for (int i = 0; i < 5; i++)
            {
                borderLocations[i] += spriteMove;
                borderRecs[i].X = (int)borderLocations[i].X;
                borderRecs[i].Y = (int)borderLocations[i].Y;
            }
            setNewSpritePos();
        }

        protected virtual void jumpState(GameTime gameTime)
        {
            bumpTop = false;
            Rectangle bumper = new Rectangle(newSpritePosState.X, newSpritePosState.Y, 
                newSpritePosState.Width, oldSpritePosState.Y - newSpritePosState.Y);


            for (int i = 0; i < obstacles.Count; i++)
            {
                if (bumper.Intersects(obstacles[i].BorderRecs[(int)borderLoc.down]) ||
                                borderRecs[(int)borderLoc.up].Intersects(obstacles[i].BorderRecs[(int)borderLoc.down]))
                {
                    bumpTop = true;
                    Vector2 topDif = new Vector2(0, obstacles[i].BorderLocations[(int)borderLoc.down].Y
                        + obstacles[i].BorderRecs[(int)borderLoc.down].Height - newSpritePosState.Y);
                    moveSprite(topDif);
                    oldSpritePosState.Y += (int)topDif.Y;
                    newSpritePosState.Y += (int)topDif.Y;
                    break;
                }
            }

            if (!bumpTop)
            {
                for (int i = 0; i < levelStage.Tiles.Count; i++)
                {
                    if (bumper.Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.down]))
                    {
                        bumpTop = true;
                        Vector2 topDif = new Vector2(0, levelStage.Tiles[i].BorderLocations[(int)borderLoc.down].Y - newSpritePosState.Y + 1);
                        moveSprite(topDif);
                        oldSpritePosState.Y += (int)topDif.Y;
                        newSpritePosState.Y += (int)topDif.Y;
                        break;
                    }
                }
            }

            if (!bumpTop)
            {
                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                {
                    if (bumper.Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.down]))
                    {
                        bumpTop = true;
                        Vector2 topDif = new Vector2(0, levelStage.BorderTiles[i].BorderLocations[(int)borderLoc.down].Y - newSpritePosState.Y + 1);
                        moveSprite(topDif);
                        oldSpritePosState.Y += (int)topDif.Y;
                        newSpritePosState.Y += (int)topDif.Y;
                        break;
                    }
                }
            }
        }
        protected virtual void fallState(GameTime gameTime)
        {
            falling = true;

            Rectangle bumper = new Rectangle(oldSpritePosState.X, oldSpritePosState.Y, 
                newSpritePosState.Width, newSpritePosState.Y - oldSpritePosState.Y);

            for (int i = 0; i < obstacles.Count; i++)
            {
                if (bumper.Intersects(obstacles[i].BorderRecs[(int)borderLoc.up]))
                {
                    falling = false;
                    Vector2 fallDif = new Vector2(0, obstacles[i].BorderLocations[(int)borderLoc.up].Y - newSpritePosState.Y - 1);
                    moveSprite(fallDif);
                    oldSpritePosState.Y += (int)fallDif.Y;
                    newSpritePosState.Y += (int)fallDif.Y;
                    currentJump = 0;
                    currentState = State.stationary;
                    break;
                }
            }

            if (falling)
            {
                for (int i = 0; i < levelStage.Tiles.Count; i++)
                {
                    if (bumper.Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.up]))
                    {
                        falling = false;
                        Vector2 fallDif = new Vector2(0, levelStage.Tiles[i].BorderLocations[(int)borderLoc.up].Y - newSpritePosState.Y - 2);
                        moveSprite(fallDif);
                        oldSpritePosState.Y += (int)fallDif.Y;
                        newSpritePosState.Y += (int)fallDif.Y;
                        currentJump = 0;
                        currentState = State.stationary;
                        break;
                    }
                }
            }

            if (falling)
            {
                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                {
                    if (bumper.Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.up]))
                    {
                        falling = false;
                        Vector2 fallDif = new Vector2(0, levelStage.BorderTiles[i].BorderLocations[(int)borderLoc.up].Y - newSpritePosState.Y - 2);
                        moveSprite(fallDif);
                        oldSpritePosState.Y += (int)fallDif.Y;
                        newSpritePosState.Y += (int)fallDif.Y;
                        currentJump = 0;
                        currentState = State.stationary;
                        break;
                    }
                }
            }
        }
        protected virtual void stationaryState(GameTime gameTime)
        {
            currentState = State.fall;

            for (int i = 0; i < obstacles.Count; i++)
            {
                if (borderRecs[(int)borderLoc.fall].Intersects(obstacles[i].BorderRecs[(int)borderLoc.up]))
                {
                    currentState = State.stationary;
                    jumpLock = false;
                    bumpTop = false;
                    break;
                }
            }
            for (int i = 0; i < obstacles.Count; i++)
            {
                if (borderRecs[(int)borderLoc.down].Intersects(obstacles[i].BorderRecs[(int)borderLoc.up]))
                {
                    Vector2 fallDif = new Vector2(0, obstacles[i].BorderLocations[(int)borderLoc.up].Y - borderRecs[(int)borderLoc.down].Y - 1);
                    moveSprite(fallDif);
                    break;
                }
            }
            if (currentState == State.fall)
            {
                for (int i = 0; i < levelStage.Tiles.Count; i++)
                {
                    if (borderRecs[(int)borderLoc.fall].Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.up]))
                    {
                        currentState = State.stationary;
                        jumpLock = false;
                        bumpTop = false;
                        break;
                    }
                }
            }
            if (currentState == State.fall)
            {
                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                {
                    if (borderRecs[(int)borderLoc.fall].Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.up]))
                    {
                        currentState = State.stationary;
                        jumpLock = false;
                        bumpTop = false;
                        break;
                    }
                }
            }
        }
        protected virtual void hangState(GameTime gameTime)
        {
            hangTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (hangTimer > hangInterval)
            {
                currentState = State.fall;
                jumping = false;
                jumpRelease = false;

                hangTimer = 0f;
            }
        }
        protected virtual void climbState()
        {
            if (!climable)
            {
                currentState = State.fall;
            }
        }

        protected void checkBumpHor(GameTime gameTime, Direction dir)
        {
            if (!phase)
            {
                bumpLeft = false;
                bumpRight = false;
                switch (dir)
                {
                    case Direction.left:
                        {
                            #region left
                            Rectangle bumper = new Rectangle(newSpritePosDirHor.X, newSpritePosDirHor.Y, 
                                oldSpritePosDirHor.X - newSpritePosDirHor.X, newSpritePosDirHor.Height);

                            for (int i = 0; i < obstacles.Count; i++)
                            {
                                if (bumper.Intersects(obstacles[i].BorderRecs[(int)borderLoc.right]) ||
                                    borderRecs[(int)borderLoc.left].Intersects(obstacles[i].BorderRecs[(int)borderLoc.right]))
                                {
                                    bumpLeft = true;
                                    Vector2 leftDif = new Vector2(obstacles[i].BorderLocations[(int)borderLoc.right].X
                                        + obstacles[i].BorderRecs[(int)borderLoc.right].Width - newSpritePosDirHor.X, 0);
                                    moveSprite(leftDif);
                                    oldSpritePosDirHor.X += (int)leftDif.X;
                                    newSpritePosDirHor.X += (int)leftDif.X;
                                    moving = false;
                                    currentAccel = 0;
                                    break;
                                }
                            }

                            if (!bumpLeft)
                            {
                                for (int i = 0; i < levelStage.Tiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.right]))
                                    {
                                        bumpLeft = true;
                                        Vector2 leftDif = new Vector2(levelStage.Tiles[i].BorderLocations[(int)borderLoc.right].X 
                                            - newSpritePosDirHor.X + 1, 0);
                                        moveSprite(leftDif);
                                        oldSpritePosDirHor.X += (int)leftDif.X;
                                        newSpritePosDirHor.X += (int)leftDif.X;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }

                            if (!bumpLeft)
                            {
                                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.right]))
                                    {
                                        bumpLeft = true;
                                        Vector2 leftDif = new Vector2(levelStage.BorderTiles[i].BorderLocations[(int)borderLoc.right].X
                                            - newSpritePosDirHor.X + 1, 0);
                                        moveSprite(leftDif);
                                        oldSpritePosDirHor.X += (int)leftDif.X;
                                        newSpritePosDirHor.X += (int)leftDif.X;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }
                            break;
                            #endregion
                        }
                    case Direction.right:
                        {
                            #region right
                            Rectangle bumper = new Rectangle(oldSpritePosDirHor.X, oldSpritePosDirHor.Y, 
                                newSpritePosDirHor.X - oldSpritePosDirHor.X, oldSpritePosDirHor.Height);

                            for (int i = 0; i < obstacles.Count; i++)
                            {
                                if (bumper.Intersects(obstacles[i].BorderRecs[(int)borderLoc.left]) ||
                                    borderRecs[(int)borderLoc.right].Intersects(obstacles[i].BorderRecs[(int)borderLoc.left]))
                                {
                                    bumpRight = true;
                                    Vector2 rightDif = new Vector2(obstacles[i].BorderLocations[(int)borderLoc.left].X - newSpritePosDirHor.X - 2, 0);
                                    moveSprite(rightDif);
                                    oldSpritePosDirHor.X += (int)rightDif.X;
                                    newSpritePosDirHor.X += (int)rightDif.X;
                                    moving = false;
                                    currentAccel = 0;
                                    break;
                                }
                            }

                            if (!bumpRight)
                            {
                                for (int i = 0; i < levelStage.Tiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.left]))
                                    {
                                        bumpRight = true;
                                        Vector2 rightDif = new Vector2(levelStage.Tiles[i].BorderLocations[(int)borderLoc.left].X 
                                            - newSpritePosDirHor.X - 2, 0);
                                        moveSprite(rightDif);
                                        oldSpritePosDirHor.X += (int)rightDif.X;
                                        newSpritePosDirHor.X += (int)rightDif.X;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }

                            if (!bumpRight)
                            {
                                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.left]))
                                    {
                                        bumpRight = true;
                                        Vector2 rightDif = new Vector2(levelStage.BorderTiles[i].BorderLocations[(int)borderLoc.left].X
                                            - newSpritePosDirHor.X - 2, 0);
                                        moveSprite(rightDif);
                                        oldSpritePosDirHor.X += (int)rightDif.X;
                                        newSpritePosDirHor.X += (int)rightDif.X;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }
                            break;
                            #endregion
                        }
                }
            }
        }
        protected void checkBumpVer(GameTime gameTime, Direction dir)
        {
            if (!phase)
            {
                bumpUp = false;
                bumpDown = false;
                switch (dir)
                {
                    case Direction.up:
                        {
                            #region up
                            Rectangle bumper = new Rectangle(newSpritePosDirVer.X, newSpritePosDirVer.Y, 
                                newSpritePosDirVer.Width, oldSpritePosDirVer.Y - newSpritePosDirVer.Y);

                            for (int i = 0; i < obstacles.Count; i++)
                            {
                                if (bumper.Intersects(obstacles[i].BorderRecs[(int)borderLoc.down]) ||
                                    borderRecs[(int)borderLoc.left].Intersects(obstacles[i].BorderRecs[(int)borderLoc.up]))
                                {
                                    bumpUp = true;
                                    Vector2 upDif = new Vector2(0, obstacles[i].BorderLocations[(int)borderLoc.down].Y
                                        + obstacles[i].BorderRecs[(int)borderLoc.down].Height - newSpritePosDirVer.Y);
                                    moveSprite(upDif);
                                    oldSpritePosDirVer.Y += (int)upDif.Y;
                                    newSpritePosDirVer.Y += (int)upDif.Y;
                                    moving = false;
                                    currentAccel = 0;
                                    break;
                                }
                            }

                            if (!bumpUp)
                            {
                                for (int i = 0; i < levelStage.Tiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.down]))
                                    {
                                        bumpUp = true;
                                        Vector2 upDif = new Vector2(0, levelStage.Tiles[i].BorderLocations[(int)borderLoc.down].Y 
                                            - newSpritePosDirVer.Y + 1);
                                        moveSprite(upDif);
                                        oldSpritePosDirVer.Y += (int)upDif.Y;
                                        newSpritePosDirVer.Y += (int)upDif.Y;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }

                            if (!bumpUp)
                            {
                                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.down]))
                                    {
                                        bumpUp = true;
                                        Vector2 upDif = new Vector2(0, levelStage.BorderTiles[i].BorderLocations[(int)borderLoc.down].Y
                                            - newSpritePosDirVer.Y + 1);
                                        moveSprite(upDif);
                                        oldSpritePosDirVer.Y += (int)upDif.Y;
                                        newSpritePosDirVer.Y += (int)upDif.Y;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }

                            break;
                            #endregion
                        }
                    case Direction.down:
                        {
                            #region down
                            Rectangle bumper = new Rectangle(oldSpritePosDirVer.X, oldSpritePosDirVer.Y, 
                                oldSpritePosDirVer.Width, newSpritePosDirVer.Y - oldSpritePosDirVer.Y);

                            for (int i = 0; i < obstacles.Count; i++)
                            {
                                if (bumper.Intersects(obstacles[i].BorderRecs[(int)borderLoc.up]) ||
                                    borderRecs[(int)borderLoc.right].Intersects(obstacles[i].BorderRecs[(int)borderLoc.down]))
                                {
                                    bumpDown = true;
                                    Vector2 downDif = new Vector2(0, obstacles[i].BorderLocations[(int)borderLoc.up].Y - newSpritePosDirVer.Y - 2);
                                    moveSprite(downDif);
                                    oldSpritePosDirVer.Y += (int)downDif.Y;
                                    newSpritePosDirVer.Y += (int)downDif.Y;
                                    moving = false;
                                    currentAccel = 0;
                                    break;
                                }
                            }

                            if (!bumpDown)
                            {
                                for (int i = 0; i < levelStage.Tiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.Tiles[i].BorderRecs[(int)borderLoc.up]))
                                    {
                                        bumpDown = true;
                                        Vector2 downDif = new Vector2(0, levelStage.Tiles[i].BorderLocations[(int)borderLoc.up].Y 
                                            - newSpritePosDirVer.Y - 2);
                                        moveSprite(downDif);
                                        oldSpritePosDirVer.Y += (int)downDif.Y;
                                        newSpritePosDirVer.Y += (int)downDif.Y;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }

                            if (!bumpDown)
                            {
                                for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                                {
                                    if (bumper.Intersects(levelStage.BorderTiles[i].BorderRecs[(int)borderLoc.up]))
                                    {
                                        bumpDown = true;
                                        Vector2 downDif = new Vector2(0, levelStage.BorderTiles[i].BorderLocations[(int)borderLoc.up].Y
                                            - newSpritePosDirVer.Y - 2);
                                        moveSprite(downDif);
                                        oldSpritePosDirVer.Y += (int)downDif.Y;
                                        newSpritePosDirVer.Y += (int)downDif.Y;
                                        moving = false;
                                        currentAccel = 0;
                                        break;
                                    }
                                }
                            }
                            break;
                            #endregion
                        }
                }
            }
        }
        protected void checkState(GameTime gameTime, State state)
        {
            if (!phase)
            {
                switch (state)
                {
                    case State.jump:
                        {
                            jumpState(gameTime);
                            break;
                        }
                    case State.fall:
                        {
                            fallState(gameTime);
                            break;
                        }
                    case State.stationary:
                        {
                            stationaryState(gameTime);
                            break;
                        }
                    case State.hang:
                        {
                            hangState(gameTime);
                            break;
                        }
                    case State.idle:
                        {
                            break;
                        }
                    case State.climbing:
                        {
                            climbState();
                            break;
                        }
                }
            }
        }
        protected void setOldSpritePos()
        {
            switch (currentDirHor)
            {
                case Direction.left:
                    {
                        oldSpritePosDirHor = new Rectangle((
                    int)borderLocations[(int)borderLoc.left].X,
                    (int)borderLocations[(int)borderLoc.left].Y,
                    borderRecs[(int)borderLoc.left].Width,
                    borderRecs[(int)borderLoc.left].Height);
                        break;

                    }
                case Direction.right:
                    {
                        oldSpritePosDirHor = new Rectangle(
                    (int)borderLocations[(int)borderLoc.right].X,
                    (int)borderLocations[(int)borderLoc.right].Y,
                    borderRecs[(int)borderLoc.right].Width,
                    borderRecs[(int)borderLoc.right].Height);
                        break;
                    }
            }

            switch (currentDirVer)
            {
                case Direction.up:
                    {
                        oldSpritePosDirVer = new Rectangle(
                    (int)borderLocations[(int)borderLoc.up].X,
                    (int)borderLocations[(int)borderLoc.up].Y,
                    borderRecs[(int)borderLoc.up].Width,
                    borderRecs[(int)borderLoc.up].Height);
                        break;
                    }
                case Direction.down:
                    {
                        oldSpritePosDirVer = new Rectangle(
                    (int)borderLocations[(int)borderLoc.down].X,
                    (int)borderLocations[(int)borderLoc.down].Y,
                    borderRecs[(int)borderLoc.down].Width,
                    borderRecs[(int)borderLoc.down].Height);
                        break;
                    }
            }


            switch (currentState)
            {
                case State.jump:
                    {
                        oldSpritePosState = new Rectangle(
                    (int)borderLocations[(int)borderLoc.up].X,
                    (int)borderLocations[(int)borderLoc.up].Y,
                    borderRecs[(int)borderLoc.up].Width,
                    borderRecs[(int)borderLoc.up].Height);
                        break;
                    }
                case State.fall:
                    {
                        oldSpritePosState = new Rectangle(
                    (int)borderLocations[(int)borderLoc.down].X,
                    (int)borderLocations[(int)borderLoc.down].Y,
                    borderRecs[(int)borderLoc.down].Width,
                    borderRecs[(int)borderLoc.down].Height);
                        break;
                    }
            }
        }
        protected void setNewSpritePos()
        {
            switch (currentDirHor)
            {
                case Direction.left:
                    {
                        newSpritePosDirHor = new Rectangle(
                    (int)borderLocations[(int)borderLoc.left].X,
                    (int)borderLocations[(int)borderLoc.left].Y,
                    borderRecs[(int)borderLoc.left].Width,
                    borderRecs[(int)borderLoc.left].Height);
                        break;
                    }
                case Direction.right:
                    {
                        newSpritePosDirHor = new Rectangle(
                    (int)borderLocations[(int)borderLoc.right].X,
                    (int)borderLocations[(int)borderLoc.right].Y,
                    borderRecs[(int)borderLoc.right].Width,
                    borderRecs[(int)borderLoc.right].Height);
                        break;
                    }
            }

            switch (currentDirVer)
            {
                case Direction.up:
                    {
                        newSpritePosDirVer = new Rectangle(
                   (int)borderLocations[(int)borderLoc.up].X,
                   (int)borderLocations[(int)borderLoc.up].Y,
                   borderRecs[(int)borderLoc.up].Width,
                   borderRecs[(int)borderLoc.up].Height);
                        break;
                    }
                case Direction.down:
                    {
                        newSpritePosDirVer = new Rectangle(
                    (int)borderLocations[(int)borderLoc.down].X,
                    (int)borderLocations[(int)borderLoc.down].Y,
                    borderRecs[(int)borderLoc.down].Width,
                    borderRecs[(int)borderLoc.down].Height);
                        break;
                    }
            }

            switch (currentState)
            {
                case State.jump:
                    {
                        newSpritePosState = new Rectangle(
                   (int)borderLocations[(int)borderLoc.up].X,
                   (int)borderLocations[(int)borderLoc.up].Y,
                   borderRecs[(int)borderLoc.up].Width,
                   borderRecs[(int)borderLoc.up].Height);
                        break;
                    }
                case State.fall:
                    {
                        newSpritePosState = new Rectangle(
                    (int)borderLocations[(int)borderLoc.down].X,
                    (int)borderLocations[(int)borderLoc.down].Y,
                    borderRecs[(int)borderLoc.down].Width,
                    borderRecs[(int)borderLoc.down].Height);
                        break;
                    }
            }
        }
        protected static bool IsOdd(int value)
        {
            return value % 2 != 0;
        }

        public List<ObstacleBase> Obstacles
        {
            get { return obstacles; }
            set { obstacles = value; }
        }
        public Rectangle[] BorderRecs
        {
            get { return borderRecs; }
            set { borderRecs = value; }
        }
        public Vector2 StageOffset
        {
            get { return stageOffset; }
            set { stageOffset = value; }
        }
        public Vector2 SpritePosition
        {
            get { return spritePosition; }
            set { spritePosition = value; }
        }
        public bool Phase
        {
            get { return phase; }
            set { phase = value; }
        }
        public bool AllowControls
        {
            get { return allowControls; }
            set { allowControls = value; }
        }
        public int SpriteWidth
        {
            get { return spriteWidth; }
            set { spriteWidth = value; }
        }
        public int SpriteHeight
        {
            get { return spriteHeight; }
            set { spriteHeight = value; }
        }
        public Rectangle OffsetBorder
        {
            get { return offsetBorder; }
            set { offsetBorder = value; }
        }
        public Direction CurrentDirHor
        {
            get { return currentDirHor; }
            set { currentDirHor = value; }
        }
    }
}
