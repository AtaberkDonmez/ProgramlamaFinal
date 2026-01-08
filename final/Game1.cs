using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace final;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    Texture2D playerTexture;
    Vector2 playerPosition;
    Vector2 playerVelocity;
    float gravity = 0.5f;
    float jumpForce = -1.2f;

    Texture2D obstacleTexture;
    Vector2 obstaclePosition;
    float obstacleSpeed = 5f;


    int score = 0;

    SpriteFont gameFont;
    Random random = new Random();






    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // Kırmızı kare kodlarını sil, yerine bunu yaz:
        playerTexture = Content.Load<Texture2D>("ufo");

        // Karakterin başlangıç pozisyonu
        playerPosition = new Vector2(100, 100);

        // Yeşil kare kodlarını sil, yerine bunu yaz:
        obstacleTexture = Content.Load<Texture2D>("asteroid"); // Resmin adı neyse onu yaz

        // Engel pozisyonu
        obstaclePosition = new Vector2(800, 300);

        // Font yükleme (bunu yapmıştık)
        gameFont = Content.Load<SpriteFont>("Score"); // Veya adı neyse





        // TODO: use this.Content to load your game content here


    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        var mouseState = Mouse.GetState();

        if (mouseState.LeftButton == ButtonState.Pressed)
        {
            playerVelocity.Y += jumpForce;
        }


        playerVelocity.Y += gravity;


        playerPosition.Y += playerVelocity.Y;

        if (playerPosition.Y > 400)
        {
            playerPosition.Y = 400;
            playerVelocity.Y = 0;
        }

        if (playerPosition.Y < 0)
        {
            playerPosition.Y = 0;
            playerVelocity.Y = 0;
        }

        obstaclePosition.X -= obstacleSpeed;

        if (obstaclePosition.X < -50)
        {
            obstaclePosition.X = 800;
            obstaclePosition.Y = random.Next(0, 350);
        }


        float scale = 0.2f;

        // 1. Önce normal kutuyu oluştur
        Rectangle ufoRect = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, (int)(playerTexture.Width * scale), (int)(playerTexture.Height * scale));

        // 2. SİHİRLİ KOD: Kutuyu her kenardan 15 piksel içeri daralt (Eksi sayı küçültür)
        ufoRect.Inflate(-15, -15);

        // Aynısını asteroid için yap
        Rectangle obstacleRect = new Rectangle((int)obstaclePosition.X, (int)obstaclePosition.Y, (int)(obstacleTexture.Width * scale), (int)(obstacleTexture.Height * scale));
        obstacleRect.Inflate(-15, -15);

        // Kontrol et
        if (ufoRect.Intersects(obstacleRect))
        {
            Exit();
        }

        else
        {
            // Skoru artır
            score++;
        }

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        float scale = 0.2f;

        _spriteBatch.Begin();
        _spriteBatch.Draw(playerTexture, playerPosition, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        _spriteBatch.Draw(obstacleTexture, obstaclePosition, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        _spriteBatch.DrawString(gameFont, "Skor: " + (score / 10), new Vector2(20, 20), Color.Black);
        _spriteBatch.End();
        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
