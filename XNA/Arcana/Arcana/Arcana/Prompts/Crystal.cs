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
namespace Arcana.Prompts
{
    class Crystal : PromptBase
    {
        private SpriteBatch spriteBatch;
        private LevelBase level;
        private Stage levelStage;
        private Stats stats;
        private Texture2D crystalPic;
        private float rotation = 0, size = 1f,
            lifeTimer = 0, lifeInterval = 7000;
        private Color crystalColour = new Color();
        private int value = 1;
        private bool flashing = false, flash = false;

        //Move info
        private Vector2 startPosition = new Vector2(), fallPoint = new Vector2();
        private float  speed = 300, spinSpeed = 0.35f, 
            angle = 0, distance = 0, 
            fallHeight = 0;
        private bool moving = true;
      
        //Collision
        private Rectangle[] borderRecs = new Rectangle[4];
        private Vector2[] borderLocations = new Vector2[4];
        private Direction vertDir = Direction.down,
           horDir = Direction.right;
        private bool bumpLeft = false, bumpRight = false, bumpUp = false, bumpDown = false;
        protected Rectangle newSpritePosDirHor = new Rectangle(), oldSpritePosDirHor = new Rectangle(),
            newSpritePosDirVer = new Rectangle(), oldSpritePosDirVer = new Rectangle();

        //Random Color
        private List<Color> randomColors = new List<Color>();


        //Trajectory
        //private List<Vector2> path = new List<Vector2>();

        public Crystal(Game game, SpriteBatch spriteBatch, Vector2 position, LevelBase level, Stage levelStage,Stats stats, int value)
            : base(game, position)
        {
            this.level = level;
            this.levelStage = levelStage;
            this.spriteBatch = spriteBatch;
            this.stats = stats;
            this.crystalPic = game.Content.Load<Texture2D>("Level\\Crystal" + value);
            this.startPosition = promptPosition;
            this.fallPoint = promptPosition;
            //this.size = (float) (1 + (0.1 * (value - 1)));
            setBorders();

            for (int i = 0; i < (value - 1); i++)
            {
                this.value *= 5;
            }

            Random angleRandom = new Random();
            int result = angleRandom.Next(62);

            if (result > 30)
            {
                horDir = Direction.right;
                angle += (float)((Math.PI / 180) * (result - 31));
            }
            else
            {
                horDir = Direction.left;
                angle -= (float)((Math.PI / 180) * result);
            }



            randomColors.Add(new Color(183, 43, 43)); //Red
            randomColors.Add(new Color(95, 114, 220)); //Blue
            randomColors.Add(new Color(80, 159, 54)); //Green
            randomColors.Add(new Color(138, 64, 117)); //Purple
            randomColors.Add(new Color(242, 190, 50)); //Yellow

            Random colourRandom = new Random();
            crystalColour = randomColors[colourRandom.Next(randomColors.Count)];
        }

        private void prompt()
        {
            stats.Crystals += value;
            game.Components.Remove(this);
            this.Dispose();
        }

        private void setBorders()
        {
            this.promptRec = new Rectangle(
                (int)promptPosition.X - (int)((crystalPic.Width / 2) * size),
                (int)promptPosition.Y - (int)((crystalPic.Height / 2) * size),
                (int)(crystalPic.Width * size),
                (int)(crystalPic.Height * size));

            borderLocations[(int)borderLoc.up] = new Vector2(promptRec.X, promptRec.Y);
            borderLocations[(int)borderLoc.down] = new Vector2(promptRec.X, promptRec.Y + promptRec.Height - 1);
            borderLocations[(int)borderLoc.left] = new Vector2(promptRec.X, promptRec.Y + 1);
            borderLocations[(int)borderLoc.right] = new Vector2(promptRec.X + promptRec.Width - 1, promptRec.Y + 1);

            borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X, (int)borderLocations[(int)borderLoc.up].Y, promptRec.Width, 1);
            borderRecs[(int)borderLoc.down] = new Rectangle((int)borderLocations[(int)borderLoc.down].X, (int)borderLocations[(int)borderLoc.down].Y, promptRec.Width, 1);
            borderRecs[(int)borderLoc.left] = new Rectangle((int)borderLocations[(int)borderLoc.left].X, (int)borderLocations[(int)borderLoc.left].Y, 1, promptRec.Height - 2);
            borderRecs[(int)borderLoc.right] = new Rectangle((int)borderLocations[(int)borderLoc.right].X, (int)borderLocations[(int)borderLoc.right].Y, 1, promptRec.Height - 2);
        }
        protected void checkBumpHor(GameTime gameTime, Direction dir)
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

                        for (int i = 0; i < level.Obstacles.Count; i++)
                        {
                            if (bumper.Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.right]) ||
                                borderRecs[(int)borderLoc.left].Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.right]))
                            {
                                bumpLeft = true;

                                angle += (-angle * 2);

                                startPosition = new Vector2(
                                    (float)(Math.Sin(-angle) * distance) + promptPosition.X,
                                    startPosition.Y);

                                horDir = Direction.right;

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

                                    angle += (-angle * 2);

                                    startPosition = new Vector2(
                                        (float)(Math.Sin(-angle) * distance) + promptPosition.X,
                                        startPosition.Y);

                                    horDir = Direction.right;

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

                                    angle += (-angle * 2);

                                    startPosition = new Vector2(
                                        (float)(Math.Sin(-angle) * distance) + promptPosition.X,
                                        startPosition.Y);

                                    horDir = Direction.right;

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

                        for (int i = 0; i < level.Obstacles.Count; i++)
                        {
                            if (bumper.Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.left]) ||
                                borderRecs[(int)borderLoc.right].Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.left]))
                            {
                                bumpRight = true;

                                angle += (-angle * 2);

                                startPosition = new Vector2(
                                    (float)(Math.Sin(-angle) * distance) + promptPosition.X,
                                    startPosition.Y);

                                horDir = Direction.left;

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

                                    angle += (-angle * 2);

                                    startPosition = new Vector2(
                                        (float)(Math.Sin(-angle) * distance) + promptPosition.X,
                                        startPosition.Y);

                                    horDir = Direction.left;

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

                                    angle += (-angle * 2);

                                    startPosition = new Vector2(
                                        (float)(Math.Sin(-angle) * distance) + promptPosition.X,
                                        startPosition.Y);

                                    horDir = Direction.left;

                                    break;
                                }
                            }
                        }
                        break;
                        #endregion
                    }
            }
        }
        protected void checkBumpVer(GameTime gameTime, Direction dir)
        {
            bumpUp = false;
            bumpDown = false;
            switch (dir)
            {
                case Direction.up:
                    {
                        if ((fallPoint.Y - fallHeight) > promptPosition.Y)
                        {
                            bumpUp = true;
                            fallPoint = promptPosition;

                            startPosition = new Vector2(
                                    startPosition.X,
                                    (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                            angle += (float)Math.PI - (angle * 2);

                            vertDir = Direction.down;
                        }


                        #region up
                        if (!bumpUp)
                        {
                            Rectangle bumper = new Rectangle(newSpritePosDirVer.X, newSpritePosDirVer.Y, 
                                newSpritePosDirVer.Width, oldSpritePosDirVer.Y - newSpritePosDirVer.Y);

                            for (int i = 0; i < level.Obstacles.Count; i++)
                            {
                                if (bumper.Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.down]) ||
                                    borderRecs[(int)borderLoc.left].Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.up]))
                                {
                                    bumpUp = true;
                                    fallPoint = promptPosition;
                                    startPosition = new Vector2(
                                            startPosition.X,
                                            (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                                    angle += (float)Math.PI - (angle * 2);

                                    vertDir = Direction.down;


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
                                        fallPoint = promptPosition;
                                        startPosition = new Vector2(
                                            startPosition.X,
                                            (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                                        angle += (float)Math.PI - (angle * 2);

                                        vertDir = Direction.down;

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
                                        fallPoint = promptPosition;
                                        startPosition = new Vector2(
                                            startPosition.X,
                                            (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                                        angle += (float)Math.PI - (angle * 2);

                                        vertDir = Direction.down;

                                        break;
                                    }
                                }
                            }
                        }
                        break;
                        #endregion
                    }
                case Direction.down:
                    {
                        #region down
                        Rectangle bumper = new Rectangle(oldSpritePosDirVer.X, oldSpritePosDirVer.Y, oldSpritePosDirVer.Width, 
                            newSpritePosDirVer.Y - oldSpritePosDirVer.Y);

                        for (int i = 0; i < level.Obstacles.Count; i++)
                        {
                            if (bumper.Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.up]) ||
                                borderRecs[(int)borderLoc.right].Intersects(level.Obstacles[i].BorderRecs[(int)borderLoc.down]))
                            {
                                bumpDown = true;

                                fallHeight = (promptPosition.Y - fallPoint.Y) / 2;

                                if (fallHeight > 20)
                                {
                                    fallPoint = promptPosition;
                                    startPosition = new Vector2(
                                    startPosition.X,
                                    (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                                    angle += (float)Math.PI - (angle * 2);

                                    vertDir = Direction.up;
                                }
                                else
                                {
                                    moving = false;
                                }

                                vertDir = Direction.up;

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

                                    fallHeight = (promptPosition.Y - fallPoint.Y) / 2;

                                    if (fallHeight > 20)
                                    {
                                        fallPoint = promptPosition;
                                        startPosition = new Vector2(
                                        startPosition.X,
                                        (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                                        angle += (float)Math.PI - (angle * 2);

                                        vertDir = Direction.up;
                                    }
                                    else
                                    {
                                        moving = false;
                                    }
                                    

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

                                    fallHeight = (promptPosition.Y - fallPoint.Y) / 2;

                                    if (fallHeight > 20)
                                    {
                                        fallPoint = promptPosition;
                                        startPosition = new Vector2(
                                        startPosition.X,
                                        (float)(Math.Cos(-angle) * distance) + promptPosition.Y);

                                        angle += (float)Math.PI - (angle * 2);

                                        vertDir = Direction.up;
                                    }
                                    else
                                    {
                                        moving = false;
                                    }


                                    break;
                                }
                            }
                        }
                        break;
                        #endregion
                    }
            }
        }
        protected void setOldSpritePos()
        {
            switch (horDir)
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

            switch (vertDir)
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
        }
        protected void setNewSpritePos()
        {
            switch (horDir)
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

            switch (vertDir)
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
        }

        public override void Update(GameTime gameTime)
        {
            lifeTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (!flashing && lifeTimer > (lifeInterval - 1000))
            {
                flashing = true;
            }
            if (lifeTimer > lifeInterval)
            {
                game.Components.Remove(this);
                this.Dispose();
            }

            if (moving)
            {
                rotation += spinSpeed;

                setOldSpritePos();

                distance += speed * (float)gameTime.ElapsedGameTime.TotalSeconds;
                promptPosition = new Vector2(
                    (float)(Math.Sin(angle) * distance) + startPosition.X,
                    (float)(Math.Cos(angle) * distance) + startPosition.Y);
                setBorders();

                //path.Add(new Vector2(promptPosition.X, promptPosition.Y));


                setNewSpritePos();

                checkBumpHor(gameTime, horDir);
                checkBumpVer(gameTime, vertDir);
            }


            if (level.Player.HitBox.Intersects(promptRec))
            {
                prompt();
            }
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                 DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                 Matrix.CreateScale(levelStage.Scale));


            
            //for (int i = 0; i < path.Count; i++)
            //{
            //    spriteBatch.Draw(dot, path[i] + level.StageOffset, new Rectangle(0, 0, 1, 1), Color.Yellow);
            //}

            //spriteBatch.Draw(dot, new Vector2(promptRec.X, promptRec.Y) + level.StageOffset, promptRec, Color.Green);
            //for (int i = 0; i < 4; i++)
            //{
            //    spriteBatch.Draw(dot, borderLocations[i] + levelStage.StageOffset, borderRecs[i], Color.Red);
            //}

            //spriteBatch.Draw(dot, startPosition + level.StageOffset, new Rectangle(0, 0, 4, 4), Color.Blue);

            if (flashing)
            {
                if (flash)
                {
                    flash = false;
                }
                else
                {
                    flash = true;
                }
            }

            if (!flash)
            {
                spriteBatch.Draw(crystalPic, promptPosition + level.Player.StageOffset, null, crystalColour, rotation
                , new Vector2(crystalPic.Width / 2, crystalPic.Height / 2), size, SpriteEffects.None, 0);
            }
            
            

            spriteBatch.End();
        }
    }
}
