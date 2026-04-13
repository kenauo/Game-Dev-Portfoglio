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
    class Elevator : ObstacleBase
    {
        private LevelBase level;
        private Vector2 size = new Vector2();
        private Rectangle sourceRect = new Rectangle(0, 40, 40, 40),
            centerRect = new Rectangle(40, 40, 40, 40),
            mainRect = new Rectangle();
        private ObstacleBase[] parts = new ObstacleBase[4];
        private bool start = false, move = false, moveUp = false, reverse = false;
        private int speed = 5, progress = 0, currentState = 0;
        private int[] stops;
        private SpriteEffects flip = SpriteEffects.None;

        private bool open;
        private bool flipBase;

        public Elevator(Game game, SpriteBatch spriteBatch,Stage levelStage, Vector2 grid,
            Vector2 size, LevelBase level, bool open, int[] stops, bool flip)
            : base(game, spriteBatch, levelStage, (int)grid.X, (int)grid.Y)
        {
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
            this.size = size;
            this.blockHeight = (int) size.Y;
            this.level = level;
            this.open = open;
            this.flipBase = flip;

            Platform elevatorTop = new Platform(game, spriteBatch, levelStage, level, (int)grid.X, (int) grid.Y,
                (int) size.X,PlatformType.elevatorCieling,0,Direction.down, flip);

            Platform elevatorBottom = new Platform(game, spriteBatch, levelStage, level, (int)grid.X, (int)(grid.Y - size.Y + 1),
                (int)size.X, PlatformType.elevatorFloor, 0, Direction.down, flip);
            SlideDoor elevatorDoor = new SlideDoor(game, spriteBatch, levelStage, (int)(grid.X + size.X - 1), (int)grid.Y - 1,
                (int) size.Y - 2,false,true,open,Color.White,true);
            Switch elevatorSwitch = new Switch(game, spriteBatch, levelStage, (int)grid.X + 1, (int)(grid.Y - size.Y + 3),
               Direction.left, SwitchType.elevator, 0, false);
            if (flip)
            {
                this.flip = SpriteEffects.FlipHorizontally;
                elevatorDoor = new SlideDoor(game, spriteBatch, levelStage, (int)grid.X, (int)grid.Y - 1,
                (int)size.Y - 2, false, true, open, Color.White, true);
                elevatorDoor.Flip = this.flip;
                elevatorSwitch = new Switch(game, spriteBatch, levelStage, (int)(grid.X + size.X - 2), (int)(grid.Y - size.Y + 3),
               Direction.right, SwitchType.elevator, 0, false);
            }
           
            elevatorSwitch.addObstacle(this);

            parts[0] = elevatorTop;
            parts[1] = elevatorBottom;
            parts[2] = elevatorDoor;
            parts[3] = elevatorSwitch;

            for (int i = 0; i < parts.Length; i++)
            {
                level.Obstacles.Add(parts[i]);
            }

            this.stops = stops;
        }
        public Elevator(Game game, SpriteBatch spriteBatch, float scale, Vector2 grid, 
            Vector2 size, LevelBase level, bool open, int[] stops, bool flip)
            : base(game, spriteBatch, (int)grid.X, (int)grid.Y, scale)
        {
            this.sprite = game.Content.Load<Texture2D>("Obstacle\\Elevator");
            this.size = size;
            this.blockHeight = (int)size.Y;
            this.level = level;
            this.open = open;
            this.flipBase = flip;

            Platform elevatorTop = new Platform(game, spriteBatch, scale, (int)grid.X, (int)grid.Y,
                (int)size.X, PlatformType.elevatorCieling, 0,Direction.down, flip);

            Platform elevatorBottom = new Platform(game, spriteBatch, scale, (int)grid.X, (int)(grid.Y - size.Y + 1),
                (int)size.X, PlatformType.elevatorFloor, 0, Direction.down, flip);
            SlideDoor elevatorDoor = new SlideDoor(game, spriteBatch, scale, (int)(grid.X + size.X - 1), (int)grid.Y - 1,
                (int)size.Y - 2, false, true, open, Color.White, true);
            Switch elevatorSwitch = new Switch(game, spriteBatch, scale, (int)grid.X + 1, (int)(grid.Y - size.Y + 3),
               Direction.left, SwitchType.elevator, 0, false);
            if (flip)
            {
                this.flip = SpriteEffects.FlipHorizontally;
                elevatorDoor = new SlideDoor(game, spriteBatch, scale, (int)grid.X, (int)grid.Y - 1,
                (int)size.Y - 2, false, true, open, Color.White, true);
                elevatorDoor.Flip = this.flip;
                elevatorSwitch = new Switch(game, spriteBatch, scale, (int)(grid.X + size.X - 2), (int)(grid.Y - size.Y + 3),
               Direction.right, SwitchType.elevator, 0, false);
            }

            elevatorSwitch.addObstacle(this);

            parts[0] = elevatorTop;
            parts[1] = elevatorBottom;
            parts[2] = elevatorDoor;
            parts[3] = elevatorSwitch;

            for (int i = 0; i < parts.Length; i++)
            {
                game.Components.Add(parts[i]);
            }

            this.stops = stops;
        }

        public override void interact()
        {
            if (stops != null && stops.Length > 1)
            {

                if (!parts[3].StandBy)
                {
                    if (!reverse)
                    {
                        if (stops[currentState + 1] > stops[currentState])
                        {
                            moveUp = true;
                        }
                        else
                        {
                            moveUp = false;
                        }
                    }
                    else
                    {
                        if (stops[currentState - 1] > stops[currentState])
                        {
                            moveUp = true;
                        }
                        else
                        {
                            moveUp = false;
                        }
                    }

                    parts[2].interact();
                    start = true;
                }

                parts[3].StandBy = true;

            }
        }
        public override void reset()
        {
            this.set = false;
            Initialize();
            currentState = 0;
            reverse = false;
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i].Set = false;
                parts[i].Initialize();
            }
        }
        public override void setBorders()
        {
            borderLocations[(int)borderLoc.up] = new Vector2(SpritePosition.X, SpritePosition.Y + 40);
            borderLocations[(int)borderLoc.down] = new Vector2(SpritePosition.X, SpritePosition.Y + SpriteRec.Height - 1 + 40);
            borderLocations[(int)borderLoc.left] = new Vector2(SpritePosition.X, SpritePosition.Y + 1 + 40);
            borderLocations[(int)borderLoc.right] = new Vector2(SpritePosition.X + SpriteRec.Width - 1, SpritePosition.Y + 1 + 40);

            if (tangible)
            {
                borderRecs[(int)borderLoc.up] = new Rectangle((int)borderLocations[(int)borderLoc.up].X, 
                    (int)borderLocations[(int)borderLoc.up].Y,
                    SpriteRec.Width, 1);
                borderRecs[(int)borderLoc.down] = new Rectangle((int)borderLocations[(int)borderLoc.down].X, 
                    (int)borderLocations[(int)borderLoc.down].Y,
                    SpriteRec.Width, 1);
                borderRecs[(int)borderLoc.left] = new Rectangle((int)borderLocations[(int)borderLoc.left].X,
                    (int)borderLocations[(int)borderLoc.left].Y,
                    1, SpriteRec.Height - 2);
                borderRecs[(int)borderLoc.right] = new Rectangle((int)borderLocations[(int)borderLoc.right].X, 
                    (int)borderLocations[(int)borderLoc.right].Y, 
                    1, SpriteRec.Height - 2);
            }
            else
            {
                borderRecs[(int)borderLoc.up] = new Rectangle();
                borderRecs[(int)borderLoc.down] = new Rectangle();
                borderRecs[(int)borderLoc.left] = new Rectangle();
                borderRecs[(int)borderLoc.right] = new Rectangle();
            }

            mainRect = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y, (int)size.X * 40, (int)size.Y * 40);
            if (flip == SpriteEffects.FlipHorizontally)
            {
                mainRect = new Rectangle((int)SpritePosition.X - (int)(size.X - 1) * 40, (int)SpritePosition.Y, (int)size.X * 40, (int)size.Y * 40);
            }
        }
        public void openElevator()
        {
            parts[2].interact();
        }

        public override void Initialize()
        {
            if (!Set)
            {
                setObstaclePosition(XGrid, YGrid);
                if (flip == SpriteEffects.FlipHorizontally)
                {
                    setObstaclePosition(XGrid + (int)(size.X - 1), YGrid);
                }
                SpriteRec = new Rectangle((int)SpritePosition.X, (int)SpritePosition.Y + 40, 40, ((int)size.Y - 2) * 40);
                setBorders();

                Set = true;
            }
        }
        public override void Update(GameTime gameTime)
        {
            if (start)
            {
                if (parts[2].StandBy == false)
                {
                    move = true;
                    start = false;
                }
            }

            if (move)
            {
                if (moveUp)
                {
                    for (int i = 0; i < parts.Length; i++)
                    {
                        parts[i].movePlatform(new Vector2(0, -speed));
                    }
                    this.movePlatform(new Vector2(0, -speed));
                    if (level.Player.HitBox.Intersects(mainRect))
                    {
                        level.Player.moveSprite(new Vector2(0, -speed));
                    }
                    for (int i = 0; i < level.Characters.Count; i++)
                    {
                        if (level.Characters[i].HitBox.Intersects(mainRect))
                        {
                            level.Characters[i].moveSprite(new Vector2(0, -speed));
                        }
                    }
                    progress += speed;
                }
                else
                {
                    for (int i = 0; i < parts.Length; i++)
                    {
                        parts[i].movePlatform(new Vector2(0, speed));
                    }
                    this.movePlatform(new Vector2(0, speed));
                    if (level.Player.HitBox.Intersects(mainRect))
                    {
                        level.Player.moveSprite(new Vector2(0, speed));
                    }
                    for (int i = 0; i < level.Characters.Count; i++)
                    {
                        if (level.Characters[i].HitBox.Intersects(mainRect))
                        {
                            level.Characters[i].moveSprite(new Vector2(0, speed));
                        }
                    }
                    progress += speed;
                }


                if (!reverse)
                {
                    if (progress == Math.Abs((stops[currentState + 1] - stops[currentState]) * 40))
                    {
                        move = false;
                        parts[2].interact();
                        currentState++;
                        if (currentState == stops.Length - 1)
                        {
                            reverse = true;
                        }
                        progress = 0;
                    }
                }
                else
                {
                    if (progress == Math.Abs((stops[currentState] - stops[currentState - 1]) * 40))
                    {
                        move = false;
                        parts[2].interact();
                        currentState--;
                        if (currentState == 0)
                        {
                            reverse = false;
                        }
                        progress = 0;
                    }
                }

            }
            else
            {
                if (parts[2].StandBy == false)
                {
                    parts[3].StandBy = false;
                }
            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);

            for (int i = 0; i < ((int) size.Y - 2); i++)
            {
                spriteBatch.Draw(sprite, SpritePosition + stageOffset + new Vector2(0,(i + 1) * 40), sourceRect, Color.White,0,new Vector2(0,0),1,flip,0);
            }
            //spriteBatch.Draw(dot, new Vector2(SpriteRec.X, SpriteRec.Y) + stageOffset,SpriteRec, Color.White);

            if (showBorder)
            {
                if (flip == SpriteEffects.None)
                {
                    spriteBatch.Draw(dot, SpritePosition + stageOffset, new Rectangle(0, 0, (int)(size.X * 40), 1), borderColor);
                    spriteBatch.Draw(dot, SpritePosition + stageOffset, new Rectangle(0, 0, 1, (int)(size.Y * 40)), borderColor);
                    spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2(0, (int)(size.Y * 40)), new Rectangle(0, 0, (int)(size.X * 40), 1), borderColor);
                    spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2((int)(size.X * 40), 0), new Rectangle(0, 0, 1, (int)(size.Y * 40)), borderColor);
                }
                else
                {
                    spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2((int)((size.X - 1) * -40), 0), new Rectangle(0, 0, (int)(size.X * 40), 1), borderColor);
                    spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2((int)((size.X - 1) * -40), 0), new Rectangle(0, 0, 1, (int)(size.Y * 40)), borderColor);
                    spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2((int)((size.X - 1) * -40), (int)(size.Y * 40)), new Rectangle(0, 0, (int)(size.X * 40), 1), borderColor);
                    spriteBatch.Draw(dot, SpritePosition + stageOffset + new Vector2(40, 0), new Rectangle(0, 0, 1, (int)(size.Y * 40)), borderColor);
                }
                
                showBorder = false;
            }

            spriteBatch.End();
        }
        protected override void Dispose(bool disposing)
        {
            currentState = 0;

            for (int i = 0; i < 4; i++)
            {
                if (game.Components != null)
                {
                    game.Components.Remove(parts[i]);
                }
            }
            base.Dispose(disposing);
        }
        protected override void OnVisibleChanged(object sender, EventArgs args)
        {
            base.OnVisibleChanged(sender, args);
            for (int i = 0; i < 4; i++)
            {
                parts[i].Visible = this.Visible;
            }
        }

        public Vector2 Size
        {
            get { return size; }
            set { size = value; }
        }
        public bool Open
        {
            get { return open; }
            set { open = value; }
        }
        public bool FlipBase
        {
            get { return flipBase; }
            set { flipBase = value; }
        }
        public int[] Stops
        {
            get { return stops; }
            set { stops = value; }
        }
    }
}
