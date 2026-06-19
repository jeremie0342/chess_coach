namespace CoachChess.Concepts.MissionControl
{
    [System.Serializable]
    public class PlayMoveDto
    {
        public int ply;
        public bool is_user;
        public string san;
        public string uci;
        public string fen_after;
        public int? eval_cp;
        public int? eval_mate;
    }

    [System.Serializable]
    public class PlaySessionDto
    {
        public int id;
        public string title;
        public string user_color;
        public string starting_fen;
        public string current_fen;
        public string status;
        public string result_reason;
        public int ply;
        public int sf_skill_level;
        public int? sf_elo;
        public PlayMoveDto[] moves;
    }

    [System.Serializable]
    public class MoveResponseDto
    {
        public bool accepted;
        public string error;
        public string user_uci;
        public string user_san;
        public string engine_uci;
        public string engine_san;
        public string current_fen;
        public string status;
        public int? eval_cp;
        public int? eval_mate;
    }
}
