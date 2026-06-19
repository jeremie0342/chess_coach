namespace CoachChess.Concepts.Constellation
{
    [System.Serializable]
    public class StyleDto
    {
        public float aggression;
        public float tactical_eye;
        public float positional;
        public float endgame_skill;
        public float time_management;
    }

    [System.Serializable]
    public class PersonalityDto
    {
        public string player;
        public StyleDto style;
        public string dominant_trait;
        public string closest_gm;
        public float closest_gm_similarity;
    }

    [System.Serializable]
    public class WeaknessDto
    {
        public int id;
        public string category;
        public string phase;
        public int occurrences;
        public float severity;
    }

    [System.Serializable]
    public class WeaknessListDto
    {
        public string player;
        public int count;
        public WeaknessDto[] weaknesses;
    }

    [System.Serializable]
    public class ProgressPointDto
    {
        public string taken_at;
        public int? rating_rapid;
        public int? rating_blitz;
        public int? rating_bullet;
    }

    [System.Serializable]
    public class ProgressDto
    {
        public string player;
        public int days;
        public ProgressPointDto[] series;
    }
}
