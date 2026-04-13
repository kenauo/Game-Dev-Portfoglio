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

namespace Arcana.Obstacles
{
    enum SwitchType { full, number, reset, inverse, eleDoor, cSwitch, elevator };

    class Switch : ObstacleBase
    {
        //Main info
        private Direction orientation = Direction.down;
        private List<ObstacleBase> obstacles = new List<ObstacleBase>();
        private Rectangle sourceRect = new Rectangle();
        private Vector2 origin = new Vector2();
        private float rotation = 0;
        private SwitchType switchType = SwitchType.full;

        //Button info
        private Texture2D buttonSprite;
        private Rectangle buttonRect = new Rectangle(), buttonSource = new Rectangle();
        private Rectangle[] mainRecs = new Rectangle[5];
        private List<Rectangle[]> charRecs = new List<Rectangle[]>();
        private Vector2 buttonOrigin = new Vector2(), pushDistance = new Vector2();
        private bool pressed = false, stillPressed = false, onStandby = false, openDoor = false, onePress = false;
        private int currentPress = 0, pressNum = 0;

        public Switch(Game game, SpriteBatch spriteBatch, Stage levelStage, int xGrid, int yGrid, Direction orientation, SwitchType switchType, int pressNum, bool onePress)
            : base(game, spriteBatch,levelStage, xGrid, yGrid)
        {
            //Main info
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Switch");
            this.blockHeight = 1;
            this.orientation = orientation;
            this.switchType = switchType;
            this.sourceRect = new Rectangle(0, 0, sprite.Width, sprite.Height);
            this.onePress = onePress;

            //Button info
            this.buttonSprite = game.Content.Load<Texture2D>("Obstacle\\SwitchButton");
            this.buttonSource = new Rectangle(0, 0, buttonSprite.Width, buttonSprite.Height);
            this.pressNum = pressNum;
        }
        public Switch(Game game, SpriteBatch spriteBatch, float scale, int xGrid, int yGrid, Direction orientation, SwitchType switchType, int pressNum, bool onePress)
            : base(game, spriteBatch, xGrid, yGrid, scale)
        {
            //Main info
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Switch");
            this.blockHeight = 1;
            this.orientation = orientation;
            this.switchType = switchType;
            this.sourceRect = new Rectangle(0, 0, sprite.Width, sprite.Height);
            this.onePress = onePress;

            //Button info
            this.buttonSprite = game.Content.Load<Texture2D>("Obstacle\\SwitchButton");
            this.buttonSource = new Rectangle(0, 0, buttonSprite.Width, buttonSprite.Height);
            this.pressNum = pressNum;
        }

        public void setMainBorders(Rectangle[] mainRecs)
        {
            this.mainRecs = mainRecs;
        }
        public void setCharBorder(List<Rectangle[]> charRecs)
        {
            this.charRecs = charRecs;
        }
        public void addObstacle(ObstacleBase obstacle)
        {
            obstacles.Add(obstacle);
        }

        public override void interact()
        {
            switch (SwitchType)
            {
                case SwitchType.number:
                    {
                        for (int i = 0; i < pressNum; i++)
                        {
                            if (i + currentPress < obstacles.Count)
                            {
                                obstacles[i + currentPress].interact();
                            }
                            else
                            {
                                obstacles[i + currentPress - obstacles.Count].interact();
                            }

                        }
                        currentPress++;
                        if (currentPress == obstacles.Count)
                        {
                            currentPress = 0;
                        }
                        break;
                    }
                case SwitchType.full:
                    {
                        for (int i = 0; i < obstacles.Count; i++)
                        {
                            obstacles[i].interact();
                        }
                        break;
                    }
                case SwitchType.inverse:
                    {
                        openDoor = false;
                        for (int i = 0; i < obstacles.Count; i++)
                        {
                            SlideDoor switchDoor = (SlideDoor)obstacles[i];
                            if (switchDoor.Open)
                            {
                                openDoor = true;
                                break;
                            }
                        }
                        if (openDoor)
                        {
                            for (int i = 0; i < obstacles.Count; i++)
                            {
                                obstacles[i].interact();
                            }
                        }
                        else
                        {
                            if (obstacles.Count != 0)
                            {
                                obstacles[0].interact();
                            }
                        }
                        break;
                    }
                case SwitchType.elevator:
                    {
                        obstacles[0].interact();
                        break;
                    }
                case SwitchType.eleDoor:
                    {
                        for (int i = 0; i < obstacles.Count; i++)
                        {
                            Elevator elevator = (Elevator)obstacles[i];
                            elevator.openElevator();
                        }
                        break;
                    }
                case SwitchType.cSwitch:
                    {
                        for (int i = 0; i < obstacles.Count; i++)
                        {
                            Switch switch1 = (Switch)obstacles[i];
                            switch1.reset();
                            for (int a = 0; a < switch1.obstacles.Count; a++)
                            {
                                SlideDoor slideDoor = (SlideDoor)switch1.obstacles[a];
                                if (slideDoor.Open != slideDoor.StartOpen)
                                {
                                    slideDoor.interact();
                                }
                            }
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        public override void reset()
        {
            currentPress = 0;
            pressed = false;
            pushDistance = new Vector2();
            if (switchType ==  SwitchType.reset)
            {
                for (int i = 0; i < obstacles.Count; i++)
                {
                    obstacles[i].reset();
                }
            }
            

            base.reset();
        }
        public override void setBorders()
        {
            borderLocations[(int)borderLoc.up] = new Vector2(SpritePosition.X, SpritePosition.Y + 40 - sprite.Height);
            borderLocations[(int)borderLoc.down] = new Vector2(SpritePosition.X, SpritePosition.Y);
            borderLocations[(int)borderLoc.left] = new Vector2(SpritePosition.X + 40 - sprite.Height, SpritePosition.Y);
            borderLocations[(int)borderLoc.right] = new Vector2(SpritePosition.X, SpritePosition.Y);

            borderRecs[(int)borderLoc.up] = new Rectangle();
            borderRecs[(int)borderLoc.down] = new Rectangle();
            borderRecs[(int)borderLoc.left] = new Rectangle();
            borderRecs[(int)borderLoc.right] = new Rectangle();

            switch (orientation)
            {
                case Direction.up:
                    {
                        this.origin = new Vector2(40, sprite.Height);
                        rotation = (float)Math.PI;
                        borderRecs[(int)borderLoc.down] = new Rectangle((int)borderLocations[(int)borderLoc.down].X, (int)borderLocations[(int)borderLoc.down].Y, SpriteRec.Width, SpriteRec.Height);


                        this.buttonOrigin = new Vector2(buttonSprite.Width, buttonSprite.Height);
                        buttonRect = new Rectangle((int)borderLocations[(int)borderLoc.down].X + ((sprite.Width - buttonSprite.Width)/2),
                            (int)borderLocations[(int)borderLoc.down].Y + sprite.Height,
                            buttonSprite.Width, buttonSprite.Height);
                        break;
                    }
                case Direction.down:
                    {
                        this.origin = new Vector2(0, -40 + sprite.Height);
                        borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X, (int)borderLocations[(int)borderLoc.up].Y, SpriteRec.Width, SpriteRec.Height);

                        buttonRect = new Rectangle((int)borderLocations[(int)borderLoc.up].X + ((sprite.Width - buttonSprite.Width)/2), 
                            (int)borderLocations[(int)borderLoc.up].Y - buttonSprite.Height, 
                            buttonSprite.Width, buttonSprite.Height);
                        break;
                    }
                case Direction.left:
                    {
                        this.origin = new Vector2(0, sprite.Height);
                        rotation = (float)Math.PI/2;
                        borderRecs[(int)borderLoc.right] = new Rectangle((int)borderLocations[(int)borderLoc.right].X, (int)borderLocations[(int)borderLoc.right].Y, SpriteRec.Height, SpriteRec.Width);

                        this.buttonOrigin = new Vector2(0, buttonSprite.Height);
                        buttonRect = new Rectangle((int)borderLocations[(int)borderLoc.right].X + sprite.Height,
                            (int)borderLocations[(int)borderLoc.right].Y  + ((sprite.Width - buttonSprite.Width)/2),
                            buttonSprite.Height, buttonSprite.Width);
                        break;
                    }
                case Direction.right:
                    {
                        this.origin = new Vector2(sprite.Width, -sprite.Width + sprite.Height);
                        rotation = (float)Math.PI / -2;
                        borderRecs[(int)borderLoc.left] = new Rectangle((int)borderLocations[(int)borderLoc.left].X, (int)borderLocations[(int)borderLoc.left].Y, SpriteRec.Height, SpriteRec.Width);

                        this.buttonOrigin = new Vector2(buttonSprite.Width, 0);
                        buttonRect = new Rectangle((int)borderLocations[(int)borderLoc.left].X - buttonSprite.Height, 
                            (int)borderLocations[(int)borderLoc.left].Y + ((sprite.Width - buttonSprite.Width)/2), 
                            buttonSprite.Height, buttonSprite.Width);
                        break;
                    }
                default:
                    break;
            }
        }

        public override void Update(GameTime gameTime)
        {
            bool stillStandBy = false;
            for (int i = 0; i < obstacles.Count; i++)
            {
                if (obstacles[i].StandBy)
                {
                    stillStandBy = true;
                    onStandby = true;
                    break;
                }
            }
            if (!stillStandBy)
            {
                onStandby = false;
            }


            if (!onePress)
            {
                pressed = false;
                pushDistance = new Vector2();
            }

            if (!pressed)
            {
                switch (orientation)
                {
                    case Direction.up:
                        {
                            for (int i = 0; i < charRecs.Count; i++)
                            {
                                if (charRecs[i][(int)borderLoc.up].Intersects(buttonRect))
                                {
                                    pushDistance.Y -= buttonSprite.Height;
                                    pressed = true;
                                }
                            }
                            if (mainRecs[(int)borderLoc.up].Intersects(buttonRect))
                            {
                                pushDistance.Y -= buttonSprite.Height;
                                pressed = true;
                            }
                            break;
                        }
                    case Direction.down:
                        {
                            for (int i = 0; i < charRecs.Count; i++)
                            {
                                if (charRecs[i][(int)borderLoc.down].Intersects(buttonRect))
                                {
                                    pushDistance.Y += buttonSprite.Height;
                                    pressed = true;
                                }
                            }
                            if (mainRecs[(int)borderLoc.down].Intersects(buttonRect))
                            {
                                pushDistance.Y += buttonSprite.Height;
                                pressed = true;
                            }
                            break;
                        }
                    case Direction.left:
                        {
                            for (int i = 0; i < charRecs.Count; i++)
                            {
                                if (charRecs[i][(int)borderLoc.left].Intersects(buttonRect))
                                {
                                    pushDistance.X -= buttonSprite.Height;
                                    pressed = true;
                                }
                            }
                            if (mainRecs[(int)borderLoc.left].Intersects(buttonRect))
                            {
                                pushDistance.X -= buttonSprite.Height;
                                pressed = true;
                            }
                            break;
                        }
                    case Direction.right:
                        {
                            for (int i = 0; i < charRecs.Count; i++)
                            {
                                if (charRecs[i][(int)borderLoc.right].Intersects(buttonRect))
                                {
                                    pushDistance.X += buttonSprite.Height;
                                    pressed = true;
                                }
                            }
                            if (mainRecs[(int)borderLoc.right].Intersects(buttonRect))
                            {
                                pushDistance.X += buttonSprite.Height;
                                pressed = true;
                            }
                            break;
                        }
                    default:
                        break;
                }
            }

            if (pressed && !stillPressed && !onStandby)
            {
                stillPressed = true;
                onStandby = true;
                if (switchType == SwitchType.reset)
                {
                    reset();
                }
                else
                {
                    interact();
                }
            }
            if (pressed && onStandby)
            {
                stillPressed = true;
            }
            if (!pressed)
            {
                stillPressed = false;
            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);


            //for (int i = 0; i < 4; i++)
            //{
            //    spriteBatch.Draw(dot, stageOffset + new Vector2(borderRecs[i].X, borderRecs[i].Y), borderRecs[i], Color.Red);
            //}
            spriteBatch.Draw(buttonSprite, new Vector2(buttonRect.X, buttonRect.Y) + stageOffset + pushDistance,
                buttonSource, Color.White, rotation, buttonOrigin, 1, SpriteEffects.None, 0);
            spriteBatch.Draw(sprite, SpritePosition + stageOffset, sourceRect, Color.White, rotation, origin, 1, SpriteEffects.None, 0);
            

            //spriteBatch.Draw(dot, new Vector2(buttonRect.X, buttonRect.Y) + stageOffset, buttonRect,Color.White);

            if (showBorder)
            {
                spriteBatch.Draw(dot, SpritePosition + stageOffset, new Rectangle((int)borderLocations[(int)borderLoc.up].X, (int)borderLocations[(int)borderLoc.up].Y, SpriteRec.Width, 1), borderColor);
                spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2(0, 40), new Rectangle((int)borderLocations[(int)borderLoc.down].X, (int)borderLocations[(int)borderLoc.down].Y, SpriteRec.Width, 1), borderColor);
                spriteBatch.Draw(dot, SpritePosition + stageOffset, new Rectangle((int)borderLocations[(int)borderLoc.left].X, (int)borderLocations[(int)borderLoc.left].Y, 1, 40), borderColor);
                spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2(40, 0), new Rectangle((int)borderLocations[(int)borderLoc.right].X, (int)borderLocations[(int)borderLoc.right].Y, 1, 40), borderColor);
                showBorder = false;
                borderColor = Color.Yellow;
            }

            spriteBatch.End();
        }

        public bool OnePress
        {
            get { return onePress; }
            set { onePress = value; }
        }
        public List<ObstacleBase> Obstacles
        {
            get { return obstacles; }
            set { obstacles = value; }
        }
        public Direction Orientation
        {
            get { return orientation; }
            set { orientation = value; }
        }
        public SwitchType SwitchType
        {
            get { return switchType; }
            set { switchType = value; }
        }
        public int PressNum
        {
            get { return pressNum; }
            set { pressNum = value; }
        }
    }
}
