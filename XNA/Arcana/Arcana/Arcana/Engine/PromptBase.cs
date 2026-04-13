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
    class PromptBase : Microsoft.Xna.Framework.DrawableGameComponent
    {
        protected Game game;
        protected Texture2D dot;
        protected Vector2 promptPosition = new Vector2();
        protected Rectangle promptRec = new Rectangle();
        private bool finished = false, activated = false;
        protected bool disable = false;

        public PromptBase(Game game, int xGrid, int yGrid, bool disable)
            : base(game)
        {
            this.game = game;
            this.promptRec = new Rectangle(xGrid * 40, (yGrid) * -40 , 40, 40);
            this.disable = disable;
        }

        public PromptBase(Game game, Vector2 position)
            : base(game)
        {
            this.game = game;
            this.promptPosition = position;
            this.dot = game.Content.Load<Texture2D>("Dot");
        }

        public PromptBase(Game game, int xGrid, int yGrid, int xSize, int ySize, bool disable)
            : base(game)
        {
            this.game = game;
            this.promptRec = new Rectangle(xGrid * 40, (yGrid + 1) * -40, xSize * 40, ySize * 40);
            this.disable = disable;
        }

        public bool Finished
        {
            get { return finished; }
            set { finished = value; }
        }
        public bool Activated
        {
            get { return activated; }
            set { activated = value; }
        }
    }
}

