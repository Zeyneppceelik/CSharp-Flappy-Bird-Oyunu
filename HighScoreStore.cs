using System;
using System.IO;
using System.Windows.Forms;

namespace FluppyBird
{
    /// <summary>
    /// En yüksek skoru uygulama klasöründeki highscore.txt dosyasında saklar.
    /// Dosya yoksa veya okunamazsa oyun 0 rekorla devam eder; uygulama çökmez.
    /// </summary>
    public class HighScoreStore
    {
        private readonly string _filePath;

        public HighScoreStore()
            : this(Path.Combine(Application.StartupPath, "highscore.txt"))
        {
        }

        public HighScoreStore(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>Kayıtlı rekoru okur. Dosya yoksa veya bozuksa 0 döner.</summary>
        public int Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return 0;

                string text = File.ReadAllText(_filePath).Trim();
                return int.TryParse(text, out int value) && value > 0 ? value : 0;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return 0;
            }
        }

        /// <summary>Rekoru dosyaya yazar. Başarısız olursa false döner.</summary>
        public bool Save(int highScore)
        {
            try
            {
                File.WriteAllText(_filePath, highScore.ToString());
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
