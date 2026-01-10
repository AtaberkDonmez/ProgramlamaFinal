using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace final;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    Texture2D playerTexture;

    Texture2D backgroundTexture;

    Texture2D cowTexture, astronautTexture;
    List<Collectible> collectibles = new List<Collectible>(); // Yeni listemiz

    int cowCount = 0;       // Toplanan inek sayısı
    int astronautCount = 0; // Toplanan astronot sayısı

    float spawnTimer = 0f;  // Zamanlayıcı
    float asteroidSpawnTimer = 0f;  // Asteroid spawn zamanlayıcısı
    Vector2 playerPosition;
    Vector2 playerVelocity;




    float bgPos = 0; // Tek bir ana pozisyonumuz olacak


    Texture2D obstacleTexture;
    List<Asteroid> asteroids = new List<Asteroid>(); // Asteroid listesi

    int score = 0;

    bool gameOver = false;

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

        // Font yükleme (bunu yapmıştık)
        gameFont = Content.Load<SpriteFont>("Score"); // Veya adı neyse

        backgroundTexture = Content.Load<Texture2D>("space");

        cowTexture = Content.Load<Texture2D>("cow");

        astronautTexture = Content.Load<Texture2D>("astronaut");





        // TODO: use this.Content to load your game content here


    }

    protected override void Update(GameTime gameTime)
    {
        // Çıkış tuşları
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // --- RESTART (YENİDEN BAŞLATMA) SİSTEMİ ---
        if (gameOver == true)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.R))
            {
                // 1. Oyuncuyu Sıfırla
                playerPosition = new Vector2(100, 100);
                playerVelocity = Vector2.Zero;

                // 2. Puanları Sıfırla
                score = 0;
                cowCount = 0;       // İnek sayacını sıfırla
                astronautCount = 0; // Astronot sayacını sıfırla
                bgPos = 0;          // Arkaplan pozisyonunu sıfırla
                spawnTimer = 0;     // Spawn zamanlaycısını sıfırla                asteroidSpawnTimer = 0; // Asteroid spawn zamanlayıcısını sıfırla
                // 3. EKRANDAKİ TÜM EŞYALARI VE ASTEROİDLERİ SİL (ÖNEMLİ!)
                collectibles.Clear();
                asteroids.Clear();

                // 4. Oyunu Başlat
                gameOver = false;
            }
            return; // Oyun bittiği için aşağıya inme, burdan dön.
        }

        // --- YENİ OYUNCU KONTROLÜ (WASD / OK TUŞLARI) ---

        // Her karede hızı sıfırla (Böylece tuşu bırakınca UFO zınk diye durur)
        playerVelocity = Vector2.Zero;
        float moveSpeed = 5f; // Hareket hızı

        var kstate = Keyboard.GetState();

        // YUKARI (W veya Yukarı Ok)
        if (kstate.IsKeyDown(Keys.W) || kstate.IsKeyDown(Keys.Up))
        {
            playerVelocity.Y = -moveSpeed;
        }

        // AŞAĞI (S veya Aşağı Ok)
        if (kstate.IsKeyDown(Keys.S) || kstate.IsKeyDown(Keys.Down))
        {
            playerVelocity.Y = moveSpeed;
        }

        // SOLA VE SAĞA HAREKET İPTAL EDİLDİ
        // (Yorum satırları olarak kaldı)
        // if (kstate.IsKeyDown(Keys.A) || kstate.IsKeyDown(Keys.Left))
        // {
        //     playerVelocity.X = -moveSpeed;
        // }
        // if (kstate.IsKeyDown(Keys.D) || kstate.IsKeyDown(Keys.Right))
        // {
        //     playerVelocity.X = moveSpeed;
        // }

        // Pozisyonu güncelle
        playerPosition += playerVelocity;

        // --- EKRAN SINIRLARI (Oyun alanından çıkamasın) ---
        // Y Sınırı (Tavan ve Taban)
        if (playerPosition.Y < 0) playerPosition.Y = 0;
        if (playerPosition.Y > 430) playerPosition.Y = 430; // 480 - UFO boyutu kadar

        // X Sınırı (Sol ve Sağ Duvar)
        if (playerPosition.X < 0) playerPosition.X = 0;
        if (playerPosition.X > 750) playerPosition.X = 750; // 800 - UFO boyutu kadar



        // Zemin ve Tavan
        if (playerPosition.Y > 400) { playerPosition.Y = 400; playerVelocity.Y = 0; }
        if (playerPosition.Y < 0) { playerPosition.Y = 0; playerVelocity.Y = 0; }

        // --- ZORLUK SEVİYESİ (SKORA BAĞLI) ---
        float difficultyMultiplier = 1f + (score / 10000f); // Skora göre zorluk seviyesi artar

        // --- ARKAPLAN HAREKETİ (HIZLANDIRILMIŞ) ---
        float bgSpeed = 3f * difficultyMultiplier; // Hızlanma efekti
        bgPos -= bgSpeed;
        if (bgPos <= -800)
        {
            bgPos = 0;
        }
        // --- ENGEL (ASTEROID) SPAWN (ÇOK SIK) ---
        float asteroidSpawnInterval = 0.8f / difficultyMultiplier; // Asteroidler makul sıklıkta spawn olur
        asteroidSpawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (asteroidSpawnTimer > asteroidSpawnInterval && asteroids.Count < 15) // Maksimum 15 asteroid
        {
            Asteroid newAsteroid = new Asteroid();
            // Y pozisyonunu sınırlandır - üst/alt kenarlardan kaçmasını engelle
            int safeY = random.Next(20, 460); // Ekranın tamamına spawn ol
            newAsteroid.Position = new Vector2(800, safeY);
            float asteroidBaseSpeed = 5f;
            newAsteroid.Speed = asteroidBaseSpeed * difficultyMultiplier; // Skora göre hızlı spawn
            asteroids.Add(newAsteroid);
            asteroidSpawnTimer = 0;
        }

        // --- ENGEL (ASTEROID) HAREKETİ (HIZLANDIRILMIŞ) ---
        float asteroidBaseSpeed2 = 5f;
        for (int i = asteroids.Count - 1; i >= 0; i--)
        {
            Asteroid ast = asteroids[i];
            ast.Speed = asteroidBaseSpeed2 * difficultyMultiplier; // Hız her frame güncellensin
            ast.Position.X -= ast.Speed;

            // Ekrandan çıkan asteroidleri sil
            if (ast.Position.X < -100)
            {
                asteroids.RemoveAt(i);
            }
        }

        // --- EŞYA (İNEK/ASTRONOT) OLUŞTURMA (SIKLILIĞI AZALTILDI) ---
        float spawnInterval = 2.5f / difficultyMultiplier; // Daha az sık spawn olur (1.5f -> 2.5f)
        spawnTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (spawnTimer > spawnInterval && collectibles.Count < 20) // Maksimum 20 collectible
        {
            Collectible item = new Collectible();
            item.Type = (random.Next(0, 2) == 0) ? ItemType.Cow : ItemType.Astronaut;
            item.Position = new Vector2(800, random.Next(50, 400));
            item.Rotation = 0f;
            float collectibleBaseSpeed = random.Next(4, 8);
            item.Speed = collectibleBaseSpeed * difficultyMultiplier; // Skora göre hızlı oluş
            collectibles.Add(item);
            spawnTimer = 0;
        }

        // --- EŞYA HAREKETİ VE TOPLAMA ---
        for (int i = collectibles.Count - 1; i >= 0; i--)
        {
            Collectible item = collectibles[i];


            item.Position.X -= item.Speed;

            // 2. Dönme Efekti
            item.Rotation += 0.05f;

            // 3. Çarpışma Kutusu
            Texture2D currentTexture = (item.Type == ItemType.Cow) ? cowTexture : astronautTexture;
            float itemScale = 0.1f;

            Rectangle itemRect = new Rectangle(
                (int)item.Position.X - (int)(currentTexture.Width * itemScale / 2),
                (int)item.Position.Y - (int)(currentTexture.Height * itemScale / 2),
                (int)(currentTexture.Width * itemScale),
                (int)(currentTexture.Height * itemScale)
            );

            Rectangle playerRect = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, (int)(playerTexture.Width * 0.2f), (int)(playerTexture.Height * 0.2f));
            playerRect.Inflate(-15, -15);

            // 4. Toplama
            if (playerRect.Intersects(itemRect))
            {
                if (item.Type == ItemType.Cow) cowCount++;
                else astronautCount++;

                collectibles.RemoveAt(i); // Toplanınca sil
            }
            else if (item.Position.X < -100)
            {
                collectibles.RemoveAt(i); // Ekrandan çıkınca sil
            }
        }

        // --- OYUN BİTİŞ KONTROLÜ (Asteroit Çarpışması) ---
        Rectangle killRect = new Rectangle((int)playerPosition.X, (int)playerPosition.Y, (int)(playerTexture.Width * 0.2f), (int)(playerTexture.Height * 0.2f));
        killRect.Inflate(-15, -15);

        bool hitByAsteroid = false;
        foreach (Asteroid ast in asteroids)
        {
            Rectangle obstacleRect = new Rectangle((int)ast.Position.X, (int)ast.Position.Y, (int)(obstacleTexture.Width * 0.4f), (int)(obstacleTexture.Height * 0.4f));
            obstacleRect.Inflate(-15, -15);
            if (killRect.Intersects(obstacleRect))
            {
                hitByAsteroid = true;
                break;
            }
        }

        if (hitByAsteroid)
        {
            gameOver = true;
        }
        else
        {
            score++; // Hayatta kaldığın her an puan artar
        }

        base.Update(gameTime);
    }



    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black); // Mavi rengi sildik, siyah yaptık (resim yüklenmezse diye)

        float ufoScale = 0.2f;
        float asteroidScale = 0.4f;

        _spriteBatch.Begin();

        // 1. ÖNCE ARKA PLAN ÇİZİLİR (YENİ YÖNTEM)
        // Birinci parça: Ana pozisyonda (bgPos) çizilir.
        _spriteBatch.Draw(backgroundTexture, new Rectangle((int)bgPos, 0, 800, 480), Color.White);

        // İkinci parça: Birincinin tam bittiği yerden (bgPos + 800) başlar.
        // Böylece arada asla boşluk kalamaz.
        _spriteBatch.Draw(backgroundTexture, new Rectangle((int)bgPos + 800, 0, 800, 480), Color.White);

        // ... kodun geri kalanı aynı ...

        // 2. SONRA OYUNCU VE ENGELLER
        _spriteBatch.Draw(playerTexture, playerPosition, null, Color.White, 0f, Vector2.Zero, ufoScale, SpriteEffects.None, 0f);

        // Tüm asteroidleri çiz
        foreach (Asteroid ast in asteroids)
        {
            _spriteBatch.Draw(obstacleTexture, ast.Position, null, Color.White, 0f, Vector2.Zero, asteroidScale, SpriteEffects.None, 0f);
        }

        // 3. EN SON YAZILAR (En üstte görünsün diye)
        _spriteBatch.DrawString(gameFont, "Score: " + (score / 10), new Vector2(20, 20), Color.White);

        foreach (Collectible item in collectibles)
        {
            // Hangi resmi çizeceğiz?
            Texture2D textureToDraw = (item.Type == ItemType.Cow) ? cowTexture : astronautTexture;

            // Resmin merkez noktasını bul (Dönme ekseni)
            Vector2 origin = new Vector2(textureToDraw.Width / 2, textureToDraw.Height / 2);

            _spriteBatch.Draw(
                textureToDraw,
                item.Position,
                null,
                Color.White,
                item.Rotation, // Dönme açısını buraya veriyoruz
                origin,        // Merkez noktası (Çok önemli!)
                0.1f,          // Scale (Küçültme)
                SpriteEffects.None,
                0f
            );
        }

        // UI: Ekrana sayıları yaz
        _spriteBatch.DrawString(gameFont, "Cow: " + cowCount, new Vector2(20, 60), Color.Yellow);
        _spriteBatch.DrawString(gameFont, "Astronaut: " + astronautCount, new Vector2(20, 90), Color.Cyan);

        // Yazıyı beyaz yaptım uzayda görünsün diye

        if (gameOver == true)
        {
            // Ortaya "OYUN BITTI" yazalım
            _spriteBatch.DrawString(gameFont, "OYUN BITTI! Tekrar icin R'ye bas", new Vector2(200, 200), Color.Red);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    // Türleri belirleyelim
    public enum ItemType { Cow, Astronaut }

    // Eşya sınıfı
    public class Collectible
    {
        public Vector2 Position;  // Nerede?
        public ItemType Type;     // İnek mi Astronot mu?
        public float Rotation;    // Kaç derece döndü?

        public float Speed;
    }

    // Asteroid sınıfı
    public class Asteroid
    {
        public Vector2 Position;
        public float Speed;
    }
}
