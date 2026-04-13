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
    public class DialogBox : Microsoft.Xna.Framework.DrawableGameComponent
    {
        Game game;
        public Data data;
        List<char[]> lines = new List<char[]>();
        String[] displayLines;
        bool allowScrolling = true;
        public bool start = false;
        public bool finished = false;
        public bool AllowControls = true;

        Layers.Selection select;
        public string[] choices;
        public bool selection;
        public int choice;

        public string text;
        public string name;
        int textReader = 0;
        int progress = 0;
        int lineNumber = 3;
        int characterWidth = 55;
        Texture2D back;
        Vector2 Position = new Vector2(73, 370);

        Color textColor = Color.Black;

        float timer = 0f;
        float interval = 10f;
        int characterProgress = 0;
        int lineProgress = 0;
        bool scrolling = true;

        int totalCharacters = 0;
        int writtenCharacters = 0;

        KeyboardState keyboardState;
        KeyboardState oldKeyboardState;
        SpriteBatch spriteBatch;
        public SpriteFont spriteFont;

        public DialogBox(Game game,
            SpriteBatch spriteBatch,Data data)
            : base(game)
        {
            this.game = game;
            this.data = data;
            displayLines = new String[lineNumber];
            this.spriteBatch = spriteBatch;
            this.back = game.Content.Load<Texture2D>("DialogBox");
            spriteFont = game.Content.Load<SpriteFont>("Fonts\\startMenuFont");
        }
        public void splitText()
        {
            Char[] total = text.ToCharArray();
            int line = 0;

            for (int i = 0; i < total.Length; i++)
            {
                if (total[i] != ' ')
                {
                    totalCharacters++;
                }
            }

            while (textReader < total.Length)
            {
                for (int a = 0; a < lineNumber; a++)
                {
                    lines.Add(new Char[characterWidth]);
                    for (int i = 0; i < lines[line].Length; i++)
                    {
                        if (textReader + 1 > total.Length)
                        {
                            lines[line][i] = ' ';
                        }
                        else
                        {
                            lines[line][i] = total[textReader];
                            textReader++;
                        }
                    }
                    lines[line] = checkText(lines[line]);
                    line++;
                }
            }

            start = true;
        }
        public void reset()
        {
            totalCharacters = 0;
            writtenCharacters = 0;
            textReader = 0;
            progress = 0;
            characterProgress = 0;
            lineProgress = 0;
            lines = new List<char[]>();

            if (allowScrolling)
            {
                scrolling = true;
            }
        }
        public char[] checkText(char[] cText)
        {
            int lastSpaceIndex = 0;
            for (int i = 0; i < cText.Length; i++)
            {
                if (cText[i] == ' ')
                {
                    lastSpaceIndex = i +1;
                }
            }

            if (lastSpaceIndex != 0)
            {
                int removeChar = cText.Length - lastSpaceIndex;
                for (int i = 0; i < removeChar; i++)
                {
                    cText[lastSpaceIndex + i] = ' ';
                }
                textReader -= removeChar;
            }

            return cText;
        }
        public override void Initialize()
        {
            base.Initialize();
        }
        private bool CheckKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
            oldKeyboardState.IsKeyDown(theKey);
        }
        public void makeSelection(string[] choices)
        {
            this.choices = choices;
            selection = true;
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            if (CheckKey(Keys.Z) && AllowControls)
            {
                if (progress + lineNumber < lines.Count)
                {
                    if (allowScrolling && !scrolling)
                    {
                        progress += lineNumber;
                        lineProgress = 0;
                        characterProgress = 0;
                        scrolling = true;
                    }
                    else if (!allowScrolling)
                    {
                        progress += lineNumber;
                    }
                    else
                    {
                        scrolling = false;
                    }
                }
                else
                {
                    if (allowScrolling && scrolling)
                    {
                        if (selection && select == null)
                        {
                            select = new Selection(game, spriteBatch, choices);
                            game.Components.Add(select);
                        }
                        else if (selection)
                        {
                            choice = select.SelectedIndex;
                            selection = false;
                            select = null;
                            finished = true;
                        }
                        else if (writtenCharacters >= totalCharacters)
                        {
                            finished = true;
                        }
                        else
                        {
                            finished = false;
                            scrolling = false;
                        }
                    }
                    else
                    {
                        if (selection && select == null)
                        {
                            select = new Selection(game, spriteBatch, choices);
                            game.Components.Add(select);
                        }
                        else if (selection)
                        {
                            choice = select.SelectedIndex;
                            selection = false;
                            select = null;
                            finished = true;
                        }
                        else
                        {
                            finished = true;
                        }
                    }
                }
            }
            base.Update(gameTime);
            oldKeyboardState = keyboardState;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();
            base.Draw(gameTime);

            Vector2 backBorder = new Vector2(-21, -9);
            spriteBatch.Draw(back, Position + backBorder, Color.White);

            if (start)
            {
                DrawText(gameTime);
            }

            spriteBatch.End();
        }
        public void DrawText(GameTime gameTime)
        {
            if (!allowScrolling || !scrolling)
            {
                for (int i = 0; i < displayLines.Length; i++)
                {
                    displayLines[i] = "";
                    if (lines.Count > progress + i)
                    {
                        for (int a = 0; a < lines[progress + i].Length; a++)
                        {
                            displayLines[i] += lines[progress + i][a].ToString();
                        }
                    }
                    Vector2 offset = new Vector2(10, 20 * (i + 1));
                    spriteBatch.DrawString(spriteFont, displayLines[i], Position + offset, textColor);
                }
            }
            else
            {
                timer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;

                if (characterProgress == characterWidth)
                {
                    if (lineProgress + 1 < lineNumber)
                    {
                        lineProgress++;
                        characterProgress = 0;
                    }
                    else
                    {
                        scrolling = false;
                    }
                }

                if (timer > interval)
                {
                    if (scrolling && lines[progress + lineProgress][characterProgress] != ' ')
                    {
                        writtenCharacters++;
                    }

                    if (scrolling)
                    {
                        characterProgress++;
                    }
                    timer = 0f;
                }

                displayLines[lineProgress] = "";
                for (int i = 0; i < characterProgress; i++)
                {
                    displayLines[lineProgress] += lines[progress + lineProgress][i].ToString();
                }
                

                for (int i = 0; i < lineProgress + 1; i++)
                {
                    Vector2 offset = new Vector2(10, 20 * (i + 1));
                    spriteBatch.DrawString(spriteFont, displayLines[i], Position + offset, textColor);
                }
            }


            spriteBatch.DrawString(spriteFont, name, Position, Color.Blue);
        }
    }
}
