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
    class EnemyBase : ColBase
    {
        protected Texture2D enemySheet;
        protected Vector2 aimLoc = new Vector2();
        protected bool viewBorder = false,
            viewHit = false,
            viewPart = false,
            viewAlert = false;
        protected bool show = false, set = false;
        protected int xGrid, yGrid;
        protected float scale = 1;

        //Hit info
        protected int maxHP = 0, HP = 0, damage = 0, defence = 0, lootLevel = 0;
        protected Object[] enemyStats;
        protected float invTimer = 0f, invInterval = 30f;
        private bool invulnerable = false;

        //Hit show
        protected int damagedNo = 0;
        protected bool damageDisplay = false, damageStart = false, damageRight = false;
        protected Vector2 damageDev = new Vector2();
        protected float damageDisplayTimer = 0f, damageDisplayInterval = 20f;

        //Hitbox info
        protected List<bool> hitRelative = new List<bool>();
        protected List<Rectangle> hitRecs = new List<Rectangle>();
        protected List<Vector2> hitLocs = new List<Vector2>();

        //Parts info
        protected List<bool> partRelative = new List<bool>();
        protected List<Rectangle> partRecs = new List<Rectangle>();
        protected List<Vector2> partLocs = new List<Vector2>();

        //AlertRec info
        protected List<bool> alertRelative = new List<bool>(),
            alertTrigers = new List<bool>();
        protected List<Rectangle> alertRecs = new List<Rectangle>();
        protected List<Vector2> alertLocs = new List<Vector2>();

        public EnemyBase(Game game, SpriteBatch spriteBatch, Stage levelStage, List<ObstacleBase> obstacles, int xGrid, int yGrid, 
            int HP, int damage, int defence, int loot)
            : base(game,spriteBatch)
        {
            this.levelStage = levelStage;
            this.xGrid = xGrid;
            this.yGrid = yGrid;
            this.HP = HP;
            this.damage = damage;
            this.defence = defence;
            this.lootLevel = loot;
            this.Obstacles = obstacles;
        }
        public EnemyBase(Game game, SpriteBatch spriteBatch, Stage levelStage, float scale, int xGrid, int yGrid, 
            int HP, int damage, int defence, int loot)
            : base(game, spriteBatch)
        {
            this.levelStage = levelStage;
            this.xGrid = xGrid;
            this.yGrid = yGrid;
            this.HP = HP;
            this.damage = damage;
            this.scale = scale;
            this.defence = defence;
            this.lootLevel = loot;

            show = true;
        }

        public virtual void setStats(Object[] stats)
        {
            this.EnemyStats = stats;
        }
        public override void moveSprite(Vector2 spriteMove)
        {
            base.moveSprite(spriteMove);
            for (int i = 0; i < hitRecs.Count; i++)
            {
                if (hitRelative[i])
                {
                    hitLocs[i] += spriteMove;
                    hitRecs[i] = new Rectangle((int)hitLocs[i].X, (int)hitLocs[i].Y, hitRecs[i].Width, hitRecs[i].Height);
                }
            }
            for (int i = 0; i < partRecs.Count; i++)
            {
                if (partRelative[i])
                {
                    partLocs[i] += spriteMove;
                    partRecs[i] = new Rectangle((int)partLocs[i].X, (int)partLocs[i].Y, partRecs[i].Width, partRecs[i].Height);
                }
            }
            for (int i = 0; i < alertRecs.Count; i++)
            {
                if (alertRelative[i])
                {
                    alertLocs[i] += spriteMove;
                    alertRecs[i] = new Rectangle((int)alertLocs[i].X, (int)alertLocs[i].Y, alertRecs[i].Width, alertRecs[i].Height);
                }
            }
        }
        protected void setEnemyPosition(int xGrid, int yGrid)
        {
            spritePosition.X = (xGrid * Stage.TileWidth) + originX;
            spritePosition.Y = (yGrid * -Stage.TileHeight) + (Stage.TileHeight) - originY;
        }
        public void setStageOffset(Vector2 stageOffset)
        {
            this.StageOffset = stageOffset;
        }
        public void setAimLoc(Vector2 aimLoc)
        {
            this.aimLoc = aimLoc;
        }
        public void setAllowControls(bool allowControls)
        {
            this.AllowControls = allowControls;
        }
        public bool checkEnemy(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);

            Rectangle enemyRec = hitRecs[0];

            if (selectRec.Intersects(enemyRec))
            {
                return false;
            }
            return true;
        }
        public bool deleteEnemy(Vector2 position, Vector2 size)
        {
            Rectangle selectRec = new Rectangle((int)position.X * Stage.TileWidth, (int)position.Y * -Stage.TileHeight,
                (int)size.X * Stage.TileWidth, (int)size.Y * Stage.TileHeight);

            Rectangle enemyRec = hitRecs[0];

            if (selectRec.Intersects(enemyRec))
            {
                return true;
            }
            return false;
        }
        public virtual void reset()
        {
            hitRelative.Clear();
            hitRecs.Clear();
            hitLocs.Clear();
            partRelative.Clear();
            partRecs.Clear();
            partLocs.Clear();
            alertRelative.Clear();
            alertRecs.Clear();
            alertLocs.Clear();

            set = false;
            Initialize();
        }
        public virtual void enemyHit(int damage)
        {
            HP -= damage;
            damagedNo = damage;
            damageDisplay = true;
            damageStart = true;
            if (aimLoc.X < this.spritePosition.X)
            {
                damageRight = true;
            }
            else
            {
                damageRight = false;
            }
        }

        protected void addHitRec(bool relative, int X, int Y, int width, int height)
        {
            hitRelative.Add(relative);
            hitRecs.Add(new Rectangle(X, Y, width, height));
            hitLocs.Add(new Vector2(X, Y));
        }
        protected virtual void addPartRec(bool relative, int X, int Y, int width, int height)
        {
            partRelative.Add(relative);
            partRecs.Add(new Rectangle(X, Y, width, height));
            partLocs.Add(new Vector2(X, Y));
        }
        protected void addAlertRec(bool relative, int X, int Y, int width, int height)
        {
            alertRelative.Add(relative);
            alertRecs.Add(new Rectangle(X, Y, width, height));
            alertLocs.Add(new Vector2(X, Y));
            alertTrigers.Add(false);
        }

        protected void moveHit(GameTime gameTime, Vector2 spriteMove, int index)
        {
            hitLocs[index] += spriteMove;
            hitRecs[index] = new Rectangle((int)hitLocs[index].X, (int)hitLocs[index].Y, hitRecs[index].Width, hitRecs[index].Height);
        }
        protected virtual void movePart(GameTime gameTime, Vector2 spriteMove, int index)
        {
            partLocs[index] += spriteMove;
            partRecs[index] = new Rectangle((int)partLocs[index].X, (int)partLocs[index].Y, partRecs[index].Width, partRecs[index].Height);
        }
        protected void moveAlert(GameTime gameTime, Vector2 spriteMove, int index)
        {
            alertLocs[index] += spriteMove;
            alertRecs[index] = new Rectangle((int)alertLocs[index].X, (int)alertLocs[index].Y, alertRecs[index].Width, alertRecs[index].Height);
        }
        
        protected virtual void removePart(int index)
        {
            partRelative.RemoveAt(index);
            partLocs.RemoveAt(index);
            partRecs.RemoveAt(index);
        }
        protected void displayDamage(GameTime gameTime)
        {
            Rectangle hpBaseRec = new Rectangle(
                 (int)spritePosition.X - (SpriteHeight / 2) + (int)StageOffset.X,
                 (int)spritePosition.Y - (SpriteWidth / 2) + (int)StageOffset.Y - 5,
                 SpriteHeight, 5);
            spriteBatch.Draw(dot, hpBaseRec, Color.White);
            hpBaseRec.Width = (int)(((float)HP / maxHP) * SpriteHeight);
            spriteBatch.Draw(dot, hpBaseRec, Color.Green);

            if (damageStart)
            {
                damageDev = new Vector2();
                damageStart = false;
            }

            damageDisplayTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (damageDisplayTimer > damageDisplayInterval)
            {
                damageDev.Y += 2;
                damageDisplayTimer = 0f;
            }

            if (damageDev.Y >= 10)
            {
                damageDisplay = false;
            }

            Vector2 damagePosition = new Vector2(0, (spritePosition.Y + (SpriteHeight / 2) -
                    (baseFont.MeasureString(damagedNo.ToString()).Y) / 2));

            if (damageRight)
            {
                damagePosition.X = spritePosition.X - (SpriteWidth / 2) + (baseFont.MeasureString(damagedNo.ToString()).X / 2) + 3;
            }
            else
            {
                damagePosition.X = spritePosition.X + (SpriteWidth / 2) - baseFont.MeasureString(damagedNo.ToString()).X - 3;
            }

            spriteBatch.DrawString(baseFont, damagedNo.ToString(), damagePosition + damageDev + StageOffset, Color.Red);
        }

        public List<Rectangle> getHitRecs()
        {
            return hitRecs;
        }
        public List<Rectangle> getPartRecs()
        {
            return partRecs;
        }
        public List<Rectangle> getAlertRecs()
        {
            return alertRecs;
        }
        public void trigerAlert(int index)
        {
            alertTrigers[index] = true;
        }
        public void resetTrigers()
        {
            for (int i = 0; i < alertTrigers.Count; i++)
            {
                alertTrigers[i] = false;
            }
        }

        public void drawAfter(GameTime gameTime)
        {
            if (viewHit)
            {
                for (int i = 0; i < hitRecs.Count; i++)
                {
                    spriteBatch.Draw(dot, StageOffset + new Vector2(hitRecs[i].X, hitRecs[i].Y), hitRecs[i], Color.Green);
                }
            }
            if (viewBorder)
            {
                for (int i = 0; i < 4; i++)
                {
                    spriteBatch.Draw(dot, StageOffset + borderLocations[i], BorderRecs[i], Color.Blue);
                }
            }

            if (damageDisplay)
            {
                displayDamage(gameTime);
            }

            spriteBatch.End();
        }
        public void drawBefore()
        {
            if (!show)
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(levelStage.Scale));
            }
            else
            {
                spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp,
                DepthStencilState.None, RasterizerState.CullCounterClockwise, null,
                Matrix.CreateScale(scale) * Matrix.CreateTranslation(new Vector3(640, 80, 0)));

                setStageOffset(new Vector2());
            }
            if (viewAlert)
            {
                for (int i = 0; i < alertRecs.Count; i++)
                {
                    spriteBatch.Draw(dot, StageOffset + new Vector2(alertRecs[i].X, alertRecs[i].Y), alertRecs[i], Color.Yellow);
                }
            }
            if (viewPart)
            {
                for (int i = 0; i < partRecs.Count; i++)
                {
                    spriteBatch.Draw(dot, StageOffset + new Vector2(partRecs[i].X, partRecs[i].Y), partRecs[i], Color.Red);
                }
            }
        }
        public override void Initialize()
        {
            this.maxHP = HP;
            setEnemyPosition(xGrid, yGrid);
            base.Initialize();
        }
        public override void Update(GameTime gameTime)
        {
            if (invulnerable)
            {
                invTimer += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
                if (invTimer > invInterval)
                {
                    invulnerable = false;
                    invTimer = 0f;
                }
            }
        }
        protected override void Dispose(bool disposing)
        {
            if (game.Components != null)
            {
                game.Components.Remove(this);
            }
            base.Dispose(disposing);
        }


        public int Damage
        {
            get { return damage; }
            set { damage = value; }
        }
        public float Scale
        {
            get { return scale; }
            set { scale = value; }
        }
        public bool Invulnerable
        {
            get { return invulnerable; }
            set { invulnerable = value; }
        }
        public int XGrid
        {
            get { return xGrid; }
            set { xGrid = value; }
        }
        public int YGrid
        {
            get { return yGrid; }
            set { yGrid = value; }
        }
        public int HP1
        {
            get { return HP; }
            set { HP = value; }
        }
        public int Defence
        {
            get { return defence; }
            set { defence = value; }
        }
        public int LootLevel
        {
            get { return lootLevel; }
            set { lootLevel = value; }
        }
        public Object[] EnemyStats
        {
            get { return enemyStats; }
            set { enemyStats = value; }
        }
    }
}
