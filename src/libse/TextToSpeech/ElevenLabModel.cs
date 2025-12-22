namespace Nikse.SubtitleEdit.Core.TextToSpeech
{
    public class ElevenLabModel
    {
        public string Voice { get; set; }
        public string Language { get; set; }
        public string Gender { get; set; }
        public string Model { get; set; }

        // ⭐ THÊM PROPERTY MỚI
        public int SortIndex { get; set; }

        public override string ToString()
        {
            return $"{Language} - {Voice} ({Gender})";
        }

        public ElevenLabModel(string language, string voice, string gender, string description, string useCase, string accent, string voiceId)
        {
            Voice = voice;
            Language = language;
            Gender = gender;
            Model = voiceId;
            // ⭐ MẶC ĐỊNH KHÔNG ĐÁNH SỐ
            SortIndex = 0;
            if (string.IsNullOrEmpty(language) && !string.IsNullOrEmpty(accent))
            {
                Language = accent;
            }
            // ⭐ MẶC ĐỊNH KHÔNG ĐÁNH SỐ
            SortIndex = 0;
        }
    }


    public class MiniMaxVoice
    {
        public string Voice { get; set; }
        public string DisplayName { get; set; }
        public string Language { get; set; }
        public string Gender { get; set; }
        public string Description { get; set; }

        // Thêm SortIndex giống ElevenLabModel
        public int SortIndex { get; set; }

        // ⭐ THÊM
        public AudioConfig AudioConfig { get; set; }

        public override string ToString()
        {
            return string.IsNullOrEmpty(DisplayName) ? Voice : DisplayName;
        }
    }
    public class AudioConfig
    {
        public double Speed { get; set; } = 1.0;
        public int Pitch { get; set; } = 0;
        public double Volume { get; set; } = 1.0;
    }
}

  
