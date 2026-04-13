using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.GamerServices;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;
using Microsoft.Xna.Framework.Net;
using Microsoft.Xna.Framework.Storage;

namespace DistortionProject.Layers
{
    class ChooseName : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        SpriteBatch spriteBatch;
        Data data;
        public bool finished = false;

        KeyboardState keyboardState;
        KeyboardState oldKeyboardState;
        bool allowControls = true;
        DialogBox confirm;
        String[][] c = new String[6][];
        SpriteFont spritefont;
        Point position = new Point(0, 0);
        Texture2D cursor;
        Texture2D BG;
        Texture2D underline;
        char[][] name = new char[2][];
        Point namePoint = new Point(0, 0);
        public string fullName = "";

        public ChooseName(Game game, SpriteBatch spriteBatch,Data data)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
            this.data = data;
            this.spritefont = game.Content.Load<SpriteFont>("Fonts\\chooseNameFont");
            cursor = game.Content.Load<Texture2D>("Circle30");
            BG = game.Content.Load<Texture2D>("WhiteDot");
            underline = game.Content.Load<Texture2D>("WhiteDot");


            name[0] = new char[8];
            name[1] = new char[8];

            for (int i = 0; i < 2; i++)
            {
                for (int a = 0; a < 8; a++)
                {
                    name[i][a] = ' ';
                }
            }

            for (int i = 0; i < 6; i++)
            {
                c[i] = new String[15];
            }

            c[0][0] = "A"; c[0][1] = "B"; c[0][2] = "C"; c[0][3] = "D"; c[0][4] = "E"; c[0][5] = "a"; c[0][6] = "b"; c[0][7] = "c"; c[0][8] = "d"; c[0][9] = "e"; c[0][10] = "1"; c[0][11] = "2"; c[0][12] = "3"; c[0][13] = "4"; c[0][14] = "5";
            c[1][0] = "F"; c[1][1] = "G"; c[1][2] = "H"; c[1][3] = "I"; c[1][4] = "J"; c[1][5] = "f"; c[1][6] = "g"; c[1][7] = "h"; c[1][8] = "i"; c[1][9] = "j"; c[1][10] = "6"; c[1][11] = "7"; c[1][12] = "8"; c[1][13] = "9"; c[1][14] = "0";
            c[2][0] = "K"; c[2][1] = "L"; c[2][2] = "M"; c[2][3] = "N"; c[2][4] = "O"; c[2][5] = "k"; c[2][6] = "l"; c[2][7] = "m"; c[2][8] = "n"; c[2][9] = "o"; c[2][10] = ""; c[2][11] = ""; c[2][12] = ""; c[2][13] = ""; c[2][14] = "";
            c[3][0] = "P"; c[3][1] = "Q"; c[3][2] = "R"; c[3][3] = "S"; c[3][4] = "T"; c[3][5] = "p"; c[3][6] = "q"; c[3][7] = "r"; c[3][8] = "s"; c[3][9] = "t"; c[3][10] = ""; c[3][11] = ""; c[3][12] = ""; c[3][13] = ""; c[3][14] = "";
            c[4][0] = "U"; c[4][1] = "V"; c[4][2] = "W"; c[4][3] = "X"; c[4][4] = "Y"; c[4][5] = "u"; c[4][6] = "v"; c[4][7] = "w"; c[4][8] = "x"; c[4][9] = "y"; c[4][10] = ""; c[4][11] = ""; c[4][12] = ""; c[4][13] = ""; c[4][14] = "";
            c[5][0] = "Z"; c[5][1] = ""; c[5][2] = ""; c[5][3] = ""; c[5][4] = ""; c[5][5] = "z"; c[5][6] = ""; c[5][7] = ""; c[5][8] = ""; c[5][9] = ""; c[5][10] = ""; c[5][11] = ""; c[5][12] = ""; c[5][13] = ""; c[5][14] = "";
        }

        private bool CheckKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
            oldKeyboardState.IsKeyDown(theKey);
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();

            if (allowControls)
            {
                if (CheckKey(Keys.Down))
                {
                    for (int i = (position.Y + 1); i < 6; i++)
                    {
                        if (c[i][position.X] != "")
                        {
                            position.Y = i;
                            break;
                        }
                    }
                }
                else if (CheckKey(Keys.Up))
                {
                    for (int i = (position.Y - 1); i >= 0; i--)
                    {
                        if (c[i][position.X] != "")
                        {
                            position.Y = i;
                            break;
                        }
                    }
                }
                else if (CheckKey(Keys.Left))
                {
                    for (int i = (position.X - 1); i >= 0; i--)
                    {
                        if (c[position.Y][i] != "")
                        {
                            position.X = i;
                            break;
                        }
                    }
                }
                else if (CheckKey(Keys.Right))
                {
                    for (int i = (position.X + 1); i < 15; i++)
                    {
                        if (c[position.Y][i] != "")
                        {
                            position.X = i;
                            break;
                        }
                    }
                }
                else if (CheckKey(Keys.Z))
                {
                    name[namePoint.X][namePoint.Y] = Convert.ToChar(c[position.Y][position.X]);
                    if (namePoint.Y < 7)
                    {
                        namePoint.Y += 1;
                    }
                    else if (namePoint.X < 1)
                    {
                        namePoint.X += 1;
                        namePoint.Y = 0;
                    }
                }
                else if (CheckKey(Keys.X))
                {
                    if (name[namePoint.X][namePoint.Y] != ' ')
                    {
                        name[namePoint.X][namePoint.Y] = ' ';
                    }
                }
                else if (CheckKey(Keys.A))
                {
                    if (namePoint.X == 1 && namePoint.Y == 0)
                    {
                        namePoint.X = 0;
                        namePoint.Y = 7;
                    }
                    else if (namePoint.Y != 0)
                    {
                        namePoint.Y -= 1;
                    }
                }
                else if (CheckKey(Keys.S))
                {
                    if (namePoint.X == 0 && namePoint.Y == 7)
                    {
                        namePoint.X = 1;
                        namePoint.Y = 0;
                    }
                    else if (namePoint.Y != 7)
                    {
                        namePoint.Y += 1;
                    }
                }
                else if (CheckKey(Keys.Enter))
                {
                    bool firstName = false;
                    bool lastName = false;

                    for (int i = 0; i < 8; i++)
                    {
                        if (name[0][i] != ' ')
                        {
                            firstName = true;
                            break;
                        }
                    }
                    for (int i = 0; i < 8; i++)
                    {
                        if (name[1][i] != ' ')
                        {
                            lastName = true;
                            break;
                        }
                    }

                    if (firstName && lastName)
                    {
                        for (int i = 0; i < 2; i++)
                        {
                            for (int a = 0; a < 8; a++)
                            {
                                if (name[i][a] != ' ')
                                {
                                    fullName += name[i][a].ToString();
                                }

                                if (i == 0 && a == 7)
                                {
                                    fullName += " ";
                                }
                            }
                        }

                        allowControls = false;
                        confirm = new DialogBox(game, spriteBatch,data);
                        confirm.name = "";
                        confirm.text = ">Proceed?";
                        confirm.splitText();
                        String[] yn = { "Yes", "No" };
                        confirm.makeSelection(yn);
                        game.Components.Add(confirm);
                    }
                }
            }

            if (confirm != null && confirm.finished)
            {
                game.Components.Remove(confirm);
                if (confirm.choice == 0)
                {
                    data.ProtagonistName = fullName;
                    finished = true;
                    game.Components.Remove(this);
                }
                else
                {
                    fullName = "";
                    allowControls = true;
                }
            }

            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }

        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);


            spriteBatch.Draw(BG, new Rectangle(0,0,640,480), Color.CornflowerBlue);
            spriteBatch.Draw(cursor, new Vector2((53 + (position.X * 35)), (195 + (position.Y * 35))), null, Color.Red,0,new Vector2(0,0),1,SpriteEffects.None,0);

            for (int i = 0; i < 2; i++)
            {
                for (int a = 0; a < 8; a++)
                {
                    spriteBatch.DrawString(spritefont, name[i][a].ToString(), new Vector2(180 + (a * 35), 80 + (i * 35)), Color.White);
                    Color highlight = Color.White;
                    if (namePoint.X == i && namePoint.Y == a)
                    {
                        highlight = Color.Red;
                    }
                    spriteBatch.Draw(underline, new Rectangle(180 + (a * 35), 118 + (i * 35), 20, 3), highlight);
                }
            }

            for (int i = 0; i < 6; i++)
            {
                for (int a = 0; a < 15; a++)
                {
                    spriteBatch.DrawString(spritefont, c[i][a], new Vector2(60 + (a * 35), 190 + (i * 35)), Color.White);
                }
            }


            spriteBatch.End();
        }
    }
}
