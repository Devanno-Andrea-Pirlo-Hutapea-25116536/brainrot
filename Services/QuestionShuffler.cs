namespace Brainrot.Services
{
    // Pengacak urutan soal per player.
    // Seed diturunkan secara deterministik dari quizId + playerId + jumlah soal,
    // sehingga:
    //  - player yang sama selalu mendapat urutan yang sama (konsisten antar
    //    instance aplikasi, refresh, maupun restart di tengah sesi),
    //  - hasilnya selalu permutasi persis dari daftar soal asal,
    //  - antar player urutannya umumnya berbeda.
    public static class QuestionShuffler
    {
        public static List<Question> Shuffle(IReadOnlyList<Question> questions, int quizId, int playerId)
        {
            var result = new List<Question>(questions);
            if (result.Count < 2) return result;

            int seed = unchecked(quizId * 397 ^ playerId * 7919 ^ result.Count);
            var rng = new Random(seed);

            // Fisher-Yates shuffle
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                Question tmp = result[i];
                result[i] = result[j];
                result[j] = tmp;
            }
            return result;
        }
    }
}
