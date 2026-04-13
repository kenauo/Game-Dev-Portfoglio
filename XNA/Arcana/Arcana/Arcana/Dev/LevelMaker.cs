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
using Arcana.Obstacles;
using Arcana.Prompts;
using Arcana.Interface;
using System.IO;
using System.Xml.Serialization;
using System.Xml;
using System.Windows.Forms;


namespace Arcana.Dev
{
    enum Mode { View, Build }
    enum Menu { Main, Tile, BorderTile, Background, Decoration, Interactable, Obstacle, Enemies, Selection }
    enum ClickMode { Fixed, Drag };
    enum SelectMode { Single, Multi };

    class LevelMaker : LevelBase
    {
        private int currentScroll = 0, oldScroll = 0, currentScroll2 = 0, oldScroll2 = 0;
        private MouseState mouseState, oldMouseState;
        private Vector2 clickIndex = new Vector2(), clickPos = new Vector2(), currentPos = new Vector2();
        private Mode mode = Mode.View;
        private bool clicked = false, enemyActive = false, help = false, showStats = false, hudLoaded = false, set = false;

        //sidebar
        private Rectangle sideRec = new Rectangle(600,0,200,800),
            backRec = new Rectangle(700,20,80,30),
            scrollBarRec = new Rectangle(760,70,20,510),
            scrollRec = new Rectangle(762,72,16,30);
        private Rectangle[] menuRecs = new Rectangle[7], backRecs;
        private bool sideActive = false, scrollActive = false;
        private Menu currentMenu = Menu.Main, activeMenu = Menu.Main, previousMenu = Menu.Main;
        private Menu[] Options = { Menu.Tile, Menu.BorderTile, Menu.Background, Menu.Decoration, Menu.Interactable, Menu.Obstacle, Menu.Enemies };
        private Vector2 endMove = new Vector2();
        private Vector2[] scrollMove,scrollMove2;
        private int[] optionNum = { 0, 0, 0, 0, 0, 0, 0 };
        private float textScale = 0.65f;

        //Selection
        private Rectangle selectRec;
        private List<Vector2> clickVectors = new List<Vector2>();
        private Vector2 selectedSize, startClick, deleteStart, deleteSize;
        private bool selected, leftClicked = false, rightClicked = false, clickLock = false;
        private ClickMode clickMode = ClickMode.Fixed;
        private int selectedIndex = -1;
        private Color highlightColor = Color.Red;

        //subMenu
        private ObstacleBase obstacleShow;
        private EnemyBase enemyShow;
        private Stage stageShow;
        private Vector2 aimLocShow = new Vector2();
        private List<Rectangle> selectionUp = new List<Rectangle>();
        private List<Rectangle> selectionDown = new List<Rectangle>();
        private List<Rectangle> selectionBool = new List<Rectangle>();
        private List<bool> selectionBoolValue = new List<bool>();
        private List<Rectangle> selectionButton = new List<Rectangle>();
        private List<bool> selectionButtonValue = new List<bool>();
        private int[] types;
        private bool scrollClicked;

        //subScroll
        private Rectangle[] subBackRecs;
        private String[] subLables;
        private Vector2 subEndMove = new Vector2();
        private Vector2[] subScrollMove;
        private Rectangle subScrollBarRec = new Rectangle(760, 510, 20, 70),
           subScrollRec = new Rectangle(762, 512, 16, 20);
        private int subSelectedIndex = -1;
        private List<int> actualIndex = new List<int>();
        private bool scrollClicked2 = false, clicked2 = false;

        //subScroll2
        private Rectangle[] subBackRecs2;
        private String[] subLables2;
        private Vector2 subEndMove2 = new Vector2();
        private Vector2[] subScrollMove2;
        private Rectangle subScrollBarRec2 = new Rectangle(760, 510, 20, 70),
           subScrollRec2 = new Rectangle(762, 512, 16, 20);
        private int subSelectedIndex2 = -1;
        private List<int> actualIndex2 = new List<int>();
        private SelectMode selectMode = SelectMode.Single;
        private bool[] selectedObstacles;

        //Temp
        private Rectangle[] tempRecs;
        private Texture2D[] tempSheet;
        private float[] tempScale;
        private float[] tempHeightScale;

        //Tile
        private Rectangle[] tileRecs;
        private Texture2D tileSheet;
        private String[] tileString;

        //BorderTile
        private Rectangle[][] borderTileRecs;
        private Texture2D borderTileSheet;
        private String[] borderTileString;

        //BG
        private Rectangle[] bgRecs;
        private Texture2D bgSheet;
        private String[] bgString;

        //Decoration
        private Rectangle[] decorationRecs;
        private Texture2D[] decorationSheet;
        private float[] decorationScale;
        private float[] decorationHeightScale;
        private String[] decorationString =
        {
            "Chandelier",
            "Torch",
            "Window"
        };

        //Interactable
        private Rectangle[] interactableRecs;
        private Texture2D[] interactableSheet;
        private float[] interactableScale;
        private float[] interactableHeightScale;
        private String[] interactableString =
        {
            "Door"
        };

        //Obstacle
        private Rectangle[] obstacleRecs;
        private Texture2D[] obstacleSheet;
        private float[] obstacleScale;
        private float[] obstacleHeightScale;
        private String[] obstacleString =
        {
            "Elevator",
            "Light",
            "Platform",
            "SlideDoor",
            "Switch",
            "Shelf",
            "DBlock",
            "IceBlock",
            "Ladder"
        };
        private bool elevatorStop = false;

        //Enemy
        private Rectangle[] enemyRecs;
        private Texture2D[] enemySheet;
        private float[] enemyScale;
        private float[] enemyHeightScale;
        private String[] enemyString =
        {
            "Knife",
            "Bat"
        };
        private bool defaultSelection = false;

        public LevelMaker(Game game, SpriteBatch spriteBatch)
            : base(game,spriteBatch,0,0)
        {
            loadhud = false;
            game.IsMouseVisible = true;

            Initialize();
        }

        #region base methods
        protected override void controls(GameTime gameTime)
        {
            base.controls(gameTime);

            clickIndex.X = (float)Math.Floor((mouseState.X - player.StageOffset.X) / 40);
            clickIndex.Y = (float)Math.Floor((mouseState.Y - player.StageOffset.Y - 40) / -40);

            if (System.Windows.Forms.Form.ActiveForm ==
               (System.Windows.Forms.Control.FromHandle(game.Window.Handle) as System.Windows.Forms.Form))
            {
                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.R))
                {
                    if (mode == Mode.View && levelStage.Scale == 1)
                    {
                        mode = Mode.Build;
                        sideActive = true;
                    }
                    else
                    {
                        mode = Mode.View;
                        sideActive = false;
                    }
                }
                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.Q))
                {
                    levelStage.Scale = 1;
                }
                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.E))
                {
                    if (mode == Mode.Build && !sideActive)
                    {
                        sideActive = true;
                    }
                    else
                    {
                        sideActive = false;
                    }
                }

                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.T))
                {
                    if (enemyActive)
                    {
                        enemyActive = false;
                        for (int i = 0; i < enemies.Count; i++)
                        {
                            enemies[i].setAllowControls(false);
                            enemies[i].reset();
                        }
                    }
                    else
                    {
                        enemyActive = true;
                        for (int i = 0; i < enemies.Count; i++)
                        {
                            enemies[i].setAllowControls(true);
                        }
                    }
                }

                if (CheckKey(Microsoft.Xna.Framework.Input.Keys.LeftControl) ||
                    CheckKey(Microsoft.Xna.Framework.Input.Keys.RightControl))
                {
                    if (CheckTap(Microsoft.Xna.Framework.Input.Keys.S))
                    {
                        Save();
                    }
                    if (CheckTap(Microsoft.Xna.Framework.Input.Keys.D))
                    {
                        this.Dispose();

                        interactables.Clear();
                        Obstacles.Clear();
                        enemies.Clear();

                        Load();
                        refreshWorkspace();
                    }
                    if (CheckTap(Microsoft.Xna.Framework.Input.Keys.C))
                    {
                        Compile();
                    }
                }

                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.D1))
                {
                    if (player.Flying)
                    {
                        player.Flying = false;
                        player.Phase = false;
                    }
                    else
                    {
                        player.Flying = true;
                        player.Phase = true;
                    }
                }
                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.D2))
                {
                    if (player.cameraFollow)
                    {
                        player.cameraFollow = false;
                    }
                    else
                    {
                        player.cameraFollow = true;
                    }
                }
                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.F1)
                    || CheckTap(Microsoft.Xna.Framework.Input.Keys.H))
                {
                    if (help)
                    {
                        help = false;
                    }
                    else
                    {
                        help = true;
                    }
                }
                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.F2)
                    || CheckTap(Microsoft.Xna.Framework.Input.Keys.O))
                {
                    if (showStats)
                    {
                        showStats = false;
                    }
                    else
                    {
                        showStats = true;
                    }
                }

                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.PageUp))
                {
                    levelStage.Scale += 0.2f;
                }
                else if (CheckTap(Microsoft.Xna.Framework.Input.Keys.PageDown) &&
                    levelStage.Scale > 0.3f)
                {
                    levelStage.Scale -= 0.2f;
                }

                if (CheckTap(Microsoft.Xna.Framework.Input.Keys.L))
                {
                    if (!loadhud)
                    {
                        loadhud = true;
                        loadHud();
                        hudLoaded = true;
                    }
                    else
                    {
                        loadhud = false;
                        game.Components.Remove(hud);
                        hud = null;
                        hudLoaded = false;
                    }
                }

                #region NoneKey
                if (sideActive)
                {
                    if (obstacleShow != null)
                    {
                        if (obstacleShow.GetType() != typeof(DBlock))
                        {
                            obstacleShow.Visible = true;
                        }
                    }
                    if (enemyShow != null)
                    {
                        enemyShow.Visible = true;
                        stageShow.Visible = true;
                    }
                }
                else
                {
                    if (obstacleShow != null)
                    {
                        obstacleShow.Visible = false;
                    }
                    if (enemyShow != null)
                    {
                        enemyShow.Visible = false;
                        stageShow.Visible = false;
                    }
                }


                mouseState = Mouse.GetState();

                if (mode == Mode.Build)
                {
                    if (CheckKey(Microsoft.Xna.Framework.Input.Keys.W))
                    {
                        player.StageOffset += new Vector2(0, +300 * 2) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (CheckKey(Microsoft.Xna.Framework.Input.Keys.S))
                    {
                        player.StageOffset += new Vector2(0, -300 * 2) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (CheckKey(Microsoft.Xna.Framework.Input.Keys.A))
                    {
                        player.StageOffset += new Vector2(+300 * 2, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }
                    if (CheckKey(Microsoft.Xna.Framework.Input.Keys.D))
                    {
                        player.StageOffset += new Vector2(-300 * 2, 0) * (float)gameTime.ElapsedGameTime.TotalSeconds;
                    }


                    if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed
                    && oldMouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                    {
                        if (sideActive && mouseState.X > 600)
                        {
                            menuSelect();
                        }
                    }

                    if (sideActive)
                    {
                        if (selected && mouseState.X < 600)
                        {
                            clickHighlight();
                        }
                        if (currentMenu != Menu.Main && mouseState.X < 600)
                        {
                            deleteHighlight();
                        }
                    }
                    else
                    {
                        if (selected)
                        {
                            clickHighlight();
                        }
                        if (currentMenu != Menu.Main)
                        {
                            deleteHighlight();
                        }
                    }

                    if (clickLock)
                    {
                        if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released &&
                            mouseState.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                        {
                            clickLock = false;
                            leftClicked = false;
                            rightClicked = false;
                        }

                    }

                    if (sideActive && scrollActive && currentMenu != Menu.Main && currentMenu != Menu.Selection)
                    {
                        scroll();
                    }
                }
                else
                {
                    currentScroll = Mouse.GetState().ScrollWheelValue;
                    if (currentScroll > oldScroll)
                    {
                        levelStage.Scale += 0.2f;
                    }
                    else if (currentScroll < oldScroll &&
                        levelStage.Scale > 0.3f)
                    {
                        levelStage.Scale -= 0.2f;
                    }
                    oldScroll = currentScroll;

                    if (!clicked && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                    {
                        clickPos.X = mouseState.X;
                        clickPos.Y = mouseState.Y;
                        clicked = true;
                    }

                    if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                    {
                        clicked = false;
                    }

                    if (clicked)
                    {
                        currentPos.X = mouseState.X;
                        currentPos.Y = mouseState.Y;

                        player.StageOffset += (currentPos - clickPos) / levelStage.Scale;

                        clickPos = currentPos;
                    }
                }

                oldMouseState = mouseState;
                #endregion
            }
        }
        public override void Draw(GameTime gameTime)
        {
            base.Draw(gameTime);
            spriteBatch.Begin();

            string enemyStatus = "Active";
            if (!enemyActive)
            {
                enemyStatus = "Inactive";
            }

            spriteBatch.DrawString(baseFont, "Mode: " + mode.ToString(), new Vector2(0, 0), Color.White);
            spriteBatch.DrawString(baseFont, "Enemies: " + enemyStatus, new Vector2(0, 20), Color.White);
            if (mode == Mode.Build)
            {
                spriteBatch.DrawString(baseFont, "X: " + clickIndex.X.ToString()
                , new Vector2(0, 40), Color.White, 0, new Vector2(), 0.8f, SpriteEffects.None, 0);
                spriteBatch.DrawString(baseFont, "Y: " + clickIndex.Y.ToString()
                    , new Vector2(40, 40), Color.White, 0, new Vector2(), 0.8f, SpriteEffects.None, 0);

                if (sideActive)
                {
                    if (mouseState.X < 600)
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            spriteBatch.Draw(dot, new Rectangle(
                            (int)((clickVectors[i].X * 40) + player.StageOffset.X),
                            (int)((clickVectors[i].Y * -40) + player.StageOffset.Y)
                            , 40, 40), highlightColor);
                        }
                    }
                    drawSideBar();
                }
                else
                {
                    for (int i = 0; i < clickVectors.Count; i++)
                    {
                        spriteBatch.Draw(dot, new Rectangle(
                        (int)((clickVectors[i].X * 40) + player.StageOffset.X),
                        (int)((clickVectors[i].Y * -40) + player.StageOffset.Y)
                        , 40, 40), highlightColor);
                    }
                }
            }
            else
            {
                spriteBatch.DrawString(baseFont, "Scale: " + levelStage.Scale.ToString()
                , new Vector2(0, 40), Color.White, 0, new Vector2(), 0.8f, SpriteEffects.None, 0);
            }

            if (help)
            {
                drawHelp();
            }
            if (showStats)
            {
                drawStats();
            }

            spriteBatch.End();
        }
        public override void Initialize()
        {
            base.Initialize();

            if (!set)
            {
                player.Flying = true;
                player.Phase = true;
                player.cameraFollow = false;
                set = true;
            }

            for (int i = 0; i < menuRecs.Length; i++)
            {
                menuRecs[i] = new Rectangle(620, (10 + (i * ((int)((100 / (menuRecs.Length - 1) + (480 / menuRecs.Length)))))),
                    160,(int) (480/menuRecs.Length));
            }

            //Tile
            tileSheet = game.Content.Load<Texture2D>("Level\\Tile");
            optionNum[0] = tileSheet.Width / 40;
            tileRecs = new Rectangle[optionNum[0]];
            tileString = new String[optionNum[0]];
            for (int i = 0; i < tileRecs.Length; i++)
            {
                tileRecs[i] = new Rectangle(i * 40, 0, 40, 40);
                tileString[i] = "Tile " + (i + 1).ToString();
            }

            //BorderTile
            borderTileSheet = game.Content.Load<Texture2D>("Level\\BorderTile");
            optionNum[1] = borderTileSheet.Width / 100;
            borderTileRecs = new Rectangle[optionNum[1]][];
            borderTileString = new String[optionNum[1]];
            for (int i = 0; i < borderTileRecs.Length; i++)
            {
                borderTileRecs[i] = new Rectangle[]
                    {new Rectangle(i * 100, 0, 20, 20),
                    new Rectangle((i * 100) + 60, 0, 20, 20),
                    new Rectangle(i * 100, 60, 20, 20),
                    new Rectangle((i * 100) + 60, 60, 20, 20)};
                borderTileString[i] = "Tile " + (i + 1).ToString();
            }

            //BG
            bgSheet = game.Content.Load<Texture2D>("Level\\BGTile");
            optionNum[2] = bgSheet.Width / 40;
            bgRecs = new Rectangle[optionNum[2]];
            bgString = new String[optionNum[2]];
            for (int i = 0; i < bgRecs.Length; i++)
            {
                bgRecs[i] = new Rectangle(i * 40, 0, 40, 40);
                bgString[i] = "BG " + (i + 1).ToString();
            }

            //Decoration
            InitializeCommon(3, "Decoration", decorationString);
            decorationRecs = tempRecs;
            decorationSheet = tempSheet;
            decorationScale = tempScale;
            decorationHeightScale = tempHeightScale;

            //Interactable
            InitializeCommon(4, "Interactable", interactableString);
            interactableRecs = tempRecs;
            interactableSheet = tempSheet;
            interactableScale = tempScale;
            interactableHeightScale = tempHeightScale;

            //Obstacle
            InitializeCommon(5, "Obstacle", obstacleString);
            obstacleRecs = tempRecs;
            obstacleSheet = tempSheet;
            obstacleScale = tempScale;
            obstacleHeightScale = tempHeightScale;

            //Enemy
            InitializeCommon(6, "Enemy", enemyString);
            enemyRecs = tempRecs;
            enemySheet = tempSheet;
            enemyScale = tempScale;
            enemyHeightScale = tempHeightScale;

            enemyRecs[1] = new Rectangle(0, 0, 40, 40);
            enemyScale[1] = 1;
            enemyHeightScale[1] = 1;
        }
        private void InitializeCommon(int num, String folder, String[] strings)
        {
            optionNum[num] = strings.Length;
            tempRecs = new Rectangle[optionNum[num]];
            tempSheet = new Texture2D[optionNum[num]];
            tempScale = new float[optionNum[num]];
            tempHeightScale = new float[optionNum[num]];
            for (int i = 0; i < tempRecs.Length; i++)
            {
                try
                {
                    tempSheet[i] = game.Content.Load<Texture2D>(folder + "\\" + strings[i]);
                }
                catch
                {
                    tempSheet[i] = game.Content.Load<Texture2D>("dot");
                }
                tempRecs[i] = new Rectangle(0, 0, tempSheet[i].Width, tempSheet[i].Height);
                float widthScale = (float) tempSheet[i].Width / 40;
                float heightScale = (float) tempSheet[i].Height / 40;

                tempHeightScale[i] = heightScale;
                if (widthScale > heightScale)
                {
                    tempScale[i] = widthScale;
                }
                else
                {
                    tempScale[i] = heightScale;
                }
            }
        }
        #endregion
        #region main and common menu
        private void drawSideBar()
        {
            spriteBatch.Draw(dot, sideRec, Color.Blue);

            if (currentMenu != Menu.Main)
            {
                spriteBatch.Draw(dot, backRec, Color.DarkCyan);
                spriteBatch.DrawString(baseFont, "Back", new Vector2(720,22), Color.White);
            }

            switch (currentMenu)
            {
                case Menu.Main:
                    {
                        for (int i = 0; i < menuRecs.Length; i++)
                        {
                            spriteBatch.Draw(dot, menuRecs[i], Color.DarkCyan);
                            spriteBatch.DrawString(baseFont, Options[i].ToString(),
                                new Vector2(((200 - baseFont.MeasureString(Options[i].ToString()).X) / 2) + 600, 
                                    (30 + (i * ((int)((100 / (menuRecs.Length - 1) + (480 / menuRecs.Length))))))), Color.White);
                        }
                        break;
                    }
                case Menu.Tile:
                    {
                        drawBase(tileString);

                        for (int i = 0; i < tileRecs.Length; i++)
                        {
                            spriteBatch.Draw(tileSheet, new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , tileRecs[i], Color.White);
                        }
                        break;
                    }
                case Menu.BorderTile:
                    {
                        drawBase(borderTileString);

                        for (int i = 0; i < borderTileRecs.Length; i++)
                        {
                            spriteBatch.Draw(borderTileSheet, new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , borderTileRecs[i][0], Color.White);
                            spriteBatch.Draw(borderTileSheet, new Vector2(660, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , borderTileRecs[i][1], Color.White);
                            spriteBatch.Draw(borderTileSheet, new Vector2(640, (110 + (i * 100))) - endMove + scrollMove2[i]
                                , borderTileRecs[i][2], Color.White);
                            spriteBatch.Draw(borderTileSheet, new Vector2(660, (110 + (i * 100))) - endMove + scrollMove2[i]
                                , borderTileRecs[i][3], Color.White);
                        }
                        break;
                    }
                case Menu.Background:
                    {
                        drawBase(bgString);

                        for (int i = 0; i < bgRecs.Length; i++)
                        {
                            spriteBatch.Draw(bgSheet, new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , bgRecs[i], Color.White);
                        }
                        break;
                    }
                case Menu.Decoration:
                    {
                        drawBase(decorationString);
                        for (int i = 0; i < decorationRecs.Length; i++)
                        {
                            spriteBatch.Draw(decorationSheet[i], new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , decorationRecs[i], Color.White, 0, new Vector2(), 1 / decorationScale[i], SpriteEffects.None, 0);

                            if (100 + (i * 100) - endMove.Y > 70 &&
                            100 + (i * 100) - endMove.Y < 550)
                            {
                                spriteBatch.DrawString(baseFont,
                                    "(" + (decorationRecs[i].Width / 40).ToString() + "x" + (decorationRecs[i].Height / 40).ToString() + ")",
                                new Vector2(685, 111 + (i * 100) - endMove.Y), Color.White,
                                0, new Vector2(), textScale - 0.15f, SpriteEffects.None, 0);
                            }
                        }
                        break;
                    }
                case Menu.Interactable:
                    {
                        drawBase(interactableString);
                        for (int i = 0; i < interactableRecs.Length; i++)
                        {
                            spriteBatch.Draw(interactableSheet[i], new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , interactableRecs[i], Color.White, 0, new Vector2(), 1 / interactableScale[i], SpriteEffects.None, 0);

                            if (100 + (i * 100) - endMove.Y > 70 &&
                            100 + (i * 100) - endMove.Y < 550)
                            {
                                spriteBatch.DrawString(baseFont,
                                    "(" + (interactableRecs[i].Width / 40).ToString() + "x" + (interactableRecs[i].Height / 40).ToString() + ")",
                                new Vector2(685, 111 + (i * 100) - endMove.Y), Color.White,
                                0, new Vector2(), textScale - 0.15f, SpriteEffects.None, 0);
                            }
                        }
                        break;
                    }
                case Menu.Obstacle:
                    {
                        drawBase(obstacleString);
                        for (int i = 0; i < obstacleRecs.Length; i++)
                        {
                            spriteBatch.Draw(obstacleSheet[i], new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , obstacleRecs[i], Color.White, 0, new Vector2(), 1 / obstacleScale[i], SpriteEffects.None, 0);

                            if (100 + (i * 100) - endMove.Y > 70 &&
                            100 + (i * 100) - endMove.Y < 550)
                            {
                                spriteBatch.DrawString(baseFont,
                                    "(" + Math.Ceiling((double)obstacleRecs[i].Width / 40).ToString() + "x" + Math.Ceiling((double)obstacleRecs[i].Height / 40).ToString() + ")",
                                new Vector2(685, 111 + (i * 100) - endMove.Y), Color.White,
                                0, new Vector2(), textScale - 0.15f, SpriteEffects.None, 0);
                            }
                        }
                        break;
                    }
                case Menu.Enemies:
                    {
                        drawBase(enemyString);
                        for (int i = 0; i < enemyRecs.Length; i++)
                        {
                            spriteBatch.Draw(enemySheet[i], new Vector2(640, (90 + (i * 100))) - endMove + scrollMove2[i]
                                , enemyRecs[i], Color.White, 0, new Vector2(), 1 / enemyScale[i], SpriteEffects.None, 0);

                            if (100 + (i * 100) - endMove.Y > 70 &&
                            100 + (i * 100) - endMove.Y < 550)
                            {
                                spriteBatch.DrawString(baseFont,
                                    "(" + Math.Ceiling((double)enemyRecs[i].Width / 40).ToString() + "x" + Math.Ceiling((double)enemyRecs[i].Height / 40).ToString() + ")",
                                new Vector2(685, 111 + (i * 100) - endMove.Y), Color.White,
                                0, new Vector2(), textScale - 0.15f, SpriteEffects.None, 0);
                            }
                        }
                        break;
                    }
                case Menu.Selection:
                    {
                        switch (previousMenu)
                        {
                            case Menu.Obstacle:
                                drawSelectionObstacle();
                                break;
                            case Menu.Enemies:
                                drawSelectionEnemy();
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        private void menuSelect()
        {
            selectRec = new Rectangle(mouseState.X, mouseState.Y, 1, 1);
            if (currentMenu != Menu.Main && currentMenu != Menu.Selection && selectRec.Intersects(backRec))
            {
                currentMenu = Menu.Main;
                activeMenu = Menu.Main;
                scrollActive = false;
                selected = false;
                scrollRec.Y = 72;
                selectedIndex = -1;
                return;
            }
            else if(currentMenu == Menu.Selection && selectRec.Intersects(backRec))
            {
                currentMenu = previousMenu;
                activeMenu = previousMenu;
                scrollActive = false;
                selected = false;
                scrollRec.Y = 72;
                selectedIndex = -1;

                selectMode = SelectMode.Single;

                selectionUp.Clear();
                selectionDown.Clear();
                selectionBool.Clear();
                selectionBoolValue.Clear();
                selectionButton.Clear();
                selectionButtonValue.Clear();

                elevatorStop = false;

                if (obstacleShow != null)
                {
                    obstacleShow.Dispose();
                    obstacleShow = null;
                }
                if (enemyShow != null)
                {
                    enemyShow.Dispose();
                    enemyShow = null;
                }
                if (stageShow != null)
                {
                    stageShow.Dispose();
                    stageShow = null;
                }
                aimLocShow = new Vector2();
                return;
            }

            switch (currentMenu)
            {
                case Menu.Main:
                    {
                        int selection = -1;
                        for (int i = 0; i < menuRecs.Length; i++)
                        {
                            if (selectRec.Intersects(menuRecs[i]))
                            {
                                selection = i;
                            }
                        }

                        if (selection != -1)
                        {
                            currentMenu = Options[selection];
                            endMove = new Vector2();
                            scrollMove = new Vector2[optionNum[selection]];
                            scrollMove2 = new Vector2[optionNum[selection]];
                            backRecs = new Rectangle[optionNum[selection]];
                            for (int i = 0; i < backRecs.Length; i++)
                            {
                                backRecs[i] = new Rectangle(620, (70 + (i * 100)), 130, 80);
                            }
                        }
                        break;
                    }
                case Menu.Tile:
                    {
                        clickMode = ClickMode.Drag;
                        activeMenu = Menu.Tile;
                        select();
                        break;
                    }
                case Menu.BorderTile:
                    {
                        clickMode = ClickMode.Drag;
                        activeMenu = Menu.BorderTile;
                        select();
                        break;
                    }
                case Menu.Background:
                    {
                        clickMode = ClickMode.Drag;
                        activeMenu = Menu.Background;
                        select();
                        break;
                    }
                case Menu.Decoration:
                    {
                        clickMode = ClickMode.Fixed;
                        activeMenu = Menu.Decoration;
                        select();

                        if (selectedIndex != -1)
                        {
                            selectedSize = new Vector2(decorationRecs[selectedIndex].Width / 40, decorationRecs[selectedIndex].Height / 40);
                        }
                        break;
                    }
                case Menu.Interactable:
                    {
                        clickMode = ClickMode.Fixed;
                        activeMenu = Menu.Interactable;
                        select();

                        if (selectedIndex != -1)
                        {
                            selectedSize = new Vector2(interactableRecs[selectedIndex].Width / 40, interactableRecs[selectedIndex].Height / 40);
                        }
                        break;
                    }
                case Menu.Obstacle:
                    {
                        clickMode = ClickMode.Fixed;
                        activeMenu = Menu.Obstacle;
                        select();

                        if (selectedIndex != -1)
                        {
                            previousMenu = Menu.Obstacle;
                            setSelectionObstacle();
                            currentMenu = Menu.Selection;
                        }
                        break;
                    }
                case Menu.Enemies:
                    {
                        clickMode = ClickMode.Fixed;
                        activeMenu = Menu.Enemies;
                        select();

                        if (selectedIndex != -1)
                        {
                            previousMenu = Menu.Enemies;
                            setSelectionEnemy();
                            currentMenu = Menu.Selection;
                        }
                        break;
                    }
                case Menu.Selection:
                    {
                        switch (previousMenu)
                        {
                            case Menu.Obstacle:
                                menuSelectionObstacle();
                                break;
                            case Menu.Enemies:
                                menuSelectionEnemy();
                                break;
                            default:
                                break;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        private void select()
        {
            selected = true;

            int selection = -1;
            for (int i = 0; i < backRecs.Length; i++)
            {
                Rectangle checkRec = new Rectangle(backRecs[i].X, backRecs[i].Y - (int)endMove.Y,
                    backRecs[i].Width, backRecs[i].Height);
                if (selectRec.Intersects(checkRec))
                {
                    selection = i;
                }
            }

            if (selection != -1)
            {
                selectedIndex = selection;
            }
        }
        private void scroll()
        {
            Rectangle selectRec = new Rectangle(mouseState.X, mouseState.Y, 1, 1);
            if (selectRec.Intersects(scrollRec) && !clicked && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
            {
                clickPos.X = mouseState.X;
                clickPos.Y = mouseState.Y;
                clicked = true;
            }

            if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
            {
                clicked = false;
            }

            if (clicked)
            {
                currentPos.X = mouseState.X;
                currentPos.Y = mouseState.Y;

                scrollRec.Y += (int)(currentPos.Y - clickPos.Y);

                clickPos = currentPos;
            }

            currentScroll = Mouse.GetState().ScrollWheelValue;
            if (mouseState.X > 600)
            {
                if (currentScroll > oldScroll)
                {
                    scrollRec.Y -= 50;
                }
                else if (currentScroll < oldScroll)
                {
                    scrollRec.Y += 50;
                }
            }
            oldScroll = currentScroll;

            if (scrollRec.Y < 72)
            {
                scrollRec.Y = 72;
            }
            if (scrollRec.Y > 578 - scrollRec.Height)
            {
                scrollRec.Y = 578 - scrollRec.Height;
            }

            switch (currentMenu)
            {
                case Menu.Tile:
                    {
                        scrollBase(tileRecs,null);
                        break;
                    }
                case Menu.Background:
                    {
                        scrollBase(bgRecs, null);
                        break;
                    }
                case Menu.Decoration:
                    {
                        scrollBase(decorationRecs, decorationHeightScale);
                        break;
                    }
                case Menu.Interactable:
                    {
                        scrollBase(interactableRecs, interactableHeightScale);
                        break;
                    }
                case Menu.Obstacle:
                    {
                        scrollBase(obstacleRecs, obstacleHeightScale);
                        break;
                    }
                case Menu.Enemies:
                    {
                        scrollBase(enemyRecs, enemyHeightScale);
                        break;
                    }
                default:
                    break;
            }

        }
        private void drawBase(String[] lable)
        {
            for (int i = 0; i < backRecs.Length; i++)
            {
                if (i != selectedIndex)
                {
                    spriteBatch.Draw(dot, new Vector2(backRecs[i].X, backRecs[i].Y) - endMove + scrollMove[i], backRecs[i], Color.DarkCyan);
                }
                else
                {
                    spriteBatch.Draw(dot, new Vector2(backRecs[i].X, backRecs[i].Y) - endMove + scrollMove[i], backRecs[i], Color.Red);
                }

                if (100 + (i * 100) - endMove.Y > 70 &&
                    100 + (i * 100) - endMove.Y < 550)
                {
                    spriteBatch.DrawString(baseFont, lable[i],
                    new Vector2(685,100 + (i * 100) - endMove.Y), Color.White,
                    0,new Vector2(),textScale,SpriteEffects.None,0);
                }
            }

            if (backRecs.Length > 5)
            {
                scrollActive = true;
                spriteBatch.Draw(dot, scrollBarRec, Color.DarkCyan);
                spriteBatch.Draw(dot, scrollRec, Color.Blue);
            }
        }
        private void scrollBase(Rectangle[] dispRecs, float[] heightScales)
        {
            int total = 578 - scrollRec.Height - 72;
            int maxMove = ((((backRecs.Length - 1) * 100) + 80) - 510);
            int currentMove = scrollRec.Y - 72;
            float movePercent = ((float)currentMove / total) * 100;
            endMove.Y = ((float)maxMove / 100) * movePercent;

            for (int i = 0; i < backRecs.Length; i++)
            {
                if (backRecs[i].Y - endMove.Y < 70)
                {
                    scrollMove[i].Y = endMove.Y - (i * 100);
                    backRecs[i].Height = 80 + (i * 100) - (int)endMove.Y;
                }
                else if (backRecs[i].Y - endMove.Y > 500)
                {
                    backRecs[i].Height = 80 - (backRecs[i].Y - (int)endMove.Y - 500);
                }
                else
                {
                    scrollMove[i].Y = 0;
                    backRecs[i].Height = 80;
                }

                if (heightScales == null)
                {
                    if ((90 + (i * 100)) - endMove.Y < 70)
                    {
                        scrollMove2[i].Y = endMove.Y - (i * 100) - 20;
                        dispRecs[i].Height = 60 + (i * 100) - (int)endMove.Y;
                        dispRecs[i].Y = 40 - dispRecs[i].Height;
                    }
                    else if ((90 + (i * 100)) - endMove.Y > 540)
                    {
                        dispRecs[i].Height = 40 - ((90 + (i * 100)) - (int)endMove.Y - 540);
                    }
                    else
                    {
                        scrollMove2[i].Y = 0;
                        dispRecs[i].Height = 40;
                    }
                }
                else
                {
                    if ((90 + (i * 100)) - endMove.Y < 70)
                    {
                        scrollMove2[i].Y = endMove.Y - (i * 100) - 20;
                        dispRecs[i].Height = (int)(((60 + (i * 100)) * heightScales[i]) - (endMove.Y * heightScales[i]));
                        dispRecs[i].Y = (int)(40 * heightScales[i]) - dispRecs[i].Height;
                    }
                    else if ((90 + (i * 100)) - endMove.Y > 540)
                    {
                        dispRecs[i].Height = (int) ((40 * heightScales[i]) -
                            (((90 + (i * 100)) - endMove.Y - 540) * heightScales[i]));
                    }
                    else
                    {
                        scrollMove2[i].Y = 0;
                        dispRecs[i].Y = 0;
                        dispRecs[i].Height = (int) (40 * heightScales[i]);
                    }
                }
            }
        }
        private void clickHighlight()
        {
            if (!clickLock)
            {
                if (!leftClicked && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed
                    && mouseState.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                {
                    highlightColor = Color.Red;

                    if (elevatorStop)
                    {
                        highlightColor = Color.Blue;
                    }
                    switch (clickMode)
                    {
                        case ClickMode.Fixed:
                            {
                                for (int i = 0; i < selectedSize.X; i++)
                                {
                                    for (int a = 0; a < selectedSize.Y; a++)
                                    {
                                        if (elevatorStop)
                                        {
                                            clickVectors.Add(new Vector2((Obstacles[actualIndex[subSelectedIndex]].SpritePosition.X / 40) + i,
                                                clickIndex.Y - a));
                                        }
                                        else
                                        {
                                            clickVectors.Add(new Vector2(clickIndex.X + i, clickIndex.Y - a));
                                        }
                                    }
                                }

                                break;
                            }
                        case ClickMode.Drag:
                            {
                                clickVectors.Add(new Vector2(clickIndex.X, clickIndex.Y));
                                startClick = clickIndex;
                                break;
                            }
                        default:
                            break;
                    }

                    leftClicked = true;
                }

                if (leftClicked)
                {
                    switch (clickMode)
                    {
                        case ClickMode.Fixed:
                            {
                                int counter = 0;
                                for (int i = 0; i < selectedSize.X; i++)
                                {
                                    for (int a = 0; a < selectedSize.Y; a++)
                                    {
                                        if (elevatorStop)
                                        {
                                            clickVectors[counter] = new Vector2((Obstacles[actualIndex[subSelectedIndex]].SpritePosition.X / 40) + i,
                                                clickIndex.Y - a);
                                        }
                                        else
                                        {
                                            clickVectors[counter] = new Vector2(clickIndex.X + i, clickIndex.Y - a);
                                        }
                                        counter++;
                                    }
                                }
                                break;
                            }
                        case ClickMode.Drag:
                            {
                                clickVectors.Clear();
                                int maxX = 0;
                                int minX = 0;
                                int maxY = 0;
                                int minY = 0;

                                if (clickIndex.X > startClick.X)
                                {
                                    maxX = (int)clickIndex.X;
                                    minX = (int)startClick.X;
                                }
                                else
                                {
                                    maxX = (int)startClick.X;
                                    minX = (int)clickIndex.X;
                                }

                                if (clickIndex.Y > startClick.Y)
                                {
                                    maxY = (int)clickIndex.Y;
                                    minY = (int)startClick.Y;
                                }
                                else
                                {
                                    maxY = (int)startClick.Y;
                                    minY = (int)clickIndex.Y;
                                }

                                for (int i = minX; i < maxX + 1; i++)
                                {
                                    for (int a = minY - 1; a < maxY; a++)
                                    {
                                        clickVectors.Add(new Vector2(i, a + 1));
                                    }
                                }


                                break;
                            }
                        default:
                            break;
                    }
                }

                if (leftClicked && mouseState.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                {
                    clickVectors.Clear();
                    leftClicked = false;
                    clickLock = true;
                }
                if (leftClicked && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                {
                    addItem();
                    clickVectors.Clear();
                    leftClicked = false;
                    rightClicked = false;
                }
            }
        }
        private void deleteHighlight()
        {
            if (!clickLock)
            {
                if (!rightClicked && mouseState.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed
                    && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                {
                    highlightColor = Color.Green;
                    clickVectors.Add(new Vector2(clickIndex.X, clickIndex.Y));
                    startClick = clickIndex;
                    rightClicked = true;
                }

                if (rightClicked)
                {
                    clickVectors.Clear();
                    int maxX = 0;
                    int minX = 0;
                    int maxY = 0;
                    int minY = 0;

                    if (clickIndex.X > startClick.X)
                    {
                        maxX = (int)clickIndex.X;
                        minX = (int)startClick.X;
                    }
                    else
                    {
                        maxX = (int)startClick.X;
                        minX = (int)clickIndex.X;
                    }

                    if (clickIndex.Y > startClick.Y)
                    {
                        maxY = (int)clickIndex.Y;
                        minY = (int)startClick.Y;
                    }
                    else
                    {
                        maxY = (int)startClick.Y;
                        minY = (int)clickIndex.Y;
                    }

                    for (int i = minX; i < maxX + 1; i++)
                    {
                        for (int a = minY - 1; a < maxY; a++)
                        {
                            clickVectors.Add(new Vector2(i, a + 1));
                        }
                    }

                    deleteStart = new Vector2(minX, maxY);
                    deleteSize = new Vector2(maxX - minX + 1, maxY - minY + 1);
                }

                if (rightClicked && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
                {
                    clickVectors.Clear();
                    rightClicked = false;
                    clickLock = true;
                }
                if (rightClicked && mouseState.RightButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
                {
                    deleteItem();
                    clickVectors.Clear();
                    leftClicked = false;
                    rightClicked = false;
                }
            }
        }
        private void addItem()
        {
            switch (activeMenu)
            {
                case Menu.Tile:
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            if (levelStage.checkTile((int)clickVectors[i].X,(int)clickVectors[i].Y))
                            {
                                levelStage.setTile(selectedIndex, (int)clickVectors[i].X, (int)clickVectors[i].Y);
                            }
                        }
                        break;
                    }
                case Menu.BorderTile:
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            if (levelStage.checkTile((int)clickVectors[i].X, (int)clickVectors[i].Y))
                            {
                                levelStage.setBorderTile(selectedIndex, (int)clickVectors[i].X, (int)clickVectors[i].Y);
                            }
                        }
                        break;
                    }
                case Menu.Background:
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            if (levelStage.checkBGTile((int)clickVectors[i].X, (int)clickVectors[i].Y))
                            {
                                levelStage.setBGTile(selectedIndex, (int)clickVectors[i].X, (int)clickVectors[i].Y);
                            }
                        }
                        break;
                    }
                case Menu.Decoration:
                    {
                        if (levelStage.checkDecoration(clickVectors[0],selectedSize))
                        {
                            levelStage.setDecoration((int)clickVectors[0].X, (int)clickVectors[0].Y, decorationString[selectedIndex]);
                        }
                        break;
                    }
                case Menu.Interactable:
                    {
                        addInteractable();
                        break;
                    }
                case Menu.Obstacle:
                    {
                        addObstacle();
                        break;
                    }
                case Menu.Enemies:
                    {
                        addEnemy();
                        break;
                    }
                default:
                    break;
            }
        }
        private void deleteItem()
        {
            switch (currentMenu)
            {
                case Menu.Tile:
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            levelStage.deleteTile((int)clickVectors[i].X, (int)clickVectors[i].Y);
                        }
                        break;
                    }
                case Menu.BorderTile:
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            levelStage.deleteBorderTile((int)clickVectors[i].X, (int)clickVectors[i].Y);
                        }
                        break;
                    }
                case Menu.Background:
                    {
                        for (int i = 0; i < clickVectors.Count; i++)
                        {
                            levelStage.deleteBGTile((int)clickVectors[i].X, (int)clickVectors[i].Y);
                        }
                        break;
                    }
                case Menu.Decoration:
                    {
                        levelStage.deleteDecoration(deleteStart, deleteSize);
                        break;
                    }
                case Menu.Interactable:
                    {
                        for (int i = 0; i < interactables.Count; i++)
                        {
                            if (interactables[i].deleteInteractable(deleteStart, deleteSize))
                            {
                                game.Components.Remove(interactables[i]);
                                interactables.RemoveAt(i);
                                i--;
                            }
                        }
                        break;
                    }
                case Menu.Obstacle:
                    {
                        for (int i = 0; i < Obstacles.Count; i++)
                        {
                            if (Obstacles[i].deleteObstacle(deleteStart, deleteSize))
                            {
                                game.Components.Remove(Obstacles[i]);
                                Obstacles.RemoveAt(i);
                                i--;
                            }
                        }
                        break;
                    }
                case Menu.Enemies:
                    {
                        for (int i = 0; i < enemies.Count; i++)
                        {
                            if (enemies[i].deleteEnemy(deleteStart, deleteSize))
                            {
                                game.Components.Remove(enemies[i]);
                                enemies.RemoveAt(i);
                                i--;
                            }
                        }
                        break;
                    }
                case Menu.Selection:
                    {
                        switch (previousMenu)
                        {
                            case Menu.Obstacle:
                                {
                                    for (int i = 0; i < Obstacles.Count; i++)
                                    {
                                        if (Obstacles[i].deleteObstacle(deleteStart, deleteSize))
                                        {
                                            game.Components.Remove(Obstacles[i]);
                                            Obstacles.RemoveAt(i);
                                            i--;
                                            subSelectedIndex = -1;
                                        }
                                    }
                                    break;
                                }
                            case Menu.Enemies:
                                {
                                    for (int i = 0; i < enemies.Count; i++)
                                    {
                                        if (enemies[i].deleteEnemy(deleteStart, deleteSize))
                                        {
                                            game.Components.Remove(enemies[i]);
                                            enemies.RemoveAt(i);
                                            i--;
                                        }
                                    }
                                    break;
                                }
                            default:
                                break;
                        }
                        break;
                    }
                default:
                    break;
            }
        }
        protected override void loadHud()
        {
            if (!hudLoaded)
            {
                base.loadHud();
            }
        }
        #endregion

        private void addInteractable()
        {
            bool free = true;
            for (int i = 0; i < interactables.Count; i++)
            {
                if (!interactables[i].checkInteractable(clickVectors[0], selectedSize))
                {
                    free = false;
                    break;
                }
            }

            if (free)
            {
                switch (selectedIndex)
                {
                    case 0:
                        {
                            interactables.Add(new Door(game, spriteBatch, levelStage, (int)clickVectors[0].X, (int)clickVectors[0].Y));
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }
                refreshWorkspace();
            }
        }

        #region obstacle menu
        private void setSelectionObstacle()
        {
            clicked = true;
            switch (selectedIndex)
            {
                case 0: //Elevator
                    {
                        obstacleShow = new Elevator(game, spriteBatch, 0.75f, new Vector2(), new Vector2(4, 4),
                            this, false, null, false);
                        game.Components.Add(obstacleShow);

                        types = new int[7];
                        types[0] = 1;
                        types[1] = 1;
                        types[2] = 2;
                        types[3] = 2;
                        types[4] = 3;
                        types[5] = 3;
                        types[6] = 3;
                        setBoxes(types);

                        selectedSize = new Vector2(4, 4);

                        int start = 510;
                        int end = 580;

                        subScrollBarRec = new Rectangle(760, start, 20, end - start);
                        subScrollRec = new Rectangle(762, start + 2, 16, 20);
                        subSelectedIndex = -1;
                        break;
                    }
                case 1: //Light
                    {
                        obstacleShow = new Light(game, spriteBatch, 2, 0, 0, null);
                        game.Components.Add(obstacleShow);

                        selectedSize = new Vector2(1, 1);

                        int start = 240;
                        int end = 350;

                        subScrollBarRec = new Rectangle(760, start, 20, end - start);
                        subScrollRec = new Rectangle(762, start + 2, 16, 20);
                        subSelectedIndex = -1;

                        int start2 = 360;
                        int end2 = 470;

                        subScrollBarRec2 = new Rectangle(760, start2, 20, end2 - start2);
                        subScrollRec2 = new Rectangle(762, start2 + 2, 16, 20);
                        subSelectedIndex2 = -1;

                        break;
                    }
                case 2: //Platform
                    {
                        obstacleShow = new Platform(game, spriteBatch, 1, 0, 0, 3, PlatformType.display, 5, Direction.down, false);
                        game.Components.Add(obstacleShow);

                        types = new int[3];
                        types[0] = 1;
                        types[1] = 1;
                        types[2] = 1;
                        setBoxes(types);

                        selectedSize = new Vector2(3, 1);
                        break;
                    }
                case 3: //SlideDoor
                    {
                        obstacleShow = new SlideDoor(game, spriteBatch, 1, 0, 0, 3, true, true, false, Color.White, false);
                        game.Components.Add(obstacleShow);

                        types = new int[6];
                        types[0] = 1;
                        types[1] = 2;
                        types[2] = 2;
                        types[3] = 2;
                        types[4] = 3;
                        types[5] = 3;
                        setBoxes(types);

                        selectionBoolValue[0] = true;
                        selectionBoolValue[1] = true;

                        selectedSize = new Vector2(1, 3);
                        subSelectedIndex = -1;

                        int start = 450;
                        int end = 580;

                        subScrollBarRec = new Rectangle(760, start, 20, end - start);
                        subScrollRec = new Rectangle(762, start + 2, 16, 20);
                        subSelectedIndex = -1;
                        break;
                    }
                case 4: //Switch
                    {
                        obstacleShow = new Switch(game, spriteBatch, 3, 0, 0, Direction.down, SwitchType.full, 0, false);
                        game.Components.Add(obstacleShow);

                        selectMode = SelectMode.Multi;

                        types = new int[6];
                        types[0] = 1;
                        types[1] = 1;
                        types[2] = 1;
                        types[3] = 2;
                        types[4] = 3;
                        types[5] = 3;
                        setBoxes(types);

                        selectedSize = new Vector2(1, 1);

                        int start = 430;
                        int end = 500;

                        subScrollBarRec = new Rectangle(760, start, 20, end - start);
                        subScrollRec = new Rectangle(762, start + 2, 16, 20);
                        subSelectedIndex = -1;

                        int start2 = 510;
                        int end2 = 580;

                        subScrollBarRec2 = new Rectangle(760, start2, 20, end2 - start2);
                        subScrollRec2 = new Rectangle(762, start2 + 2, 16, 20);
                        subSelectedIndex2 = -1;
                        break;
                    }
                case 5: //Shelf
                    {
                        obstacleShow = new Shelf(game, spriteBatch, 1, 0, 0, 1);
                        game.Components.Add(obstacleShow);

                        types = new int[1];
                        types[0] = 1;
                        setBoxes(types);

                        selectedSize = new Vector2(3, 1);
                        break;
                    }
                case 6: //DBlock
                    {
                        obstacleShow = new DBlock(game, spriteBatch, 1, 0, 0, 3,null);
                        game.Components.Add(obstacleShow);

                        types = new int[4];
                        types[0] = 1;
                        types[1] = 1;
                        types[2] = 3;
                        types[3] = 3;

                        setBoxes(types);

                        selectedSize = new Vector2(3, 1);
                        break;
                    }
                case 7: //Ice Block
                    {
                        obstacleShow = new IceBlock(game, spriteBatch, 1, 0, 0);
                        game.Components.Add(obstacleShow);

                        clickMode = ClickMode.Drag;

                        selectedSize = new Vector2(1, 1);
                        break;
                    }
                case 8: //Shelf
                    {
                        obstacleShow = new Ladder(game, spriteBatch, 1, 0, 0, 3);
                        game.Components.Add(obstacleShow);

                        types = new int[1];
                        types[0] = 1;
                        setBoxes(types);

                        selectedSize = new Vector2(1, 3);
                        break;
                    }
                default:
                    break;
            }
        }
        private void drawSelectionObstacle()
        {
            switch (selectedIndex)
            {
                case 0: //Elevator
                    {
                        Elevator elevator = (Elevator)obstacleShow;

                        String[] variables = new String[7];
                        variables[0] = "Size X: " + elevator.Size.X;
                        variables[1] = "Size Y: " + elevator.Size.Y;
                        variables[2] = "Open";
                        variables[3] = "Flip";
                        variables[4] = "Add Stop";
                        variables[5] = "Test Stops";
                        variables[6] = "Reset Stops";

                        if (subSelectedIndex != -1)
                        {
                            Elevator selElevator = (Elevator) Obstacles[actualIndex[subSelectedIndex]];
                            if (selElevator.Stops != null)
                            {
                                spriteBatch.DrawString(baseFont,"Stops: " + string.Join(",",selElevator.Stops), new Vector2(645, 480), Color.White,
                                    0, new Vector2(), 0.5f, SpriteEffects.None, 0);
                            }
                            else
                            {
                                spriteBatch.DrawString(baseFont, "No stops.", new Vector2(620, 480), Color.White,
                                    0, new Vector2(), 0.5f, SpriteEffects.None, 0);
                            }
                        }

                        drawBoxes(variables);

                        int start = 510;
                        int end = 580;
                        drawSubScroll(start, end, typeof(Elevator));
                        break;
                    }
                case 1: //Light
                    {
                        if (subSelectedIndex != -1)
                        {
                            Light selLight = (Light)Obstacles[actualIndex[subSelectedIndex]];

                            if (selLight.CurrentDoor != null)
                            {
                                for (int i = 0; i < actualIndex2.Count; i++)
                                {
                                    if (selLight.CurrentDoor == (SlideDoor) Obstacles[actualIndex2[i]])
                                    {
                                        Obstacles[actualIndex2[i]].BorderColor = Color.Red;
                                        Obstacles[actualIndex2[i]].ShowBorder = true;
                                        break;
                                    }
                                }
                            }

                            if (subSelectedIndex2 != -1)
                            {
                                selLight.CurrentDoor = (SlideDoor)Obstacles[actualIndex2[subSelectedIndex2]];
                                Obstacles[actualIndex[subSelectedIndex]] = selLight;
                            }
                        }

                        int start = 240;
                        int end = 350;
                        drawSubScroll(start, end, typeof(Light));

                        int start2 = 360;
                        int end2 = 470;
                        drawSubScroll2(start2, end2, typeof(SlideDoor));

                        break;
                    }
                case 2: //Platform
                    {
                        Platform platform = (Platform)obstacleShow;

                        String[] variables = new String[3];
                        variables[0] = "Size: " + platform.BlockWidth;
                        variables[1] = "Move: " + platform.Move;
                        variables[2] = "Dir: " + platform.Dir;
                        drawBoxes(variables);
                        break;
                    }
                case 3: //SlideDoor
                    {
                        SlideDoor slideDoor = (SlideDoor)obstacleShow;

                        String[] variables = new String[6];
                        variables[0] = "Size: " + slideDoor.Size;
                        variables[1] = "Open Down";
                        variables[2] = "Vertical";
                        variables[3] = "Open";
                        variables[4] = "Test Open";
                        variables[5] = "Reset All";

                        drawBoxes(variables);

                        int start = 450;
                        int end = 580;
                        drawSubScroll(start, end, typeof(SlideDoor));
                        break;
                    }
                case 4: //Switch
                    {
                        Switch switch1 = (Switch)obstacleShow;

                        if (selectedObstacles != null && subSelectedIndex != -1)
                        {
                            Switch currentSwitch = (Switch)Obstacles[actualIndex[subSelectedIndex]];
                            for (int i = 0; i < selectedObstacles.Length; i++)
                            {
                                switch (currentSwitch.SwitchType)
                                {
                                    case SwitchType.full:
                                    case SwitchType.number:
                                    case SwitchType.reset:
                                        {
                                            if (selectedObstacles[i])
                                            {
                                                Obstacles[i].BorderColor = Color.Red;
                                                Obstacles[i].ShowBorder = true;
                                            }
                                            break;
                                        }
                                    case SwitchType.inverse:
                                    case SwitchType.eleDoor:
                                    case SwitchType.cSwitch:
                                        {
                                            if (selectedObstacles[i])
                                            {
                                                Obstacles[actualIndex2[i]].BorderColor = Color.Red;
                                                Obstacles[actualIndex2[i]].ShowBorder = true;
                                            }
                                            break;
                                        }
                                    default:
                                        break;
                                }
                            }
                        }

                        String[] variables = new String[6];
                        variables[0] = "Side: " + switch1.Orientation;
                        variables[1] = "Type: " + switch1.SwitchType;
                        variables[2] = "PressNum: " + switch1.PressNum;
                        variables[3] = "OnePress";
                        variables[4] = "Push";
                        variables[5] = "Reset";

                        drawBoxes(variables);


                        int start = 430;
                        int end = 500;
                        drawSubScroll(start, end, typeof(Switch));

                        int start2 = 510;
                        int end2 = 580;

                        if (subSelectedIndex == -1)
                        {
                            switch (switch1.SwitchType)
                            {
                                case SwitchType.full:
                                    drawSubScroll2(start2, end2, null);
                                    break;
                                case SwitchType.number:
                                    drawSubScroll2(start2, end2, null);
                                    break;
                                case SwitchType.reset:
                                    drawSubScroll2(start2, end2, null);
                                    break;
                                case SwitchType.inverse:
                                    drawSubScroll2(start2, end2, typeof(SlideDoor));
                                    break;
                                case SwitchType.eleDoor:
                                    drawSubScroll2(start2, end2, typeof(Elevator));
                                    break;
                                case SwitchType.cSwitch:
                                    drawSubScroll2(start2, end2, typeof(Switch));
                                    break;
                                default:
                                    break;
                            }
                        }
                        else
                        {
                            Switch currentSwitch = (Switch) Obstacles[actualIndex[subSelectedIndex]];

                            switch (currentSwitch.SwitchType)
                            {
                                case SwitchType.full:
                                    drawSubScroll2(start2, end2, null);
                                    break;
                                case SwitchType.number:
                                    drawSubScroll2(start2, end2, null);
                                    break;
                                case SwitchType.reset:
                                    drawSubScroll2(start2, end2, null);
                                    break;
                                case SwitchType.inverse:
                                    drawSubScroll2(start2, end2, typeof(SlideDoor));
                                    break;
                                case SwitchType.eleDoor:
                                    drawSubScroll2(start2, end2, typeof(Elevator));
                                    break;
                                case SwitchType.cSwitch:
                                    drawSubScroll2(start2, end2, typeof(Switch));
                                    break;
                                default:
                                    break;
                            }
                        }
                        

                        break;
                    }
                case 5: //Shelf
                    {
                        Shelf shelf = (Shelf)obstacleShow;

                        String[] variables = new String[1];
                        variables[0] = "Size: " + shelf.Size;
                        drawBoxes(variables);
                        break;
                    }
                case 6: //DBlock
                    {
                        DBlock dBlock = (DBlock)obstacleShow;

                        String[] variables = new String[4];
                        variables[0] = "Size: " + dBlock.BlockWidth;
                        variables[1] = "Interval: " + dBlock.IntervalAdd;
                        variables[2] = "Add Interval";
                        variables[3] = "Reset Interval";

                        drawBoxes(variables);

                        if (dBlock.Intervals == null)
                        {
                             spriteBatch.DrawString(baseFont,"No Intervals", new Vector2(645, 360), Color.White,
                                    0, new Vector2(), 0.5f, SpriteEffects.None, 0);
                        }
                        else
                        {
                            spriteBatch.DrawString(baseFont, "Intervals: " + string.Join(",",dBlock.Intervals), new Vector2(645, 360), Color.White,
                                    0, new Vector2(), 0.5f, SpriteEffects.None, 0);
                        }

                        break;
                    }
                case 8: //Ladder
                    {
                        Ladder ladder = (Ladder)obstacleShow;

                        String[] variables = new String[1];
                        variables[0] = "Size: " + ladder.Size;
                        drawBoxes(variables);
                        break;
                    }
                default:
                    break;
            }
        }
        private void menuSelectionObstacle()
        {
            switch (selectedIndex)
            {
                case 0: //Elevator
                    {
                        #region Elevator
                        Elevator elevator = (Elevator)obstacleShow;

                        #region select 1 X Size
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            float nextScale = 1;
                            if (elevator.Size.X + 1 > elevator.Size.Y)
                            {
                                nextScale = 3 / (elevator.Size.X + 1);
                            }
                            else
                            {
                                nextScale = 3 / elevator.Size.Y;
                            }


                            obstacleShow = new Elevator(game, spriteBatch, nextScale, new Vector2(),
                                new Vector2(elevator.Size.X + 1, elevator.Size.Y),
                              this, elevator.Open, null, elevator.FlipBase);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if (elevator.Size.X > 3)
                            {
                                float nextScale = 1;
                                if (elevator.Size.X - 1 > elevator.Size.Y)
                                {
                                    nextScale = 3 / (elevator.Size.X - 1);
                                }
                                else
                                {
                                    nextScale = 3 / elevator.Size.Y;
                                }

                                obstacleShow = new Elevator(game, spriteBatch, nextScale, new Vector2(),
                                new Vector2(elevator.Size.X - 1, elevator.Size.Y),
                              this, elevator.Open, null, elevator.FlipBase);
                            }
                            else
                            {
                                obstacleShow = new Elevator(game, spriteBatch, elevator.Scale, new Vector2(),
                                new Vector2(elevator.Size.X, elevator.Size.Y),
                              this, elevator.Open, null, elevator.FlipBase);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region select 2 Y Size
                        if (selectRec.Intersects(selectionUp[1]))
                        {
                            obstacleShow.Dispose();
                            float nextScale = 1;
                            if (elevator.Size.X > elevator.Size.Y + 1)
                            {
                                nextScale = 3 / elevator.Size.X;
                            }
                            else
                            {
                                nextScale = 3 / (elevator.Size.Y + 1);
                            }
                            obstacleShow = new Elevator(game, spriteBatch, nextScale, new Vector2(),
                                new Vector2(elevator.Size.X, elevator.Size.Y + 1),
                              this, elevator.Open, null, elevator.FlipBase);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[1]))
                        {
                            obstacleShow.Dispose();
                            if (elevator.Size.Y > 4)
                            {
                                float nextScale = 1;
                                if (elevator.Size.X > elevator.Size.Y - 1)
                                {
                                    nextScale = 3 / elevator.Size.X;
                                }
                                else
                                {
                                    nextScale = 3 / (elevator.Size.Y - 1);
                                }

                                obstacleShow = new Elevator(game, spriteBatch, nextScale, new Vector2(),
                                new Vector2(elevator.Size.X, elevator.Size.Y - 1),
                              this, elevator.Open, null, elevator.FlipBase);
                            }
                            else
                            {
                                obstacleShow = new Elevator(game, spriteBatch, elevator.Scale, new Vector2(),
                                new Vector2(elevator.Size.X, elevator.Size.Y),
                              this, elevator.Open, null, elevator.FlipBase);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        ////
                        #region bool 1 Open
                        if (selectRec.Intersects(selectionBool[0]))
                        {
                            obstacleShow.Dispose();
                            if (selectionBoolValue[0])
                            {
                                selectionBoolValue[0] = false;
                            }
                            else
                            {
                                selectionBoolValue[0] = true;
                            }

                            obstacleShow = new Elevator(game, spriteBatch, elevator.Scale, new Vector2(),
                                new Vector2(elevator.Size.X, elevator.Size.Y),
                              this, selectionBoolValue[0], null, elevator.FlipBase);
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region bool 2 Flip
                        if (selectRec.Intersects(selectionBool[1]))
                        {
                            obstacleShow.Dispose();
                            if (selectionBoolValue[1])
                            {
                                selectionBoolValue[1] = false;
                            }
                            else
                            {
                                selectionBoolValue[1] = true;
                            }

                            obstacleShow = new Elevator(game, spriteBatch, elevator.Scale, new Vector2(),
                                new Vector2(elevator.Size.X, elevator.Size.Y),
                              this, elevator.Open, null, selectionBoolValue[1]);

                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        elevator = (Elevator)obstacleShow;
                        selectedSize = new Vector2(elevator.Size.X, elevator.Size.Y);

                        ////

                        if (subSelectedIndex != -1)
                        {

                            if (selectRec.Intersects(selectionButton[0]))
                            {
                                if (selectionButtonValue[0])
                                {
                                    selectionButtonValue[0] = false;
                                    elevatorStop = false;
                                }
                                else
                                {
                                    selectionButtonValue[0] = true;
                                    elevatorStop = true;

                                    Obstacles[actualIndex[subSelectedIndex]].reset();
                                }
                            }
                            if (selectRec.Intersects(selectionButton[1]))
                            {
                                Obstacles[actualIndex[subSelectedIndex]].interact();
                            }
                            if (selectRec.Intersects(selectionButton[2]))
                            {
                                Elevator selElevator = (Elevator)Obstacles[actualIndex[subSelectedIndex]];

                                selElevator.Stops = null;
                                Obstacles[actualIndex[subSelectedIndex]] = selElevator;
                                Obstacles[actualIndex[subSelectedIndex]].reset();
                            }
                        }
                        #endregion
                        break;
                    }
                case 2: //Platform
                    {
                        #region Platform
                        Platform platform = (Platform)obstacleShow;

                        #region select 1 Block Width
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            float nextScale = (float) 3 / (platform.BlockWidth + 1);

                            obstacleShow = new Platform(game, spriteBatch, nextScale, 0, 0,
                                platform.BlockWidth + 1, PlatformType.display, platform.Move, platform.Dir, false);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if (platform.BlockWidth > 1)
                            {
                                float nextScale = (float) 3 / (platform.BlockWidth - 1);

                                obstacleShow = new Platform(game, spriteBatch, nextScale, 0, 0,
                                platform.BlockWidth - 1, PlatformType.display, platform.Move, platform.Dir, false);
                            }
                            else
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, platform.Dir, false);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region select 2 Move
                        if (selectRec.Intersects(selectionUp[1]))
                        {
                            obstacleShow.Dispose();

                            obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move + 1, platform.Dir, false);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[1]))
                        {
                            obstacleShow.Dispose();
                            if (platform.Move > 1)
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move - 1, platform.Dir, false);
                            }
                            else
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, platform.Dir, false);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region select 3 Direction
                        if (selectRec.Intersects(selectionUp[2]))
                        {
                            obstacleShow.Dispose();

                            if ((int) platform.Dir < 3)
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, (Direction)((int)platform.Dir + 1), false);
                            }
                            else
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, platform.Dir, false);
                            }
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[2]))
                        {
                            obstacleShow.Dispose();
                            if ((int)platform.Dir > 0)
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, (Direction)((int)platform.Dir - 1), false);
                            }
                            else
                            {
                                obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, platform.Dir, false);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion

                        platform = (Platform)obstacleShow;
                        selectedSize = new Vector2(platform.BlockWidth, 1);
                        #endregion
                        break;
                    }
                case 3: //SlideDoor
                    {
                        #region SlideDoor
                        SlideDoor slideDoor = (SlideDoor)obstacleShow;

                        #region select 1 Size
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            float nextScale = (float) 3/ (slideDoor.Size + 1);

                            obstacleShow = new SlideDoor(game, spriteBatch, nextScale, 0,0,
                                slideDoor.Size + 1,slideDoor.OpenDown,slideDoor.Vertical,slideDoor.StartOpen,
                              Color.White,false);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if (slideDoor.Size > 2)
                            {
                                float nextScale = (float) 3 / (slideDoor.Size - 1);

                                obstacleShow = new SlideDoor(game, spriteBatch, nextScale, 0, 0,
                                    slideDoor.Size - 1, slideDoor.OpenDown, slideDoor.Vertical, slideDoor.StartOpen,
                                  Color.White, false);
                            }
                            else
                            {
                               obstacleShow = new SlideDoor(game, spriteBatch, slideDoor.Scale, 0,0,
                                slideDoor.Size,slideDoor.OpenDown,slideDoor.Vertical,slideDoor.StartOpen,
                              Color.White,false);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        /////
                        #region bool 1 Open Down
                        if (selectRec.Intersects(selectionBool[0]))
                        {
                            obstacleShow.Dispose();
                            if (selectionBoolValue[0])
                            {
                                selectionBoolValue[0] = false;
                            }
                            else
                            {
                                selectionBoolValue[0] = true;
                            }

                            obstacleShow = new SlideDoor(game, spriteBatch, slideDoor.Scale, 0, 0,
                                 slideDoor.Size, selectionBoolValue[0], slideDoor.Vertical, slideDoor.StartOpen,
                               Color.White, false);
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region bool 2 Vertical
                        if (selectRec.Intersects(selectionBool[1]))
                        {
                            obstacleShow.Dispose();
                            if (selectionBoolValue[1])
                            {
                                selectionBoolValue[1] = false;
                            }
                            else
                            {
                                selectionBoolValue[1] = true;
                            }

                            obstacleShow = new SlideDoor(game, spriteBatch, slideDoor.Scale, 0, 0,
                                 slideDoor.Size, slideDoor.OpenDown, selectionBoolValue[1], slideDoor.StartOpen,
                               Color.White, false);
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region bool 3 Open
                        if (selectRec.Intersects(selectionBool[2]))
                        {
                            obstacleShow.Dispose();
                            if (selectionBoolValue[2])
                            {
                                selectionBoolValue[2] = false;
                            }
                            else
                            {
                                selectionBoolValue[2] = true;
                            }

                            obstacleShow = new SlideDoor(game, spriteBatch, slideDoor.Scale, 0, 0,
                                 slideDoor.Size, slideDoor.OpenDown, slideDoor.Vertical , selectionBoolValue[2],
                               Color.White, false);
                            game.Components.Add(obstacleShow);
                        }
                        #endregion

                        slideDoor = (SlideDoor)obstacleShow;
                        if (selectionBoolValue[1])
                        {
                            selectedSize = new Vector2(1, slideDoor.Size);
                        }
                        else
                        {
                            selectedSize = new Vector2(slideDoor.Size,1);
                        }

                        ////

                        if (subSelectedIndex != -1)
                        {
                            if (selectRec.Intersects(selectionButton[0]))
                            {
                                Obstacles[actualIndex[subSelectedIndex]].interact();
                            }
                        }
                        if (selectRec.Intersects(selectionButton[1]))
                        {
                            for (int i = 0; i < Obstacles.Count; i++)
                            {
                                if (Obstacles[i].GetType() == typeof(SlideDoor))
                                {
                                    Obstacles[i].reset();
                                }
                            }
                        }
                        #endregion
                        break;
                    }
                case 4: //Switch
                    {
                        #region Switch
                        Switch switch1 = (Switch)obstacleShow;

                        #region select 1 Orientation
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            if ((int)switch1.Orientation < 3)
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    (Direction)((int)switch1.Orientation + 1), switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            else
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if ((int)switch1.Orientation > 0)
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    (Direction)((int)switch1.Orientation - 1), switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            else
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region select 2 Switch Type
                        if (selectRec.Intersects(selectionUp[1]))
                        {
                            obstacleShow.Dispose();

                            if ((int)switch1.SwitchType < 5)
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, (SwitchType) ((int)switch1.SwitchType + 1), switch1.PressNum, switch1.OnePress);
                            }
                            else
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[1]))
                        {
                            obstacleShow.Dispose();
                            if ((int)switch1.SwitchType > 0)
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, (SwitchType)((int)switch1.SwitchType - 1), switch1.PressNum, switch1.OnePress);
                            }
                            else
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region select 3 Press Num
                        if (selectRec.Intersects(selectionUp[2]))
                        {
                            obstacleShow.Dispose();

                            obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                switch1.Orientation, switch1.SwitchType, switch1.PressNum + 1, switch1.OnePress);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[2]))
                        {
                            obstacleShow.Dispose();
                            if (switch1.PressNum > 0)
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum - 1, switch1.OnePress);
                            }
                            else
                            {
                                obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        ////
                        #region bool 1 OnePress
                        if (selectRec.Intersects(selectionBool[0]))
                        {
                            obstacleShow.Dispose();
                            if (selectionBoolValue[0])
                            {
                                selectionBoolValue[0] = false;
                            }
                            else
                            {
                                selectionBoolValue[0] = true;
                            }

                            obstacleShow = new Switch(game, spriteBatch, 3, 0, 0,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, selectionBoolValue[0]);
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        ////

                        if (subSelectedIndex != -1)
                        {
                            if (selectRec.Intersects(selectionButton[0]))
                            {
                                Obstacles[actualIndex[subSelectedIndex]].interact();
                            }
                            if (selectRec.Intersects(selectionButton[1]))
                            {
                                Obstacles[actualIndex[subSelectedIndex]].reset();
                            }
                        }

                        #endregion
                        break;
                    }
                case 5: //Shelf
                    {
                        #region Shelf
                        Shelf shelf = (Shelf)obstacleShow;

                        #region select 1 Size
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            float nextScale = (float)3 / (shelf.Size + 3);

                            obstacleShow = new Shelf(game, spriteBatch, nextScale, 0, 0,
                                shelf.Size + 1);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if (shelf.Size > 1)
                            {
                                float nextScale = (float)3 / (shelf.Size + 1);

                                obstacleShow = new Shelf(game, spriteBatch, nextScale, 0, 0,
                                shelf.Size - 1);
                            }
                            else
                            {
                                obstacleShow = new Shelf(game, spriteBatch, shelf.Scale, 0, 0,
                                shelf.Size);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion

                        shelf = (Shelf)obstacleShow;
                        selectedSize = new Vector2(shelf.Size + 2, 1);
                        #endregion
                        break;
                    }
                case 6: //DBlock
                    {
                        #region DBlock
                        DBlock dBlock = (DBlock)obstacleShow;

                        #region select 1 Block Width
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            float nextScale = (float)3 / (dBlock.BlockWidth + 1);

                            obstacleShow = new DBlock(game, spriteBatch, nextScale, 0, 0,
                               dBlock.BlockWidth + 1, dBlock.Intervals);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if (dBlock.BlockWidth > 1)
                            {
                                float nextScale = (float)3 / (dBlock.BlockWidth - 1);

                                obstacleShow = new DBlock(game, spriteBatch, nextScale, 0, 0,
                                dBlock.BlockWidth - 1, dBlock.Intervals);
                            }
                            else
                            {
                                obstacleShow = new DBlock(game, spriteBatch, dBlock.Scale, 0, 0,
                                dBlock.BlockWidth, dBlock.Intervals);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion
                        #region select 2 Interval Add
                        if (selectRec.Intersects(selectionUp[1]))
                        {
                            dBlock.IntervalAdd += 100;
                            obstacleShow = dBlock;
                        }

                        if (selectRec.Intersects(selectionDown[1]))
                        {
                            if (dBlock.IntervalAdd > 100)
                            {
                                dBlock.IntervalAdd -= 100;
                                obstacleShow = dBlock;
                            }
                        }
                        #endregion

                        if (selectRec.Intersects(selectionButton[0]))
                        {
                            if (dBlock.Intervals == null)
                            {
                                dBlock.Intervals = new int[] { dBlock.IntervalAdd};
                            }
                            else
                            {
                                int[] tempArray = new int[dBlock.Intervals.Length + 1];

                                for (int i = 0; i < dBlock.Intervals.Length; i++)
                                {
                                    tempArray[i] = dBlock.Intervals[i];
                                }
                                tempArray[dBlock.Intervals.Length] = dBlock.IntervalAdd;
                                dBlock.Intervals = tempArray;
                            }
                            obstacleShow = dBlock;
                        }
                        if (selectRec.Intersects(selectionButton[1]))
                        {
                            dBlock.Intervals = null;
                            dBlock.reset();
                            obstacleShow = dBlock;
                        }

                        dBlock = (DBlock)obstacleShow;
                        selectedSize = new Vector2(dBlock.BlockWidth, 1);

                        
                        #endregion
                        break;
                    }
                case 8: //Ladder
                    {
                        #region Ladder
                        Ladder ladder = (Ladder)obstacleShow;

                        #region select 1 Size
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            obstacleShow.Dispose();

                            float nextScale = (float)3 / (ladder.Size + 1);

                            obstacleShow = new Ladder(game, spriteBatch, nextScale, 0, 0,
                                ladder.Size + 1);
                            game.Components.Add(obstacleShow);
                        }

                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            obstacleShow.Dispose();
                            if (ladder.Size > 1)
                            {
                                float nextScale = (float)3 / (ladder.Size - 1);

                                obstacleShow = new Ladder(game, spriteBatch, nextScale, 0, 0,
                                ladder.Size - 1);
                            }
                            else
                            {
                                obstacleShow = new Ladder(game, spriteBatch, ladder.Scale, 0, 0,
                                ladder.Size);
                            }
                            game.Components.Add(obstacleShow);
                        }
                        #endregion

                        ladder = (Ladder)obstacleShow;
                        selectedSize = new Vector2(1, ladder.Size);
                        #endregion
                        break;
                    }
                default:
                    break;
            }
        }
        private void addObstacle()
        {
            if (elevatorStop)
            {
                Elevator selElevator = (Elevator)Obstacles[actualIndex[subSelectedIndex]];
                int[] stops = selElevator.Stops;

                if (stops == null)
                {
                    stops = new int[2];
                    stops[0] = 0;
                    stops[1] = ((int)clickIndex.Y) - ((int)selElevator.SpritePosition.Y / -40);
                    selElevator.Stops = stops;
                    Obstacles[actualIndex[subSelectedIndex]] = selElevator;
                }
                else
                {
                    int[] tempStops = new int[stops.Length + 1];
                    for (int i = 0; i < stops.Length; i++)
                    {
                        tempStops[i] = stops[i];
                    }
                    tempStops[tempStops.Length - 1] = ((int)clickIndex.Y) - ((int)selElevator.SpritePosition.Y / -40);
                    selElevator.Stops = tempStops;
                    Obstacles[actualIndex[subSelectedIndex]] = selElevator;
                }

                selectionButtonValue[0] = false;
                elevatorStop = false;
            }
            else
            {
                bool free = true;
                for (int i = 0; i < Obstacles.Count; i++)
                {
                    if (!Obstacles[i].checkObstacle(clickVectors[0], selectedSize))
                    {
                        free = false;
                        break;
                    }
                }

                if (free)
                {

                    switch (selectedIndex)
                    {
                        case 0:
                            {
                                Elevator elevator = (Elevator)obstacleShow;
                                Obstacles.Add(new Elevator(game, spriteBatch, levelStage, new Vector2((int)clickVectors[0].X, (int)clickVectors[0].Y),
                                    elevator.Size, this, elevator.Open, null, elevator.FlipBase));
                                break;
                            }
                        case 1:
                            {
                                Obstacles.Add(new Light(game, spriteBatch, levelStage, (int)clickVectors[0].X, (int)clickVectors[0].Y, null));
                                break;
                            }
                        case 2:
                            {
                                Platform platform = (Platform)obstacleShow;
                                Obstacles.Add(new Platform(game,spriteBatch,levelStage, this, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                    platform.BlockWidth,PlatformType.normal,platform.Move,platform.Dir,false));
                                break;
                            }
                        case 3:
                            {
                                SlideDoor slideDoor = (SlideDoor)obstacleShow;
                                Obstacles.Add(new SlideDoor(game, spriteBatch,levelStage,(int)clickVectors[0].X,(int)clickVectors[0].Y,
                                    slideDoor.Size,slideDoor.OpenDown,slideDoor.Vertical,slideDoor.Open,Color.White,false));
                                break;
                            }
                        case 4:
                            {
                                Switch switch1 = (Switch)obstacleShow;
                                Obstacles.Add(new Switch(game, spriteBatch, levelStage, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                    switch1.Orientation, switch1.SwitchType, switch1.PressNum, switch1.OnePress));
                                break;
                            }
                        case 5:
                            {
                                Shelf shelf = (Shelf)obstacleShow;
                                Obstacles.Add(new Shelf(game, spriteBatch, levelStage, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                    shelf.Size, this));
                                break;
                            }
                        case 6:
                            {
                                DBlock dBlock = (DBlock)obstacleShow;
                                Obstacles.Add(new DBlock(game, spriteBatch, levelStage, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                    dBlock.BlockWidth, dBlock.Intervals));
                                break;
                            }
                        case 7:
                            {
                                for (int i = 0; i < clickVectors.Count; i++)
                                {
                                    bool iceFree = true;
                                    for (int b = 0; b < Obstacles.Count; b++)
                                    {
                                        if (!Obstacles[b].checkObstacle(clickVectors[i], selectedSize))
                                        {
                                            iceFree = false;
                                            break;
                                        }
                                    }
                                    

                                    if (iceFree)
                                    {
                                        Obstacles.Add(new IceBlock(game, spriteBatch, levelStage, (int)clickVectors[i].X, (int)clickVectors[i].Y,
                                        true));
                                    }
                                }
                                break;
                            }
                        case 8:
                            {
                                Ladder ladder = (Ladder)obstacleShow;
                                Obstacles.Add(new Ladder(game, spriteBatch, levelStage, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                    ladder.Size));
                                break;
                            }
                        default:
                            break;
                    }
                    refreshWorkspace();
                }
            }
        }
        private void refreshObstacle()
        {
            if (obstacleShow != null)
            {
                obstacleShow.Dispose();
                switch (selectedIndex)
                {
                    case 0:
                        {
                            Elevator elevator = (Elevator)obstacleShow;
                            obstacleShow = new Elevator(game, spriteBatch, elevator.Scale, new Vector2(),
                                elevator.Size, this, elevator.Open, null, elevator.FlipBase);
                            break;
                        }
                    case 1:
                        {
                            obstacleShow = new Light(game, spriteBatch, 2, 0, 0, null);
                            break;
                        }
                    case 2:
                        {
                            Platform platform = (Platform)obstacleShow;
                            obstacleShow = new Platform(game, spriteBatch, platform.Scale, 0, 0,
                                platform.BlockWidth, PlatformType.display, platform.Move, platform.Dir, false);
                            break;
                        }
                    case 3:
                        {
                            SlideDoor slideDoor = (SlideDoor)obstacleShow;
                            obstacleShow = new SlideDoor(game, spriteBatch, slideDoor.Scale, 0, 0, slideDoor.Size,
                                slideDoor.OpenDown, slideDoor.Vertical, slideDoor.StartOpen, Color.White, false);
                            break;
                        }
                    case 4:
                        {
                            Switch switch1 = (Switch)obstacleShow;
                            obstacleShow = new Switch(game, spriteBatch, 3, 0, 0, switch1.Orientation, 
                                switch1.SwitchType, switch1.PressNum, switch1.OnePress);
                            break;
                        }
                    case 5:
                        {
                            Shelf shelf = (Shelf) obstacleShow;
                            obstacleShow = new Shelf(game, spriteBatch, shelf.Scale, 0, 0,
                                shelf.Size);
                            break;
                        }
                    case 6:
                        {
                            DBlock dBlock = (DBlock)obstacleShow;
                            obstacleShow = new DBlock(game, spriteBatch, dBlock.Scale, 0, 0,
                                dBlock.BlockWidth,dBlock.Intervals);
                            break;
                        }
                    case 7:
                        {
                            IceBlock iceBlock = (IceBlock)obstacleShow;
                            obstacleShow = new IceBlock(game, spriteBatch, iceBlock.Scale, 0, 0);
                            break;
                        }
                    case 8:
                        {
                            Ladder ladder = (Ladder)obstacleShow;
                            obstacleShow = new Ladder(game, spriteBatch, ladder.Scale, 0, 0,
                                ladder.Size);
                            break;
                        }
                    default:
                        break;
                }
                game.Components.Add(obstacleShow);
            }
        }
        private void drawSubScroll(int start, int end, Type filter)
        {
            if (filter == null)
            {
                int entries = Obstacles.Count;
                subBackRecs = new Rectangle[entries];
                subLables = new String[entries];
                subScrollMove = new Vector2[entries];
            }
            else
            {
                actualIndex = new List<int>();
                for (int i = 0; i < Obstacles.Count; i++)
                {
                    if (Obstacles[i].GetType() == filter)
                    {
                        actualIndex.Add(i);
                    }
                }
                subBackRecs = new Rectangle[actualIndex.Count];
                subLables = new String[actualIndex.Count];
                subScrollMove = new Vector2[actualIndex.Count];
            }


            int total = (end - 2) - subScrollRec.Height - (start + 2);
            int maxMove = ((((subBackRecs.Length - 1) * 20) + 19) - (end - start));
            int currentMove = subScrollRec.Y - (start + 2);
            float movePercent = ((float)currentMove / total) * 100;
            subEndMove.Y = ((float)maxMove / 100) * movePercent;

            for (int i = 0; i < subBackRecs.Length; i++)
            {
                subBackRecs[i] = new Rectangle(620, (start + (i * 20)), 130, 19);
                if (filter == null)
                {
                    subLables[i] = Obstacles[i].GetType().ToString().Remove(0, 17) + " " + (i + 1).ToString();
                }
                else
                {
                    subLables[i] = Obstacles[actualIndex[i]].GetType().ToString().Remove(0, 17) + " " + (i + 1).ToString();
                }

                if (subBackRecs[i].Y - subEndMove.Y < start)
                {
                    subScrollMove[i].Y = subEndMove.Y - (i * 20);
                    subBackRecs[i].Height = 19 + (i * 20) - (int)subEndMove.Y;
                }
                else if (subBackRecs[i].Y - subEndMove.Y > (end - 20))
                {
                    subBackRecs[i].Height = 19 - (subBackRecs[i].Y - (int)subEndMove.Y - (end - 20));
                }
                else
                {
                    subScrollMove[i].Y = 0;
                    subBackRecs[i].Height = 19;
                }

                //////////////////

                if (i != subSelectedIndex)
                {
                    spriteBatch.Draw(dot, new Vector2(subBackRecs[i].X, subBackRecs[i].Y) - subEndMove + subScrollMove[i], subBackRecs[i], Color.DarkCyan);
                }
                else
                {
                    spriteBatch.Draw(dot, new Vector2(subBackRecs[i].X, subBackRecs[i].Y) - subEndMove + subScrollMove[i], subBackRecs[i], Color.Red);

                    if (filter == null)
                    {
                        Obstacles[i].ShowBorder = true;
                    }
                    else
                    {
                        Obstacles[actualIndex[i]].ShowBorder = true;
                    }
                }

                if (start + (i * 20) - subEndMove.Y > start - 1 &&
                    start + (i * 20) - subEndMove.Y < end - 18)
                {
                    spriteBatch.DrawString(baseFont, subLables[i],
                    new Vector2(630, start + (i * 20) - subEndMove.Y), Color.White,
                    0, new Vector2(), textScale, SpriteEffects.None, 0);
                }
            }

            if (subBackRecs.Length > Math.Floor((double)(end - start) / 20))
            {
                spriteBatch.Draw(dot, subScrollBarRec, Color.DarkCyan);
                spriteBatch.Draw(dot, subScrollRec, Color.Blue);
            }


            Rectangle selectRec = new Rectangle(mouseState.X, mouseState.Y, 1, 1);
            if (selectRec.Intersects(subScrollRec) && !scrollClicked && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
            {
                clickPos.X = mouseState.X;
                clickPos.Y = mouseState.Y;
                scrollClicked = true;
            }

            if (!clicked)
            {
                for (int i = 0; i < subBackRecs.Length; i++)
                {
                    Rectangle checkRec = new Rectangle(subBackRecs[i].X, subBackRecs[i].Y - (int)subEndMove.Y,
                        subBackRecs[i].Width, subBackRecs[i].Height);

                    if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed && selectRec.Intersects(checkRec))
                    {
                        subSelectedIndex = i;

                        if (selectMode == SelectMode.Single)
                        {
                            subSelectedIndex2 = -1;
                        }
                        clicked = true;
                    }
                }

            }


            if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
            {
                clicked = false;
                scrollClicked = false;
            }

            if (scrollClicked)
            {
                currentPos.X = mouseState.X;
                currentPos.Y = mouseState.Y;

                subScrollRec.Y += (int)(currentPos.Y - clickPos.Y);

                clickPos = currentPos;
            }

            Rectangle scrollArea = new Rectangle(620, start, 160, end - start);

            currentScroll = Mouse.GetState().ScrollWheelValue;
            if (selectRec.Intersects(scrollArea) && subBackRecs.Length > Math.Floor((double)(end - start) / 20))
            {
                if (currentScroll > oldScroll)
                {
                    subScrollRec.Y -= 20;
                }
                else if (currentScroll < oldScroll)
                {
                    subScrollRec.Y += 20;
                }
            }
            oldScroll = currentScroll;

            if (subScrollRec.Y < start + 2)
            {
                subScrollRec.Y = start + 2;
            }
            if (subScrollRec.Y > end - 2 - subScrollRec.Height)
            {
                subScrollRec.Y = end - 2 - subScrollRec.Height;
            }
        }
        private void drawSubScroll2(int start, int end, Type filter)
        {
            if (filter == null)
            {
                int entries = Obstacles.Count;
                subBackRecs2 = new Rectangle[entries];
                subLables2 = new String[entries];
                subScrollMove2 = new Vector2[entries];
            }
            else
            {
                actualIndex2 = new List<int>();
                for (int i = 0; i < Obstacles.Count; i++)
                {
                    if (Obstacles[i].GetType() == filter)
                    {
                        actualIndex2.Add(i);
                    }
                }
                subBackRecs2 = new Rectangle[actualIndex2.Count];
                subLables2 = new String[actualIndex2.Count];
                subScrollMove2 = new Vector2[actualIndex2.Count];
            }

            if (selectMode == SelectMode.Multi)
            {
                selectedObstacles = new bool[subBackRecs2.Length];
                if (subSelectedIndex != -1)
                {
                    multiSelect();
                }
            }


            int total = (end - 2) - subScrollRec2.Height - (start + 2);
            int maxMove = ((((subBackRecs2.Length - 1) * 20) + 19) - (end - start));
            int currentMove = subScrollRec2.Y - (start + 2);
            float movePercent = ((float)currentMove / total) * 100;
            subEndMove2.Y = ((float)maxMove / 100) * movePercent;

            for (int i = 0; i < subBackRecs2.Length; i++)
            {
                subBackRecs2[i] = new Rectangle(620, (start + (i * 20)), 130, 19);
                if (filter == null)
                {
                    subLables2[i] = Obstacles[i].GetType().ToString().Remove(0, 17) + " " + (i + 1).ToString();
                }
                else
                {
                    subLables2[i] = Obstacles[actualIndex2[i]].GetType().ToString().Remove(0, 17) + " " + (i + 1).ToString();
                }

                if (subBackRecs2[i].Y - subEndMove2.Y < start)
                {
                    subScrollMove2[i].Y = subEndMove2.Y - (i * 20);
                    subBackRecs2[i].Height = 19 + (i * 20) - (int)subEndMove2.Y;
                }
                else if (subBackRecs2[i].Y - subEndMove2.Y > (end - 20))
                {
                    subBackRecs2[i].Height = 19 - (subBackRecs2[i].Y - (int)subEndMove2.Y - (end - 20));
                }
                else
                {
                    subScrollMove2[i].Y = 0;
                    subBackRecs2[i].Height = 19;
                }

                //////////////////

                if (selectMode == SelectMode.Single)
                {
                    if (i != subSelectedIndex2)
                    {
                        spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.DarkCyan);
                    }
                    else
                    {
                        spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.Red);
                    }
                }
                else
                {
                    if (selectedObstacles[i])
                    {
                        spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.Red);
                    }
                    else
                    {
                        if (subSelectedIndex != -1)
                        {
                            if (filter == null)
                            {
                                if (Obstacles[i] == Obstacles[actualIndex[subSelectedIndex]])
                                {
                                    spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.Green);
                                }
                                else
                                {
                                    spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.DarkCyan);
                                }
                            }
                            else
                            {
                                if (filter == Obstacles[actualIndex[subSelectedIndex]].GetType())
                                {
                                    if (Obstacles[actualIndex[i]] == Obstacles[actualIndex[subSelectedIndex]])
                                    {
                                        spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.Green);
                                    }
                                    else
                                    {
                                        spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.DarkCyan);
                                    }
                                }
                                else
                                {
                                    spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.DarkCyan);
                                }

                            }
                        }
                        else
                        {
                            spriteBatch.Draw(dot, new Vector2(subBackRecs2[i].X, subBackRecs2[i].Y) - subEndMove2 + subScrollMove2[i], subBackRecs2[i], Color.DarkCyan);
                        }

                    }
                }


                if (start + (i * 20) - subEndMove2.Y > start - 1 &&
                    start + (i * 20) - subEndMove2.Y < end - 18)
                {
                    spriteBatch.DrawString(baseFont, subLables2[i],
                    new Vector2(630, start + (i * 20) - subEndMove2.Y), Color.White,
                    0, new Vector2(), textScale, SpriteEffects.None, 0);
                }
            }

            if (subBackRecs2.Length > Math.Floor((double)(end - start) / 20))
            {
                spriteBatch.Draw(dot, subScrollBarRec2, Color.DarkCyan);
                spriteBatch.Draw(dot, subScrollRec2, Color.Blue);
            }


            Rectangle selectRec = new Rectangle(mouseState.X, mouseState.Y, 1, 1);
            if (selectRec.Intersects(subScrollRec2) && !scrollClicked2 && mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed)
            {
                clickPos.X = mouseState.X;
                clickPos.Y = mouseState.Y;
                scrollClicked2 = true;
            }

            if (!clicked2)
            {
                for (int i = 0; i < subBackRecs2.Length; i++)
                {
                    Rectangle checkRec = new Rectangle(subBackRecs2[i].X, subBackRecs2[i].Y - (int)subEndMove2.Y,
                        subBackRecs2[i].Width, subBackRecs2[i].Height);

                    if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Pressed && selectRec.Intersects(checkRec))
                    {
                        if (selectMode == SelectMode.Single)
                        {
                            subSelectedIndex2 = i;
                        }
                        else
                        {
                            if (subSelectedIndex != -1)
                            {
                                if (selectedObstacles[i])
                                {
                                    selectedObstacles[i] = false;
                                }
                                else
                                {
                                    selectedObstacles[i] = true;
                                }
                                multiSelectAction();
                            }
                        }
                        clicked2 = true;
                    }
                }
            }


            if (mouseState.LeftButton == Microsoft.Xna.Framework.Input.ButtonState.Released)
            {
                clicked2 = false;
                scrollClicked2 = false;
            }

            if (scrollClicked2)
            {
                currentPos.X = mouseState.X;
                currentPos.Y = mouseState.Y;

                subScrollRec2.Y += (int)(currentPos.Y - clickPos.Y);

                clickPos = currentPos;
            }


            Rectangle scrollArea = new Rectangle(620, start, 160, end - start);

            currentScroll2 = Mouse.GetState().ScrollWheelValue;
            if (selectRec.Intersects(scrollArea) && subBackRecs2.Length > Math.Floor((double)(end - start) / 20))
            {
                if (currentScroll2 > oldScroll2)
                {
                    subScrollRec2.Y -= 20;
                }
                else if (currentScroll2 < oldScroll2)
                {
                    subScrollRec2.Y += 20;
                }
            }
            oldScroll2 = currentScroll2;

            if (subScrollRec2.Y < start + 2)
            {
                subScrollRec2.Y = start + 2;
            }
            if (subScrollRec2.Y > end - 2 - subScrollRec2.Height)
            {
                subScrollRec2.Y = end - 2 - subScrollRec2.Height;
            }
        }
        private void multiSelect()
        {
            subSelectedIndex2 = -1;
            for (int i = 0; i < selectedObstacles.Length; i++)
            {
                selectedObstacles[i] = false;
            }


            Switch switch1 = (Switch)Obstacles[actualIndex[subSelectedIndex]];

            for (int i = 0; i < switch1.Obstacles.Count; i++)
            {
                switch (switch1.SwitchType)
                {
                    case SwitchType.full:
                    case SwitchType.number:
                    case SwitchType.reset:
                        {
                            for (int a = 0; a < selectedObstacles.Length; a++)
                            {
                                if (switch1.Obstacles[i] == Obstacles[a])
                                {
                                    selectedObstacles[a] = true;
                                    break;
                                }
                            }
                            break;
                        }
                    case SwitchType.inverse:
                    case SwitchType.eleDoor:
                    case SwitchType.cSwitch:
                        {
                            for (int a = 0; a < selectedObstacles.Length; a++)
                            {
                                if (switch1.Obstacles[i] == Obstacles[actualIndex2[a]])
                                {
                                    selectedObstacles[a] = true;
                                    break;
                                }
                            }
                            break;
                        }
                    default:
                        break;
                }
            }
        }
        private void multiSelectAction()
        {
            Switch switch1 = (Switch)Obstacles[actualIndex[subSelectedIndex]];

            for (int i = 0; i < selectedObstacles.Length; i++)
            {
                if (selectedObstacles[i])
                {
                    #region true
                    bool Added = false;

                    for (int a = 0; a < switch1.Obstacles.Count; a++)
                    {
                        switch (switch1.SwitchType)
                        {
                            case SwitchType.full:
                            case SwitchType.number:
                            case SwitchType.reset:
                                {
                                    if (Obstacles[i] == switch1.Obstacles[a])
                                    {
                                        Added = true;
                                    }
                                    break;
                                }
                            case SwitchType.inverse:
                            case SwitchType.eleDoor:
                            case SwitchType.cSwitch:
                                {
                                    if (Obstacles[actualIndex2[i]] == switch1.Obstacles[a])
                                    {
                                        Added = true;
                                    }
                                    break;
                                }
                            default:
                                break;
                        }
                        if (Added)
                        {
                            break;
                        }
                    }

                    if (!Added)
                    {
                        switch (switch1.SwitchType)
                        {
                            case SwitchType.full:
                            case SwitchType.number:
                            case SwitchType.reset:
                                {
                                    if (switch1 != Obstacles[i])
                                    {
                                        switch1.Obstacles.Add(Obstacles[i]);
                                    }
                                    else
                                    {
                                        selectedObstacles[i] = false;
                                    }
                                    break;
                                }
                            case SwitchType.inverse:
                            case SwitchType.eleDoor:
                            case SwitchType.cSwitch:
                                {
                                    if (switch1 != Obstacles[actualIndex2[i]])
                                    {
                                        switch1.Obstacles.Add(Obstacles[actualIndex2[i]]);
                                    }
                                    else
                                    {
                                        selectedObstacles[actualIndex2[i]] = false;
                                    }
                                    break;
                                }
                            default:
                                break;
                        }
                    }
                    #endregion
                }
                else
                {
                    #region false
                    bool removed = false;

                    for (int a = 0; a < switch1.Obstacles.Count; a++)
                    {
                        switch (switch1.SwitchType)
                        {
                            case SwitchType.full:
                            case SwitchType.number:
                            case SwitchType.reset:
                                {
                                    if (Obstacles[i] == switch1.Obstacles[a])
                                    {
                                        switch1.Obstacles.RemoveAt(a);
                                        removed = true;
                                    }
                                    break;
                                }
                            case SwitchType.inverse:
                            case SwitchType.eleDoor:
                            case SwitchType.cSwitch:
                                {
                                    if (Obstacles[actualIndex2[i]] == switch1.Obstacles[a])
                                    {
                                        switch1.Obstacles.RemoveAt(a);
                                        removed = true;
                                    }
                                    break;
                                }
                            default:
                                break;
                        }

                        if (removed)
                        {
                            break;
                        }
                    }

                    #endregion
                }
            }
        }
        #endregion
        #region enemy menu
        private void setSelectionEnemy()
        {
            clicked = true;
            switch (selectedIndex)
            {
                case 0: //Knife
                    {
                        setShowStage(9, 9);
                        enemyShow = new Knife(game, spriteBatch, stageShow, (float) 3/9,2,-4, 3, 1,1,1);
                        enemyShow.setStats(new Object[]{3, 6, true, ShotType.Normal, 4, false, true, 400});
                        game.Components.Add(enemyShow);
                        enemyShow.setAimLoc(aimLocShow);
                        enemyShow.trigerAlert(0);

                        types = new int[12];
                        defaultSetEnemy(1, null, null);
                        types[4] = 1; //Shots
                        types[5] = 1; //Shot Disperse
                        types[6] = 2; //Start Right
                        types[7] = 1; //Shot Type
                        types[8] = 1; //Move Limit
                        types[9] = 2; //MSG Mode
                        types[10] = 2; //Blast Mode
                        types[11] = 1; //MSG Interval
                        setBoxes(types);

                        selectionBoolValue[0] = true;
                        selectionBoolValue[2] = true;

                        selectedSize = new Vector2(1, 1);
                        break;
                    }
                case 1: //Bat
                    {
                        setShowStage(9, 9);
                        enemyShow = new Bat(game, spriteBatch, stageShow, (float)3 / 9, 0, 0, 1, 1, 1, 1);
                        enemyShow.setStats(new Object[]{5,AttackType.Swoop,SplitType.None});
                        game.Components.Add(enemyShow);
                        enemyShow.setAimLoc(aimLocShow);
                        enemyShow.trigerAlert(0);

                        types = new int[7];
                        defaultSetEnemy(1, null, null);
                        types[4] = 1; //Move limit
                        types[5] = 1; //Attack Type
                        types[6] = 1; //Split Type
                        setBoxes(types);

                        selectedSize = new Vector2(1, 1);
                        break;
                    }
                default:
                    break;
            }
        }
        private void drawSelectionEnemy()
        {
            switch (selectedIndex)
            {
                case 0: //Knife
                    {
                        Knife knife = (Knife)enemyShow;

                        String[] variables = new String[12];
                        defaultSetEnemy(2, variables, knife);
                        variables[4] = "Shots: " + knife.Shots;
                        variables[5] = "Disperse: " + knife.ShotDisperse;
                        variables[6] = "Start Right";
                        variables[7] = "Type: " + knife.ShotType;
                        variables[8] = "Move: " + knife.MoveLimit;
                        variables[9] = "MSG Mode";
                        variables[10] = "Blast Mode";
                        variables[11] = "MSG int: " + knife.MsgInterval;
                        drawBoxes(variables);


                        break;
                    }
                case 1: //Bat
                    {
                        Bat bat = (Bat)enemyShow;

                        String[] variables = new String[7];
                        defaultSetEnemy(2, variables, bat);
                        variables[4] = "Move: " + bat.MoveLimit;
                        variables[5] = "Attack: " + bat.AttackType;
                        variables[6] = "Split: " + bat.SplitType;
                        drawBoxes(variables);

                        break;
                    }
                default:
                    break;
            }
        }
        private void menuSelectionEnemy()
        {
            defaultSelection = false;
            switch (selectedIndex)
            {
                case 0: //Knife
                    {
                        #region Knife
                        Knife knife = (Knife)enemyShow;

                        defaultSetEnemy(3, null, null);
                        if (defaultSelection)
                        {
                            Object[] tempStats = enemyShow.EnemyStats;
                            enemyShow = new Knife(game, spriteBatch, stageShow,
                                    enemyShow.Scale, enemyShow.XGrid, enemyShow.YGrid,
                                    enemyShow.HP1, enemyShow.Damage, enemyShow.Defence, enemyShow.LootLevel);
                            enemyShow.setStats(tempStats);
                            game.Components.Add(enemyShow);
                        }
                        

                        #region Shots
                        if (selectRec.Intersects(selectionUp[4]))
                        {
                            enemyShow.Dispose();

                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid, 
                                knife.HP1, knife.Damage, knife.Defence,knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots + 1, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[4]))
                        {
                            enemyShow.Dispose();
                            if (knife.Shots > 1)
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                 knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots - 1, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            else
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region Disperse
                        if (selectRec.Intersects(selectionUp[5]))
                        {
                            enemyShow.Dispose();

                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                 knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse +1, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[5]))
                        {
                            enemyShow.Dispose();
                            if (knife.ShotDisperse > 1)
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse - 1, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            else
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region ShotType
                        if (selectRec.Intersects(selectionUp[6]))
                        {
                            enemyShow.Dispose();
                            if ((int)knife.ShotType < 1)
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, (ShotType)((int)knife.ShotType + 1), 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            else
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[6]))
                        {
                            enemyShow.Dispose();
                            if ((int) knife.ShotType > 0)
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, (ShotType)((int)knife.ShotType - 1), 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            else
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region Move
                        if (selectRec.Intersects(selectionUp[7]))
                        {
                            enemyShow.Dispose();
                            stageShow.Dispose();

                            int yShow = knife.MoveLimit + 6;
                            if (IsOdd(knife.MoveLimit + 6))
                            {
                                yShow--;
                            }
                            yShow /= -2;

                            int xShow = 2;
                            if (!knife.StartRight)
                            {
                                xShow = knife.MoveLimit + 3;
                            }

                            setShowStage(knife.MoveLimit + 6, knife.MoveLimit + 6);


                            enemyShow = new Knife(game, spriteBatch, stageShow,  (float)3 / (knife.MoveLimit + 6), xShow, yShow,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit+ 1, knife.Msg, knife.Blast, knife.MsgInterval});

                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[7]))
                        {
                            enemyShow.Dispose();
                            stageShow.Dispose();

                            if (knife.MoveLimit > 0)
                            {
                                int yShow = knife.MoveLimit + 4;
                                if (IsOdd(knife.MoveLimit + 4))
                                {
                                    yShow--;
                                }
                                yShow /= -2;

                                int xShow = 2;
                                if (!knife.StartRight)
                                {
                                    xShow = knife.MoveLimit + 1;
                                }

                                setShowStage(knife.MoveLimit + 4, knife.MoveLimit + 4);

                                enemyShow = new Knife(game, spriteBatch, stageShow, (float)3 / (knife.MoveLimit + 4), xShow, yShow,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit - 1, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            else
                            {
                                setShowStage(knife.MoveLimit + 5, knife.MoveLimit + 5);

                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                 knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region MSG int
                        if (selectRec.Intersects(selectionUp[8]))
                        {
                            enemyShow.Dispose();

                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval + 100});
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[8]))
                        {
                            enemyShow.Dispose();
                            if (knife.MsgInterval > 100)
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval - 100});
                            }
                            else
                            {
                                enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                 knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                                enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion

                        #region StartRight
                        if (selectRec.Intersects(selectionBool[0]))
                        {
                            enemyShow.Dispose();
                            int xShow = 2;
                            if (selectionBoolValue[0])
                            {
                                selectionBoolValue[0] = false;
                                xShow = knife.MoveLimit + 2;
                            }
                            else
                            {
                                selectionBoolValue[0] = true;
                            }


                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, xShow, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, selectionBoolValue[0], knife.ShotType, 
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region MSG
                        if (selectRec.Intersects(selectionBool[1]))
                        {
                            enemyShow.Dispose();
                            if (selectionBoolValue[1])
                            {
                                selectionBoolValue[1] = false;
                            }
                            else
                            {
                                selectionBoolValue[1] = true;
                            }

                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, selectionBoolValue[1], knife.Blast, knife.MsgInterval});
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region Blast
                        if (selectRec.Intersects(selectionBool[2]))
                        {
                            enemyShow.Dispose();
                            if (selectionBoolValue[2])
                            {
                                selectionBoolValue[2] = false;
                            }
                            else
                            {
                                selectionBoolValue[2] = true;
                            }


                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid,
                                knife.HP1, knife.Damage, knife.Defence, knife.LootLevel);
                            enemyShow.setStats(new Object[]{
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType, 
                                knife.MoveLimit, knife.Msg,selectionBoolValue[2], knife.MsgInterval});
                            game.Components.Add(enemyShow);
                        }
                        #endregion

                        enemyShow.setAimLoc(aimLocShow);
                        enemyShow.trigerAlert(0);
                        #endregion
                        break;
                    }
                case 1: //Bat
                    {
                        Bat bat = (Bat)enemyShow;

                        defaultSetEnemy(3, null, null);
                        if (defaultSelection)
                        {
                            Object[] tempStats = enemyShow.EnemyStats;
                            enemyShow = new Bat(game, spriteBatch, stageShow,
                                    enemyShow.Scale, enemyShow.XGrid, enemyShow.YGrid,
                                    enemyShow.HP1, enemyShow.Damage, enemyShow.Defence, enemyShow.LootLevel);
                            enemyShow.setStats(tempStats);
                            game.Components.Add(enemyShow);
                        }

                        #region MoveLimit
                        if (selectRec.Intersects(selectionUp[4]))
                        {
                            enemyShow.Dispose();

                            enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale,  bat.XGrid, bat.YGrid, 
                                bat.HP1, bat.Damage,bat.Defence,bat.LootLevel);
                            enemyShow.setStats(new Object[]{bat.MoveLimit + 1, bat.AttackType, bat.SplitType});
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[4]))
                        {
                            enemyShow.Dispose();
                            if (bat.MoveLimit > 1)
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit - 1, bat.AttackType, bat.SplitType });
                            }
                            else
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, bat.SplitType });
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region AttackType
                        if (selectRec.Intersects(selectionUp[5]))
                        {
                            enemyShow.Dispose();
                            if ((int)bat.AttackType < 2)
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                               bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, (AttackType)((int)bat.AttackType + 1), bat.SplitType });
                            }
                            else
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, bat.SplitType });
                            }
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[5]))
                        {
                            enemyShow.Dispose();
                            if ((int)bat.AttackType > 0)
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, (AttackType)((int)bat.AttackType - 1), bat.SplitType });
                            }
                            else
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, bat.SplitType });
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion
                        #region SplitType
                        if (selectRec.Intersects(selectionUp[6]))
                        {
                            enemyShow.Dispose();
                            if ((int)bat.SplitType < 3)
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, (SplitType)((int)bat.SplitType + 1) });
                            }
                            else
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, bat.SplitType });
                            }
                            game.Components.Add(enemyShow);
                        }
                        if (selectRec.Intersects(selectionDown[6]))
                        {
                            enemyShow.Dispose();
                            if ((int)bat.SplitType > 0)
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                 bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, (SplitType)((int)bat.SplitType - 1) });
                            }
                            else
                            {
                                enemyShow = new Bat(game, spriteBatch, stageShow, bat.Scale, bat.XGrid, bat.YGrid,
                                bat.HP1, bat.Damage, bat.Defence, bat.LootLevel);
                                enemyShow.setStats(new Object[] { bat.MoveLimit, bat.AttackType, bat.SplitType });
                            }
                            game.Components.Add(enemyShow);
                        }
                        #endregion

                        enemyShow.setAimLoc(aimLocShow);
                        enemyShow.trigerAlert(0);
                        break;
                    }
                default:
                    break;
            }
        }
        private void defaultSetEnemy(int setState, String[] record, EnemyBase enemy)
        {
            switch (setState)
            {
                case 1:
                    {
                        types[0] = 1; //HP
                        types[1] = 1; //Damage
                        types[2] = 1; //Defence
                        types[3] = 1; //Loot Level
                        break;
                    }
                case 2:
                    {
                        record[0] = "HP: " + enemy.HP1;
                        record[1] = "Damage: " + enemy.Damage;
                        record[2] = "Defence: " + enemy.Defence;
                        record[3] = "Loot: " + enemy.LootLevel;
                        break;
                    }
                case 3:
                    {
                        EnemyBase newEnemy = enemyShow;
                        #region HP
                        if (selectRec.Intersects(selectionUp[0]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();

                            enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1 + 1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel);
                            enemyShow.setStats(newEnemy.EnemyStats);
                        }
                        if (selectRec.Intersects(selectionDown[0]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();
                            if (newEnemy.HP1 > 1)
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1 - 1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                            else
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                        }
                        #endregion
                        #region Damage
                        if (selectRec.Intersects(selectionUp[1]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();

                            enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage + 1, newEnemy.Defence, newEnemy.LootLevel);
                            enemyShow.setStats(newEnemy.EnemyStats);
                        }
                        if (selectRec.Intersects(selectionDown[1]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();
                            if (newEnemy.Damage > 1)
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage - 1, newEnemy.Defence, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                            else
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                 newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                 newEnemy.HP1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                        }
                        #endregion
                        #region Defence
                        if (selectRec.Intersects(selectionUp[2]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();

                            enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                 newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                 newEnemy.HP1, newEnemy.Damage, newEnemy.Defence + 1, newEnemy.LootLevel);
                            enemyShow.setStats(newEnemy.EnemyStats);
                        }
                        if (selectRec.Intersects(selectionDown[2]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();
                            if (newEnemy.Defence > 1)
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage, newEnemy.Defence - 1, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                            else
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                        }
                        #endregion
                        #region Loot
                        if (selectRec.Intersects(selectionUp[3]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();

                            enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel + 1);
                            enemyShow.setStats(newEnemy.EnemyStats);
                        }
                        if (selectRec.Intersects(selectionDown[3]))
                        {
                            defaultSelection = true;
                            enemyShow.Dispose();
                            if (newEnemy.LootLevel > 1)
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel - 1);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                            else
                            {
                                enemyShow = new EnemyBase(game, spriteBatch, stageShow,
                                newEnemy.Scale, newEnemy.XGrid, newEnemy.YGrid,
                                newEnemy.HP1, newEnemy.Damage, newEnemy.Defence, newEnemy.LootLevel);
                                enemyShow.setStats(newEnemy.EnemyStats);
                            }
                        }
                        #endregion
                        break;
                    }
                case 4:
                    {
                        record[0] = enemy.GetType().ToString();
                        record[1] = enemy.XGrid.ToString();
                        record[2] = enemy.YGrid.ToString();
                        record[3] = enemy.HP1.ToString();
                        record[4] = enemy.Damage.ToString();
                        record[5] = enemy.Defence.ToString();
                        record[6] = enemy.LootLevel.ToString();
                        break;
                    }
                default:
                    break;
            }
        }
        private void addEnemy()
        {
            bool free = true;
            for (int i = 0; i < enemies.Count; i++)
            {
                if (!enemies[i].checkEnemy(clickVectors[0], selectedSize))
                {
                    free = false;
                    break;
                }
            }

            if (free)
            {
                switch (selectedIndex)
                {
                    case 0:
                        {
                            Knife showKnife = (Knife)enemyShow;

                            Knife knife = new Knife(game, spriteBatch, levelStage,obstacles, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                enemyShow.HP1, enemyShow.Damage, enemyShow.Defence, enemyShow.LootLevel);
                            knife.setStats(new Object[] { showKnife.Shots, showKnife.ShotDisperse, showKnife.StartRight, 
                                showKnife.ShotType, showKnife.MoveLimit, showKnife.Msg, showKnife.Blast, showKnife.MsgInterval });

                            enemies.Add(knife);
                            break;
                        }
                    case 1:
                        {
                            Bat showBat = (Bat)enemyShow;

                            Bat bat = new Bat(game, spriteBatch, levelStage, obstacles, (int)clickVectors[0].X, (int)clickVectors[0].Y,
                                enemyShow.HP1, enemyShow.Damage, enemyShow.Defence, enemyShow.LootLevel);
                            bat.setStats(new Object[] { showBat.MoveLimit, showBat.AttackType, showBat.SplitType });

                            enemies.Add(bat);
                            break;
                        }
                    default:
                        break;
                }
                refreshWorkspace();
            }
        }
        private void refreshEnemy()
        {
            if (!enemyActive)
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    enemies[i].setAllowControls(false);
                }
            }

            if (enemyShow != null)
            {
                enemyShow.Dispose();
                stageShow.Dispose();

                switch (selectedIndex)
                {
                    case 0:
                        {
                            Knife knife = (Knife)enemyShow;

                            setShowStage(knife.MoveLimit + 5, knife.MoveLimit + 5);

                            enemyShow = new Knife(game, spriteBatch, stageShow, knife.Scale, knife.XGrid, knife.YGrid, 
                                knife.HP1, knife.Damage, knife.Defence,knife.LootLevel);

                            enemyShow.setStats(new Object[]{    
                                knife.Shots, knife.ShotDisperse, knife.StartRight, knife.ShotType,
                                knife.MoveLimit, knife.Msg, knife.Blast, knife.MsgInterval});
                            game.Components.Add(enemyShow);

                            enemyShow.setAimLoc(aimLocShow);
                            enemyShow.trigerAlert(0);
                            break;
                        }
                    case 1:
                        {
                            Bat bat = (Bat)enemyShow;

                            setShowStage(9, 9);

                            enemyShow = new Bat(game, spriteBatch, stageShow,bat.Scale, bat.XGrid,bat.YGrid, 
                                bat.HP1, bat.Damage, bat.Defence,bat.LootLevel);
                            enemyShow.setStats(new Object[]{bat.MoveLimit, bat.AttackType, bat.SplitType});
                            game.Components.Add(enemyShow);

                            enemyShow.setAimLoc(aimLocShow);
                            enemyShow.trigerAlert(0);
                            break;
                        }
                    default:
                        break;
                }
            }
        }
        private void setShowStage(int width, int height)
        {
            stageShow = new Stage(game, spriteBatch, (float)3/width);

            for (int i = -1; i < width + 1; i++)
            {
                stageShow.setTile(0, i, 1);
                stageShow.setTile(0, i, -height);
            }
            for (int i = 0; i > -height; i--)
            {
                stageShow.setTile(2, -1, i);
                stageShow.setTile(2, width, i);
            }

            aimLocShow = new Vector2((float)(width * 40)/2, (height - 1) * 40);

            game.Components.Add(stageShow);
        }
        #endregion
        #region draw and refresh
        private void setBoxes(int[] types)
        {
            for (int i = 0; i < types.Length; i++)
            {
                if (types[i] == 1)
                {
                    selectionUp.Add(new Rectangle(740, 240 + (30 * i), 20, 9));
                    selectionDown.Add(new Rectangle(740, 251 + (30 * i), 20, 9));
                }
                else if (types[i] == 2)
                {
                    selectionBool.Add(new Rectangle(740, 240 + (30 * i), 20, 20));
                    selectionBoolValue.Add(false);
                }
                else if (types[i] == 3)
                {
                    selectionButton.Add(new Rectangle(640, 240 + (30 * i), 120, 20));
                    selectionButtonValue.Add(false);
                }
            }

        }
        private void drawBoxes(String[] variables)
        {
            int counter1 = 0;
            int counter2 = 0;
            int counter3 = 0;

            for (int i = 0; i < types.Length; i++)
            {
                if (types[i] == 1)
                {
                    spriteBatch.Draw(dot, selectionUp[counter1], Color.DarkCyan);
                    spriteBatch.Draw(dot, selectionDown[counter1], Color.DarkCyan);
                    counter1++;
                }
                else if (types[i] == 2)
                {
                    if (selectionBoolValue[counter2])
                    {
                        spriteBatch.Draw(dot, selectionBool[counter2], Color.Red);
                    }
                    else
                    {
                        spriteBatch.Draw(dot, selectionBool[counter2], Color.DarkCyan);
                    }
                    counter2++;
                }
                else if (types[i] == 3)
                {
                    if (selectionButtonValue[counter3])
                    {
                        spriteBatch.Draw(dot, selectionButton[counter3], Color.Red);
                    }
                    else
                    {
                        spriteBatch.Draw(dot, selectionButton[counter3], Color.DarkCyan);
                    }
                    counter3++;
                }

                /////////////////

                if (types[i] != 3)
                {
                    spriteBatch.Draw(dot, new Rectangle(640, 240 + (30 * i), 98, 20), Color.DarkCyan);
                }
                spriteBatch.DrawString(baseFont, variables[i], new Vector2(645, 241 + (30 * i)), Color.White,
                    0, new Vector2(), 0.7f, SpriteEffects.None, 0);
            }
        }
        private void refreshWorkspace()
        {
            for (int i = 0; i < interactables.Count; i++)
            {
                if (game.Components.Contains(interactables[i]))
                {
                    game.Components.Remove(interactables[i]);
                }
            }
            for (int i = 0; i < Obstacles.Count; i++)
            {
                if (game.Components.Contains(Obstacles[i]))
                {
                    game.Components.Remove(Obstacles[i]);
                }
            }
            for (int i = 0; i < enemies.Count; i++)
            {
                if (game.Components.Contains(enemies[i]))
                {
                    game.Components.Remove(enemies[i]);
                }
            }

            game.Components.Remove(player);
            game.Components.Remove(hud);
            game.Components.Remove(this);
            game.Components.Add(this);

            refreshObstacle();
            refreshEnemy();
            game.Components.Add(player);
            game.Components.Add(hud);
        }
        private void drawHelp()
        {
            spriteBatch.Draw(dot, new Rectangle(0, 0, 800, 600), Color.Black);

            spriteBatch.DrawString(baseFont, "Build Controls:", new Vector2(30, 30), Color.White);
            spriteBatch.DrawString(baseFont, "View Controls:", new Vector2(30, 140), Color.White);
            spriteBatch.DrawString(baseFont, "Common Controls:", new Vector2(30, 290), Color.White);

            List<String> buildControls = new List<String>();
            List<String> viewControls = new List<String>();
            List<String> commonControls = new List<String>();

            buildControls.Add("WASD: Move Camera.");
            buildControls.Add("R: Go to View Mode.");
            buildControls.Add("E: Hide side-bar.");

            viewControls.Add("Click and Drag: Move Camera.");
            viewControls.Add("R: Go to Build Mode.");
            viewControls.Add("Scroll Wheel: Zoom in/out.");
            viewControls.Add("Q: Reset Zoom.");
            viewControls.Add("Note: Zoom must be 1 to go to Build Mode.");

            commonControls.Add("Ctrl-S: Save.");
            commonControls.Add("Ctrl-D: Load.");
            commonControls.Add("Ctrl-C: Compile.");
            commonControls.Add("1: Toggle Flying/Phase.");
            commonControls.Add("2: Toggle Camera Follow.");

            for (int i = 0; i < buildControls.Count; i++)
            {
                spriteBatch.DrawString(baseFont, buildControls[i], new Vector2(30, 50 + (i*20)), Color.White);
            }
            for (int i = 0; i < viewControls.Count; i++)
            {
                spriteBatch.DrawString(baseFont, viewControls[i], new Vector2(30, 160 + (i * 20)), Color.White);
            }
            for (int i = 0; i < commonControls.Count; i++)
            {
                spriteBatch.DrawString(baseFont, commonControls[i], new Vector2(30, 310 + (i * 20)), Color.White);
            }
        }
        private void drawStats()
        {
            spriteBatch.Draw(dot, new Rectangle(0, 0, 800, 600), Color.Black);

            spriteBatch.DrawString(baseFont, "Stat Level:", new Vector2(30, 230), Color.White);
            spriteBatch.DrawString(baseFont, "Stat Value:", new Vector2(430, 230), Color.White);
            spriteBatch.DrawString(baseFont, "Other:", new Vector2(30, 490), Color.White);

            List<String> mainStats = new List<String>();
            List<String> secondaryStats = new List<String>();
            List<String> otherStats = new List<String>();

            mainStats.Add("HP: " + stats.StatLevel[(int)statName.HP] + " + " + stats.BoostLevel[(int)statName.HP]);
            mainStats.Add("MP: " + stats.StatLevel[(int)statName.MP] + " + " + stats.BoostLevel[(int)statName.MP]);
            mainStats.Add("Att: " + stats.StatLevel[(int)statName.Attack] + " + " + stats.BoostLevel[(int)statName.Attack]);
            mainStats.Add("Def: " + stats.StatLevel[(int)statName.Defence] + " + " + stats.BoostLevel[(int)statName.Defence]);
            mainStats.Add("Luck: " + stats.StatLevel[(int)statName.Luck] + " + " + stats.BoostLevel[(int)statName.Luck]);
            mainStats.Add("HP regen: " + stats.StatLevel[(int)statName.HPregen] + " + " + stats.BoostLevel[(int)statName.HPregen]);
            mainStats.Add("MP regen: " + stats.StatLevel[(int)statName.MPregen] + " + " + stats.BoostLevel[(int)statName.MPregen]);
            mainStats.Add("Charge: " + stats.StatLevel[(int)statName.ChargeTime] + " + " + stats.BoostLevel[(int)statName.ChargeTime]);
            mainStats.Add("Invuln: " + stats.StatLevel[(int)statName.InvTime] + " + " + stats.BoostLevel[(int)statName.InvTime]);
            mainStats.Add("Cluster: " + stats.StatLevel[(int)statName.Cluster] + " + " + stats.BoostLevel[(int)statName.Cluster]);


            secondaryStats.Add("HP: " + stats.StatValue[(int)statName.HP] + "(+" + stats.BoostValue[(int)statName.HP] + ")");
            secondaryStats.Add("MP: " + stats.StatValue[(int)statName.MP] + "(+" + stats.BoostValue[(int)statName.MP] + ")");
            secondaryStats.Add("Att: " + stats.StatValue[(int)statName.Attack] + "(+" + stats.BoostValue[(int)statName.Attack] + "+" + stats.PriestessValue + ")");
            secondaryStats.Add("Def: " + stats.StatValue[(int)statName.Defence] + "(+" + stats.BoostValue[(int)statName.Defence] + ")");
            secondaryStats.Add("Luck: " + stats.StatValue[(int)statName.Luck] + "(+" + stats.BoostValue[(int)statName.Luck] + ")");
            secondaryStats.Add("HP regen: " + stats.StatValue[(int)statName.HPregen] + "(+" + stats.BoostValue[(int)statName.HPregen] + ")");
            secondaryStats.Add("MP regen: " + stats.StatValue[(int)statName.MPregen] + "(+" + stats.BoostValue[(int)statName.MPregen] + ")");
            secondaryStats.Add("Charge: " + stats.StatValue[(int)statName.ChargeTime] + "(+" + stats.BoostValue[(int)statName.ChargeTime] + ")");
            secondaryStats.Add("Invuln: " + stats.StatValue[(int)statName.InvTime] + "(+" + stats.BoostValue[(int)statName.InvTime] + ")");
            secondaryStats.Add("Cluster: " + stats.StatValue[(int)statName.Cluster] + "(+" + stats.BoostValue[(int)statName.Cluster] + ")");

            otherStats.Add("Crystals: " + stats.Crystals);

            for (int i = 0; i < mainStats.Count; i++)
            {
                spriteBatch.DrawString(baseFont, mainStats[i], new Vector2(30, 250 + (i * 20)), Color.White);
            }
            for (int i = 0; i < secondaryStats.Count; i++)
            {
                spriteBatch.DrawString(baseFont, secondaryStats[i], new Vector2(430, 250 + (i * 20)), Color.White);
            }
            for (int i = 0; i < otherStats.Count; i++)
            {
                spriteBatch.DrawString(baseFont, otherStats[i], new Vector2(30, 510 + (i * 20)), Color.White);
            }
        }
        #endregion
        #region input and output
        private void Save()
        {
            try
            {
                SaveFileDialog save = new SaveFileDialog();
                save.InitialDirectory = Directory.GetParent(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                save.Title = "Choose where to save.";
                save.Filter = "Xml Files| *.xml";
                String SavePath;

                if (save.ShowDialog() == DialogResult.OK)
                {
                    SavePath = save.FileName;
                    List<List<String[]>> SaveFile = new List<List<String[]>>();

                    #region Stage
                    List<String[]> tileString = new List<String[]>();
                    for (int i = 0; i < levelStage.Tiles.Count; i++)
                    {
                        String[] record = new String[3];
                        record[0] = levelStage.Tiles[i].Frame.ToString();
                        record[1] = (levelStage.Tiles[i].TileLocation.X / 40).ToString();
                        record[2] = (levelStage.Tiles[i].TileLocation.Y / -40).ToString();
                        tileString.Add(record);
                    }

                    List<String[]> borderTileString = new List<String[]>();
                    for (int i = 0; i < levelStage.BorderTiles.Count; i++)
                    {
                        String[] record = new String[3];
                        record[0] = levelStage.BorderTiles[i].Frame.ToString();
                        record[1] = (levelStage.BorderTiles[i].TileLocation.X / 40).ToString();
                        record[2] = (levelStage.BorderTiles[i].TileLocation.Y / -40).ToString();
                        borderTileString.Add(record);
                    }

                    List<String[]> tileBGString = new List<String[]>();
                    for (int i = 0; i < levelStage.BGtiles1.Count; i++)
                    {
                        String[] record = new String[3];
                        record[0] = levelStage.BGtiles1[i].Frame.ToString();
                        record[1] = (levelStage.BGtiles1[i].TileLocation.X / 40).ToString();
                        record[2] = (levelStage.BGtiles1[i].TileLocation.Y / -40).ToString();
                        tileBGString.Add(record);
                    }

                    List<String[]> decorationString = new List<String[]>();
                    for (int i = 0; i < levelStage.Decorations.Count; i++)
                    {
                        String[] record = new String[3];
                        record[0] = levelStage.Decorations[i].DecorationName;
                        record[1] = (levelStage.Decorations[i].SpritePosition.X / 40).ToString();
                        record[2] = (levelStage.Decorations[i].SpritePosition.Y / -40).ToString();
                        decorationString.Add(record);
                    }
                    #endregion
                    #region Interactables
                    List<String[]> interactableString = new List<String[]>();
                    for (int i = 0; i < interactables.Count; i++)
                    {
                        String[] record = new String[0];
                        if (interactables[i].GetType() == typeof(Door))
                        {
                            Door door = (Door)interactables[i];
                            record = new String[3];
                            record[0] = interactables[i].GetType().ToString();
                            record[1] = door.XGrid.ToString();
                            record[2] = door.YGrid.ToString();
                        }
                        interactableString.Add(record);
                    }
                    #endregion
                    #region Obstacles
                    List<String[]> obstacleString = new List<String[]>();
                    for (int i = 0; i < Obstacles.Count; i++)
                    {
                        String[] record = new String[0];
                        if (Obstacles[i].GetType() == typeof(Elevator))
                        {
                            Elevator elevator = (Elevator)Obstacles[i];
                            record = new String[8];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = elevator.XGrid.ToString();
                            record[2] = elevator.YGrid.ToString();
                            record[3] = elevator.Size.X.ToString();
                            record[4] = elevator.Size.Y.ToString();
                            record[5] = elevator.Open.ToString();
                            if (elevator.Stops != null)
                            {
                                record[6] = string.Join(",", elevator.Stops);
                            }
                            else
                            {
                                record[6] = "null";
                            }
                            record[7] = elevator.FlipBase.ToString();
                        }
                        else if (Obstacles[i].GetType() == typeof(Light))
                        {
                            Light light = (Light)Obstacles[i];
                            record = new String[5];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = light.XGrid.ToString();
                            record[2] = light.YGrid.ToString();
                            record[3] = i.ToString();
                            int doorIndex = 0;
                            for (int a = 0; a < Obstacles.Count; a++)
                            {
                                if (Obstacles[a] == light.CurrentDoor)
                                {
                                    doorIndex = a;
                                    break;
                                }
                            }
                            record[4] = doorIndex.ToString();
                        }
                        else if (Obstacles[i].GetType() == typeof(Platform))
                        {
                            Platform platform = (Platform)Obstacles[i];
                            if (platform.PlatformType == PlatformType.elevatorCieling ||
                                platform.PlatformType == PlatformType.elevatorFloor)
                            {
                                continue;
                            }
                            record = new String[7];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = platform.XGrid.ToString();
                            record[2] = platform.YGrid.ToString();
                            record[3] = platform.BlockWidth.ToString();
                            record[4] = ((int)platform.PlatformType).ToString();
                            record[5] = platform.Move.ToString();
                            record[6] = ((int)platform.Dir).ToString();
                        }
                        else if (Obstacles[i].GetType() == typeof(SlideDoor))
                        {
                            SlideDoor slideDoor = (SlideDoor)Obstacles[i];
                            if (slideDoor.Elevator)
                            {
                                continue;
                            }
                            record = new String[7];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = slideDoor.XGrid.ToString();
                            record[2] = slideDoor.YGrid.ToString();
                            record[3] = slideDoor.Size.ToString();
                            record[4] = slideDoor.OpenDown.ToString();
                            record[5] = slideDoor.Vertical.ToString();
                            record[6] = slideDoor.StartOpen.ToString();
                        }
                        else if (Obstacles[i].GetType() == typeof(Switch))
                        {
                            Switch switch1 = (Switch)Obstacles[i];
                            if (switch1.SwitchType == SwitchType.elevator)
                            {
                                continue;
                            }
                            record = new String[9];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = switch1.XGrid.ToString();
                            record[2] = switch1.YGrid.ToString();
                            record[3] = ((int)switch1.Orientation).ToString();
                            record[4] = ((int)switch1.SwitchType).ToString();
                            record[5] = switch1.PressNum.ToString();
                            record[6] = switch1.OnePress.ToString();
                            record[7] = i.ToString();
                            int[] indexes = new int[switch1.Obstacles.Count];
                            for (int a = 0; a < switch1.Obstacles.Count; a++)
                            {
                                for (int b = 0; b < Obstacles.Count; b++)
                                {
                                    if (switch1.Obstacles[a] == Obstacles[b])
                                    {
                                        indexes[a] = b;
                                        break;
                                    }
                                }
                            }

                            if (indexes != null)
                            {
                                record[8] = string.Join(",", indexes);
                            }
                            else
                            {
                                record[8] = "null";
                            }
                        }
                        else if (Obstacles[i].GetType() == typeof(Shelf))
                        {
                            Shelf shelf = (Shelf)Obstacles[i];

                            record = new String[4];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = shelf.XGrid.ToString();
                            record[2] = shelf.YGrid.ToString();
                            record[3] = shelf.Size.ToString();
                        }
                        else if (Obstacles[i].GetType() == typeof(DBlock))
                        {
                            DBlock dBlock = (DBlock)Obstacles[i];

                            record = new String[5];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = dBlock.XGrid.ToString();
                            record[2] = dBlock.YGrid.ToString();
                            record[3] = dBlock.BlockWidth.ToString();
                            if (dBlock.Intervals != null)
                            {
                                record[4] = string.Join(",", dBlock.Intervals);
                            }
                            else
                            {
                                record[4] = "null";
                            }
                        }
                        else if (Obstacles[i].GetType() == typeof(IceBlock))
                        {
                            IceBlock iceBlock = (IceBlock)Obstacles[i];

                            record = new String[3];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = iceBlock.XGrid.ToString();
                            record[2] = iceBlock.YGrid.ToString();
                        }
                        else if (Obstacles[i].GetType() == typeof(Ladder))
                        {
                            Ladder ladder = (Ladder)Obstacles[i];

                            record = new String[4];
                            record[0] = Obstacles[i].GetType().ToString();
                            record[1] = ladder.XGrid.ToString();
                            record[2] = ladder.YGrid.ToString();
                            record[3] = ladder.Size.ToString();
                        }
                        obstacleString.Add(record);
                    }
    
                    #endregion
                    #region Enemies
                    List<String[]> enemyString = new List<String[]>();
                    for (int i = 0; i < enemies.Count; i++)
                    {
                        String[] record = new String[0];

                        if (enemies[i].GetType() == typeof(Knife))
                        {
                            Knife knife = (Knife)enemies[i];
                            record = new String[15];
                            defaultSetEnemy(4, record, enemies[i]);
                            record[7] = knife.Shots.ToString();
                            record[8] = knife.ShotDisperse.ToString();
                            record[9] = knife.StartRight.ToString();
                            record[10] = ((int)knife.ShotType).ToString();
                            record[11] = knife.MoveLimit.ToString();
                            record[12] = knife.Msg.ToString();
                            record[13] = knife.Blast.ToString();
                            record[14] = knife.MsgInterval.ToString();
                        }
                        else if (enemies[i].GetType() == typeof(Bat))
                        {
                            Bat bat = (Bat)enemies[i];
                            record = new String[10];
                            defaultSetEnemy(4, record, enemies[i]);
                            record[7] = bat.MoveLimit.ToString();
                            record[8] = ((int)bat.AttackType).ToString();
                            record[9] = ((int)bat.SplitType).ToString();
                        }
                        enemyString.Add(record);
                    }
                    #endregion

                    SaveFile.Add(tileString);
                    SaveFile.Add(borderTileString);
                    SaveFile.Add(tileBGString);
                    SaveFile.Add(decorationString);
                    SaveFile.Add(interactableString);
                    SaveFile.Add(obstacleString);
                    SaveFile.Add(enemyString);

                    Write(SaveFile, SavePath);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error!!");
            }
        }
        private void Load()
        {
            try
            {
                OpenFileDialog open = new OpenFileDialog();
                open.InitialDirectory = Directory.GetParent(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
                open.Title = "Select a file to open.";
                open.Filter = "Xml Files| *.xml";

                if (open.ShowDialog() == DialogResult.OK)
                {
                    List<List<String[]>> LoadFile = Read(open.FileName);
                    if (LoadFile != null)
                    {
                        List<String[]> tileString = LoadFile[0];
                        List<String[]> borderTileString = LoadFile[1];
                        List<String[]> tileBGString = LoadFile[2];
                        List<String[]> decorationString = LoadFile[3];
                        List<String[]> interactableString = LoadFile[4];
                        List<String[]> obstacleString = LoadFile[5];
                        List<String[]> enemyString = LoadFile[6];

                        List<int> lightIndex = new List<int>();
                        List<int> lightObstacleIndex = new List<int>();
                        List<int> switchIndex = new List<int>();
                        List<int[]> switchObstaclesIndex = new List<int[]>();

                        #region Stage
                        levelStage = new Stage(game, spriteBatch);
                        for (int i = 0; i < tileString.Count; i++)
                        {
                            levelStage.setTile(Convert.ToInt16(tileString[i][0]),
                                Convert.ToInt16(tileString[i][1]),
                                Convert.ToInt16(tileString[i][2]));
                        }
                        for (int i = 0; i < borderTileString.Count; i++)
                        {
                            levelStage.setBorderTile(Convert.ToInt16(borderTileString[i][0]),
                                Convert.ToInt16(borderTileString[i][1]),
                                Convert.ToInt16(borderTileString[i][2]));
                        }
                        for (int i = 0; i < tileBGString.Count; i++)
                        {
                            levelStage.setBGTile(Convert.ToInt16(tileBGString[i][0]),
                                Convert.ToInt16(tileBGString[i][1]),
                                Convert.ToInt16(tileBGString[i][2]));
                        }
                        for (int i = 0; i < decorationString.Count; i++)
                        {
                            levelStage.setDecoration(Convert.ToInt16(decorationString[i][1]),
                                Convert.ToInt16(decorationString[i][2]),
                                decorationString[i][0]);
                        }
                        #endregion
                        #region Interactables
                        for (int i = 0; i < interactableString.Count; i++)
                        {
                            if (interactableString[i][0] == typeof(Door).ToString())
                            {
                                interactables.Add(new Door(game, spriteBatch, levelStage,
                                    Convert.ToInt16(interactableString[i][1]),
                                    Convert.ToInt16(interactableString[i][2])));
                            }
                        }
                        #endregion
                        #region Obstacles
                        for (int i = 0; i < obstacleString.Count; i++)
                        {
                            if (obstacleString[i][0] == typeof(Elevator).ToString())
                            {
                                int[] stops = null;
                                if (obstacleString[i][6] != "null")
                                {
                                    stops = toIntArray(obstacleString[i][6]);
                                }

                                Obstacles.Add(new Elevator(game, spriteBatch, levelStage,
                                    new Vector2(Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2])),
                                    new Vector2(Convert.ToInt16(obstacleString[i][3]),
                                    Convert.ToInt16(obstacleString[i][4])),
                                    this,
                                    Convert.ToBoolean(obstacleString[i][5]),
                                    stops,
                                    Convert.ToBoolean(obstacleString[i][7])));
                            }
                            if (obstacleString[i][0] == typeof(Light).ToString())
                            {
                                Obstacles.Add(new Light(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]),
                                    null));
                                lightIndex.Add(Convert.ToInt16(obstacleString[i][3]));
                                lightObstacleIndex.Add(Convert.ToInt16(obstacleString[i][4]));
                            }
                            if (obstacleString[i][0] == typeof(Platform).ToString())
                            {
                                Obstacles.Add(new Platform(game, spriteBatch, levelStage, this,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]),
                                    Convert.ToInt16(obstacleString[i][3]),
                                    (PlatformType)Convert.ToInt16(obstacleString[i][4]),
                                    Convert.ToInt16(obstacleString[i][5]),
                                    (Direction)Convert.ToInt16(obstacleString[i][6]),
                                    false));
                            }
                            if (obstacleString[i][0] == typeof(SlideDoor).ToString())
                            {
                                Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]),
                                    Convert.ToInt16(obstacleString[i][3]),
                                    Convert.ToBoolean(obstacleString[i][4]),
                                    Convert.ToBoolean(obstacleString[i][5]),
                                    Convert.ToBoolean(obstacleString[i][6]),
                                    Color.White,
                                    false));
                            }
                            if (obstacleString[i][0] == typeof(Switch).ToString())
                            {
                                Obstacles.Add(new Switch(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]),
                                    (Direction)Convert.ToInt16(obstacleString[i][3]),
                                    (SwitchType)Convert.ToInt16(obstacleString[i][4]),
                                    Convert.ToInt16(obstacleString[i][5]),
                                    Convert.ToBoolean(obstacleString[i][6])));
                                switchIndex.Add(Convert.ToInt16(obstacleString[i][7]));
                                if (obstacleString[i][8] != "null")
                                {
                                    switchObstaclesIndex.Add(toIntArray(obstacleString[i][8]));
                                }
                                else
                                {
                                    switchObstaclesIndex.Add(new int[0]);
                                }
                            }
                            if (obstacleString[i][0] == typeof(Shelf).ToString())
                            {
                                Obstacles.Add(new Shelf(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]), 
                                    Convert.ToInt16(obstacleString[i][3]), this));
                            }
                            if (obstacleString[i][0] == typeof(DBlock).ToString())
                            {
                                int[] intervals = null;
                                if (obstacleString[i][4] != "null")
                                {
                                    intervals = toIntArray(obstacleString[i][4]);
                                }

                                Obstacles.Add(new DBlock(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]),
                                    Convert.ToInt16(obstacleString[i][3]), intervals));
                            }
                            if (obstacleString[i][0] == typeof(IceBlock).ToString())
                            {
                                Obstacles.Add(new IceBlock(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]), true));
                            }
                            if (obstacleString[i][0] == typeof(Ladder).ToString())
                            {
                                Obstacles.Add(new Ladder(game, spriteBatch, levelStage,
                                    Convert.ToInt16(obstacleString[i][1]),
                                    Convert.ToInt16(obstacleString[i][2]),
                                    Convert.ToInt16(obstacleString[i][3])));
                            }
                        }
                        #endregion
                        #region Enemies
                        for (int i = 0; i < enemyString.Count; i++)
                        {
                            if (enemyString[i][0] == typeof(Knife).ToString())
                            {
                                Knife addKnife = new Knife(game, spriteBatch, levelStage, obstacles,
                                    Convert.ToInt16(enemyString[i][1]),
                                    Convert.ToInt16(enemyString[i][2]),
                                    Convert.ToInt16(enemyString[i][3]),
                                    Convert.ToInt16(enemyString[i][4]),
                                    Convert.ToInt16(enemyString[i][5]),
                                    Convert.ToInt16(enemyString[i][6]));

                                addKnife.setStats(new Object[]{
                                    Convert.ToInt16(enemyString[i][7]),
                                    Convert.ToInt16(enemyString[i][8]),
                                    Convert.ToBoolean(enemyString[i][9]),
                                    (ShotType)Convert.ToInt16(enemyString[i][10]),
                                    Convert.ToInt16(enemyString[i][11]),
                                    Convert.ToBoolean(enemyString[i][12]),
                                    Convert.ToBoolean(enemyString[i][13]),
                                    Convert.ToInt16(enemyString[i][14])});

                                enemies.Add(addKnife);
                            }
                            else if (enemyString[i][0] == typeof(Bat).ToString())
                            {
                                Bat addBat = new Bat(game, spriteBatch, levelStage, obstacles,
                                    Convert.ToInt16(enemyString[i][1]),
                                    Convert.ToInt16(enemyString[i][2]),
                                    Convert.ToInt16(enemyString[i][3]),
                                    Convert.ToInt16(enemyString[i][4]),
                                    Convert.ToInt16(enemyString[i][5]),
                                    Convert.ToInt16(enemyString[i][6]));

                                addBat.setStats(new Object[]{
                                    Convert.ToInt16(enemyString[i][7]),
                                    (AttackType)Convert.ToInt16(enemyString[i][8]),
                                    (SplitType)Convert.ToInt16(enemyString[i][9])});

                                enemies.Add(addBat);
                            }
                        }
                        #endregion

                        for (int i = 0; i < lightIndex.Count; i++)
                        {
                            Light light = (Light)Obstacles[lightIndex[i]];
                            light.CurrentDoor = (SlideDoor) Obstacles[lightObstacleIndex[i]];
                        }
                        for (int i = 0; i < switchIndex.Count; i++)
                        {
                            Switch switch1 = (Switch)Obstacles[switchIndex[i]];
                            for (int a = 0; a < switchObstaclesIndex[i].Length; a++)
                            {
                                switch1.addObstacle(Obstacles[switchObstaclesIndex[i][a]]);
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Error!!");
            }
        }
        private void Compile()
        {
            List<String> lines = new List<string>();

            #region Stage
            lines.Add("protected override void setStage()");
            lines.Add("{");
            for (int i = 0; i < levelStage.Tiles.Count; i++)
            {
                lines.Add("levelStage.setTile(" +
                    levelStage.Tiles[i].Frame + "," +
                    (levelStage.Tiles[i].TileLocation.X / 40).ToString() + "," +
                    (levelStage.Tiles[i].TileLocation.Y / -40).ToString() + ");");
            }
            for (int i = 0; i < levelStage.BorderTiles.Count; i++)
            {
                lines.Add("levelStage.setBorderTile(" +
                    levelStage.BorderTiles[i].Frame + "," +
                    (levelStage.BorderTiles[i].TileLocation.X / 40).ToString() + "," +
                    (levelStage.BorderTiles[i].TileLocation.Y / -40).ToString() + ");");
            }
            for (int i = 0; i < levelStage.BGtiles1.Count; i++)
            {
                lines.Add("levelStage.setBGTile(" +
                    levelStage.BGtiles1[i].Frame + "," +
                    (levelStage.BGtiles1[i].TileLocation.X / 40).ToString() + "," +
                    (levelStage.BGtiles1[i].TileLocation.Y / -40).ToString() + ");");
            }
            for (int i = 0; i < levelStage.Decorations.Count; i++)
            {
                lines.Add("levelStage.setDecoration(" +
                    (levelStage.Decorations[i].SpritePosition.X / 40).ToString() + "," +
                    (levelStage.Decorations[i].SpritePosition.Y / -40).ToString() + ",\"" +
                    levelStage.Decorations[i].DecorationName + "\");");
            }
            lines.Add("base.setStage();");
            lines.Add("}");
            #endregion
            #region Interactable
            lines.Add("protected override void setInteractables()");
            lines.Add("{");
            for (int i = 0; i < interactables.Count; i++)
            {
                if (interactables[i].GetType() == typeof(Door))
                {
                    Door door = (Door)interactables[i];
                    lines.Add("interactables.Add(new Door(game, spriteBatch, levelStage," +
                        door.XGrid.ToString() + "," +
                        door.YGrid.ToString() + "));");
                }
            }
            lines.Add("base.setInteractables();");
            lines.Add("}");
            #endregion
            #region Obstacles
            lines.Add("protected override void setObstacles()");
            lines.Add("{");

            List<int> lightIndex = new List<int>();
            List<int> lightObstacleIndex = new List<int>();
            List<int> switchIndex = new List<int>();
            List<int[]> switchObstaclesIndex = new List<int[]>();
            for (int i = 0; i < Obstacles.Count; i++)
            {
                if (Obstacles[i].GetType() == typeof(Elevator))
                {
                    Elevator elevator = (Elevator)Obstacles[i];
                    String elevatorStops = "null";
                    if (elevator.Stops != null)
                    {
                        elevatorStops = "new int[] {" + string.Join(",", elevator.Stops) + "}";
                    }

                    lines.Add("Obstacles.Add(new Elevator(game, spriteBatch, levelStage,new Vector2(" +
                        elevator.XGrid.ToString() + "," +
                        elevator.YGrid.ToString() + "),new Vector2(" +
                        elevator.Size.X.ToString() + "," +
                        elevator.Size.Y.ToString() + "),this," +
                        elevator.Open.ToString().ToLower() + "," +
                        elevatorStops + "," +
                        elevator.FlipBase.ToString().ToLower() + "));");
                }
                else if (Obstacles[i].GetType() == typeof(Light))
                {
                    Light light = (Light)Obstacles[i];
                    lines.Add("Obstacles.Add(new Light(game, spriteBatch, levelStage," +
                        light.XGrid.ToString() + "," +
                        light.YGrid.ToString() + ",null));");

                    lightIndex.Add(i);
                    int doorIndex = 0;
                    for (int a = 0; a < Obstacles.Count; a++)
                    {
                        if (Obstacles[a] == light.CurrentDoor)
                        {
                            doorIndex = a;
                            break;
                        }
                    }
                    lightObstacleIndex.Add(doorIndex);
                }
                else if (Obstacles[i].GetType() == typeof(Platform))
                {
                    Platform platform = (Platform)Obstacles[i];
                    if (platform.PlatformType == PlatformType.elevatorCieling ||
                               platform.PlatformType == PlatformType.elevatorFloor)
                    {
                        continue;
                    }
                    lines.Add("Obstacles.Add(new Platform(game, spriteBatch, levelStage, this," +
                        platform.XGrid.ToString() + "," +
                        platform.YGrid.ToString() + "," +
                        platform.BlockWidth.ToString() + ",PlatformType." +
                        platform.PlatformType.ToString() + "," +
                        platform.Move.ToString() + ",Direction." +
                        platform.Dir.ToString() + ",false));");
                }
                else if (Obstacles[i].GetType() == typeof(SlideDoor))
                {
                    SlideDoor slideDoor = (SlideDoor)Obstacles[i];
                    if (slideDoor.Elevator)
                    {
                        continue;
                    }
                    lines.Add("Obstacles.Add(new SlideDoor(game, spriteBatch, levelStage," +
                        slideDoor.XGrid.ToString() + "," +
                        slideDoor.YGrid.ToString() + "," +
                        slideDoor.Size.ToString() + "," +
                        slideDoor.OpenDown.ToString().ToLower() + "," +
                        slideDoor.Vertical.ToString().ToLower() + "," +
                        slideDoor.StartOpen.ToString().ToLower() + ",Color.White, false));");
                }
                else if (Obstacles[i].GetType() == typeof(Switch))
                {
                    Switch switch1 = (Switch)Obstacles[i];
                    if (switch1.SwitchType == SwitchType.elevator)
                    {
                        continue;
                    }
                    lines.Add("Obstacles.Add(new Switch(game, spriteBatch, levelStage," +
                        switch1.XGrid.ToString() + "," +
                        switch1.YGrid.ToString() + ",Direction." +
                        switch1.Orientation.ToString() + ",SwitchType." +
                        switch1.SwitchType.ToString() + "," +
                        switch1.PressNum.ToString() + "," +
                        switch1.OnePress.ToString().ToLower() + "));");

                    switchIndex.Add(i);
                    int[] indexes = new int[switch1.Obstacles.Count];
                    for (int a = 0; a < switch1.Obstacles.Count; a++)
                    {
                        for (int b = 0; b < Obstacles.Count; b++)
                        {
                            if (switch1.Obstacles[a] == Obstacles[b])
                            {
                                indexes[a] = b;
                                break;
                            }
                        }
                    }
                    switchObstaclesIndex.Add(indexes);
                }
                else if (Obstacles[i].GetType() == typeof(Shelf))
                {
                    Shelf shelf = (Shelf)Obstacles[i];

                    lines.Add("Obstacles.Add(new Shelf(game, spriteBatch, levelStage," +
                        shelf.XGrid.ToString() + "," +
                        shelf.YGrid.ToString() + "," +
                        shelf.Size.ToString() + ",this));");
                }
                else if (Obstacles[i].GetType() == typeof(DBlock))
                {
                    DBlock dBlock = (DBlock)Obstacles[i];

                    String intervals = "null";
                    if (dBlock.Intervals != null)
                    {
                        intervals = "new int[] {" + string.Join(",", dBlock.Intervals) + "}";
                    }

                    lines.Add("Obstacles.Add(new DBlock(game, spriteBatch, levelStage," +
                        dBlock.XGrid.ToString() + "," +
                        dBlock.YGrid.ToString() + "," +
                        dBlock.BlockWidth.ToString() + "," +
                        intervals + "));");
                }
                else if (Obstacles[i].GetType() == typeof(IceBlock))
                {
                    IceBlock iceBlock = (IceBlock)Obstacles[i];

                    lines.Add("Obstacles.Add(new IceBlock(game, spriteBatch, levelStage," +
                        iceBlock.XGrid.ToString() + "," +
                        iceBlock.YGrid.ToString() + "," +
                        "false));");
                }
                else if (Obstacles[i].GetType() == typeof(Ladder))
                {
                    Ladder ladder = (Ladder)Obstacles[i];

                    lines.Add("Obstacles.Add(new Shelf(game, spriteBatch, levelStage," +
                        ladder.XGrid.ToString() + "," +
                        ladder.YGrid.ToString() + "," +
                        ladder.Size.ToString() + "));");
                }
            }


            for (int i = 0; i < lightIndex.Count; i++)
            {
                lines.Add("Light light" + i + " = (Light)Obstacles[" + lightIndex[i] + "];");
                lines.Add("light" + i + ".CurrentDoor = (SlideDoor)Obstacles[" + lightObstacleIndex[i] + "];");
            }
            for (int i = 0; i < switchIndex.Count; i++)
            {
                lines.Add("Switch switch" + i + " = (Switch)Obstacles[" + switchIndex[i] + "];");
                for (int a = 0; a < switchObstaclesIndex[i].Length; a++)
                {
                    lines.Add("switch" + i + ".addObstacle(Obstacles[" + switchObstaclesIndex[i][a] + "]);");
                }
            }

            lines.Add("base.setObstacles();");
            lines.Add("}");
            #endregion
            #region Enemies
            lines.Add("protected override void setEnemies()");
            lines.Add("{");
            for (int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].GetType() == typeof(Knife))
                {
                    Knife knife = (Knife)enemies[i];
                    lines.Add("Knife enemy" + i + " = new Knife(game, spriteBatch, levelStage,obstacles," +
                        knife.XGrid.ToString() + "," +
                        knife.YGrid.ToString() + "," +
                        knife.HP1.ToString() + "," +
                        knife.Damage.ToString() + "," +
                        knife.Defence.ToString() + "," +
                        knife.LootLevel.ToString() + ");");

                    lines.Add("enemy" + i + ".setStats(new Object[]{" +
                        knife.Shots.ToString() + "," +
                        knife.ShotDisperse.ToString() + "," +
                        knife.StartRight.ToString().ToLower() + ",ShotType." +
                        knife.ShotType.ToString() + "," +
                        knife.MoveLimit.ToString() + "," +
                        knife.Msg.ToString().ToLower() + "," +
                        knife.Blast.ToString().ToLower() + "," +
                        knife.MsgInterval.ToString() + "});");

                    lines.Add("enemies.Add(enemy" + i + ");");
                }
                else if (enemies[i].GetType() == typeof(Bat))
                {
                    Bat bat = (Bat)enemies[i];

                    lines.Add("Bat enemy" + i + " = new Bat(game, spriteBatch, levelStage,obstacles," +
                       bat.XGrid.ToString() + "," +
                       bat.YGrid.ToString() + "," +
                       bat.HP1.ToString() + "," +
                       bat.Damage.ToString() + "," +
                       bat.Defence.ToString() + "," +
                       bat.LootLevel.ToString() + ");");

                    lines.Add("enemy" + i + ".setStats(new Object[]{" +
                        bat.MoveLimit.ToString() + ",AttackType." +
                        bat.AttackType.ToString() + ",SplitType." +
                        bat.SplitType.ToString() +  "});");

                    lines.Add("enemies.Add(enemy" + i + ");");
                }
            }
            lines.Add("base.setEnemies();");
            lines.Add("}");
            #endregion

            SaveFileDialog save = new SaveFileDialog();
            save.InitialDirectory = Directory.GetParent(System.Reflection.Assembly.GetExecutingAssembly().Location).ToString();
            save.Title = "Choose where to save.";
            save.Filter = "Text Files| *.txt";
            String SavePath = "";

            if (save.ShowDialog() == DialogResult.OK)
            {
                SavePath = save.FileName;
                char[] xmlCheck = SavePath.ToCharArray();
                char[] checker = { '.', 't', 'x', 't' };

                if (xmlCheck[xmlCheck.Length - 4] != checker[0] ||
                    xmlCheck[xmlCheck.Length - 3] != checker[1] ||
                    xmlCheck[xmlCheck.Length - 2] != checker[2] ||
                    xmlCheck[xmlCheck.Length - 1] != checker[3])
                {
                    SavePath += ".txt";
                }

                try
                {
                    File.WriteAllLines(SavePath, lines);
                    System.Windows.Forms.MessageBox.Show("Save successful!");
                }
                catch (Exception)
                {
                    System.Windows.Forms.MessageBox.Show("Error saving data!");
                }
                
            }
        }
        private List<List<String[]>> Read(String Path)
        {
            FileStream stream = null;
            try
            {
                stream = new FileStream(Path, FileMode.Open);
            }
            catch (FileNotFoundException)
            {
                return null;
            }

            XmlSerializer Serial = new XmlSerializer(typeof(List<List<String[]>>));
            stream.Position = 0;

            List<List<String[]>> LoadFile;

            try
            {
                LoadFile = (List<List<String[]>>)Serial.Deserialize(stream);
                stream.Close();
                return LoadFile;
            }
            catch
            {
                System.Windows.Forms.MessageBox.Show("Error loading data!");
            }
            LoadFile = null;
            stream.Close();
            return LoadFile;
        }
        private void Write(List<List<String[]>> Savefile, String Path)
        {
            char[] xmlCheck = Path.ToCharArray();
            char[] checker = { '.', 'x', 'm', 'l' };

            if (xmlCheck[xmlCheck.Length - 4] != checker[0] ||
                xmlCheck[xmlCheck.Length - 3] != checker[1] ||
                xmlCheck[xmlCheck.Length - 2] != checker[2] ||
                xmlCheck[xmlCheck.Length - 1] != checker[3])
            {
                Path += ".xml";
            }


            Type SaveType = Savefile.GetType();
            XmlSerializer xmlSerial = new XmlSerializer(SaveType);
            TextWriter writer = new StreamWriter(Path);

            try
            {
                xmlSerial.Serialize(writer, Savefile);
                System.Windows.Forms.MessageBox.Show("Save successful!");
            }
            catch (Exception)
            {
                System.Windows.Forms.MessageBox.Show("Error saving data!");
            }

            writer.Close();
        }
        private int[] toIntArray(String array)
        {
            List<int> intArray = new List<int>();
            char[] charArray = array.ToCharArray();
            string currentNum = "";

            for (int i = 0; i < charArray.Length; i++)
            {
                if (i != charArray.Length - 1)
                {
                    if (charArray[i + 1] == ',')
                    {
                        currentNum += charArray[i];
                        intArray.Add(Convert.ToInt16(currentNum));
                        i++;
                        currentNum = "";
                    }
                    else
                    {
                        currentNum += charArray[i];
                    }
                }
                else
                {
                    currentNum += charArray[i];
                    intArray.Add(Convert.ToInt16(currentNum));
                }
            }

            int[] finalArray = new int[intArray.Count];

            for (int i = 0; i < intArray.Count; i++)
            {
                finalArray[i] = intArray[i];
            }

            return finalArray;
        }
        #endregion
    }
}