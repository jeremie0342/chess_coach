namespace CoachChess.Concepts.TheTape
{
    [System.Serializable]
    public class GameSummary
    {
        public int id;
        public string played_at;
        public string color;
        public string result;
        public int? rating_mine;
        public string opponent;
        public int? opponent_rating;
        public int ply_count;
        public int blunders;
        public int mistakes;
        public int inaccuracies;
        public string opening_name;
        public string eco;
    }

    [System.Serializable]
    public class TapeResponse
    {
        public GameSummary[] games;
        public int total;
        public int offset;
        public int limit;
    }
}
