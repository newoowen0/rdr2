namespace One
{
    class PlayProf
    {
        public string playerName { private set; get; }
        public int maxlvl { private set; get; }
        public int score { private set; get; }

        public PlayProf(string playerName, int maxlvl, int score)
        {
            this.playerName = playerName;
            this.maxlvl = maxlvl;
            this.score = score;
        }

        public override string ToString()
        {
            return $"PlayerName: {playerName}, MaxLevel: {maxlvl}, Score: {score}";
        }

        public void Addlvl()
        {
            maxlvl++;
        }

        public void Addscore(int scoc)
        {
            score += scoc;
        }
    }
}
