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

namespace Arcana.Dialogue
{
    class DialogueBox : Microsoft.Xna.Framework.DrawableGameComponent
    {
        private Game game;
        private SpriteBatch spriteBatch;
        private bool finished = false;

        //TextBox info
        private Texture2D textBox;
        private Rectangle textRec;
        private Vector2 originalPoint = new Vector2(00, 485);

        //Name info
        private String name = "";
        private Vector2 nameLoc;
        private Color nameColor = Color.Blue;
        private List<char[]> lines = new List<char[]>();

        //Text info
        private SpriteFont textFont;
        private String text = "";
        private int characterWidth = 73, lineHeight = 3, textReader = 0, currentChar = 0,totalChars = 0,currentColor = 0,
            lineProgress = 0;
        private Vector2 textLoc;
        private List<int> lineChar = new List<int>(), oLineChar = new List<int>();
        private List<Color> lineColor = new List<Color>();

        //Line Scroll info
        private bool lineScroll = false;
        private float lineTimer = 0f, lineInterval = 30f;
        private int startLineOpacity = 255, endLineOpacity = 0, lineScrollHeight = 0,
            lineScrollCounter = 0;

        //Character Scroll info
        private bool allowScrolling = true, characterScroll = false, scrollBreak = false;
        private float characterTimer = 0f, characterInterval = 30f;
        private int characterProgress = 0;

        //Key info
        private KeyboardState keyboardState, oldKeyboardState;
        private GamePadState gamepadState, oldGamepadState;
        private Keys currentKey;
        private Buttons currentButton;
        private bool zPressed = true;

        public DialogueBox(Game game, SpriteBatch spriteBatch)
            : base(game)
        {
            this.game = game;
            this.spriteBatch = spriteBatch;
        }

        public void addText(String name, String text, Color color)
        {
            this.name = name;
            this.text = text;
            this.lineColor.Add(color);
        }
        public void addLine(String text, Color color)
        {
            this.lineChar.Add(this.text.Length);
            this.oLineChar.Add(this.text.Length);
            this.lineColor.Add(color);
            this.text += text;
        }
        public void start()
        {
            splitText();
            characterProgress = 0;
            lineProgress = 0;
            for (int i = 0; i < lines.Count; i++)
            {
                totalChars += lines[i].Length;
            }
            lineChar.Add(totalChars);
            if (allowScrolling)
            {
                characterScroll = true;
            }
        }

        private void splitText()
        {
            char[] total = text.ToCharArray();
            int line = 0;
            int extraSpaces = 0;
            textReader = 0;

            while (textReader < total.Length)
            {
                lines.Add(new char[characterWidth]);
                for (int i = 0; i < lines[line].Length; i++)
                {
                    if (textReader + 1 > total.Length)
                    {
                        lines[line][i] = ' ';
                        extraSpaces++;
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

            char[] tempLine = lines[line - 1];
            lines[line - 1] = new char[lines[line - 1].Length - extraSpaces];
            for (int i = 0; i < lines[line - 1].Length; i++)
            {
                lines[line - 1][i] = tempLine[i];
            }
        }
        private char[] checkText(char[] cText)
        {
            int lastSpaceIndex = 0;
            for (int i = 0; i < cText.Length; i++)
            {
                if (cText[i] == ' ')
                {
                    lastSpaceIndex = i + 1;
                }
            }


            int removeChar = cText.Length - lastSpaceIndex;
            for (int i = 0; i < removeChar; i++)
            {
                cText[lastSpaceIndex + i] = ' ';
            }

            for (int i = 0; i < lineChar.Count; i++)
            {
                if (oLineChar[i] > textReader)
                {
                    lineChar[i] += removeChar;
                }
            }
            textReader -= removeChar;


            return cText;
        }
        private void drawText()
        {
            Vector2 textDev = new Vector2(0, 0);
            currentChar = lineProgress * characterWidth;
            currentColor = 0;
            for (int i = 0; i < lineChar.Count; i++)
            {
                if (lineChar[i] <= lineProgress * characterWidth)
                {
                    currentColor++;
                }
            }

            scrollBreak = false;
            int showLines = lineHeight;
            if (lineScroll && !allowScrolling)
            {
                showLines = lineHeight + 1;
            }
            if (lines.Count < showLines)
            {
                showLines = lines.Count;
            }

            for (int i = 0; i < showLines; i++)
            {
                int Opacity = 255;

                if (lineScroll && i == 0)
                {
                    Opacity = startLineOpacity;
                }
                if (lineScroll && i == showLines)
                {
                    Opacity = endLineOpacity;
                }

                for (int a = 0; a < lines[i + lineProgress].Length; a++)
                {
                    if (characterScroll && (a + ((i + lineProgress) * characterWidth) > characterProgress))
                    {
                        scrollBreak = true;
                        break;
                    }


                    textDev.Y = 20 * i - lineScrollHeight;
                    Color charColor = new Color(lineColor[currentColor].R, lineColor[currentColor].G, lineColor[currentColor].B, Opacity);
                    spriteBatch.DrawString(textFont, lines[i + lineProgress][a].ToString(), textLoc + textDev, charColor);
                    textDev.X += textFont.MeasureString(lines[i + lineProgress][a].ToString()).X;

                    currentChar++;
                    if (currentChar == lineChar[currentColor])
                    {
                        currentColor++;
                    }
                }
                if (scrollBreak)
                {
                    break;
                }

                textDev.X = 0;
            }
        }
        private void scrollLine(GameTime gameTime)
        {
            lineTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (lineTimer > lineInterval)
            {
                lineScrollHeight += 3;
                startLineOpacity -= 50;
                endLineOpacity += 50;

                lineScrollCounter++;
                lineTimer = 0f;
            }

            if (lineScrollCounter == 5)
            {
                startLineOpacity = 255;
                endLineOpacity = 0;
                lineScrollCounter = 0;
                lineScrollHeight = 0;
                lineScroll = false;
                lineProgress++;

                if (allowScrolling)
                {
                    characterScroll = true;
                }
            }
        }
        private void scrollCharacter(GameTime gameTime)
        {
            characterTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (characterTimer > characterInterval)
            {
                int counter = 0;
                int maxChar = 0;

                for (int i = lineProgress; i < lines.Count; i++)
                {
                    if (counter < 3)
                    {
                        maxChar += lines[i].Length;
                    }
                    else
                    {
                        break;
                    }
                }

                if (characterProgress < maxChar)
                {
                    characterProgress++;
                }
                else
                {
                    characterScroll = false;
                }
                characterTimer = 0f;
            }
        }

        public override void Initialize()
        {
            //TextBox info
            textBox = game.Content.Load<Texture2D>("Dialogue\\DialogueBox");
            textRec = new Rectangle((int)originalPoint.X, (int) originalPoint.Y, textBox.Width, textBox.Height);
            nameLoc = originalPoint + new Vector2(20, 0);
            textLoc = originalPoint + new Vector2(20, 30);

            //Line info
            textFont = game.Content.Load<SpriteFont>("Fonts\\testFont");
        }
        public override void Update(GameTime gameTime)
        {
            keyboardState = Keyboard.GetState();
            gamepadState = GamePad.GetState(0);

            if ((CheckKey(Keys.Z) || CheckKey(Buttons.A)) && !zPressed)
            {
                if (characterScroll)
                {
                    characterScroll = false;
                    characterProgress = (lineHeight + lineProgress) * characterWidth;
                }
                else if ((lineProgress + lineHeight) < lines.Count)
                {
                    lineScroll = true;
                }
                else
                {
                    finished = true;
                }

                zPressed = true;
            }
            if (ReleaseKey(Keys.Z) && ReleaseKey(Buttons.A))
            {
                zPressed = false;
            }

            if (lineScroll)
            {
                scrollLine(gameTime);
            }
            if (characterScroll)
            {
                scrollCharacter(gameTime);
            }


            oldKeyboardState = keyboardState;
            oldGamepadState = gamepadState;
        }
        public override void Draw(GameTime gameTime)
        {
            spriteBatch.Begin();

            spriteBatch.Draw(textBox, textRec, Color.White);
            spriteBatch.DrawString(textFont, name, nameLoc, nameColor);

            drawText();

            spriteBatch.End();
        }

        private bool CheckTap(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey) &&
                oldKeyboardState.IsKeyDown(theKey);
        }
        private bool CheckKey(Keys theKey)
        {
            currentKey = theKey;
            return oldKeyboardState.IsKeyDown(theKey);
        }
        private bool ReleaseKey(Keys theKey)
        {
            return keyboardState.IsKeyUp(theKey);
        }
        private bool CheckTap(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton) &&
                oldGamepadState.IsButtonDown(theButton);
        }
        private bool CheckKey(Buttons theButton)
        {
            currentButton = theButton;
            return oldGamepadState.IsButtonDown(theButton);
        }
        private bool ReleaseKey(Buttons theButton)
        {
            return gamepadState.IsButtonUp(theButton);
        }

        public bool Finished
        {
            get { return finished; }
            set { finished = value; }
        }
    }
}
