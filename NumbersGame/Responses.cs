namespace NumbersGame
{
    public static class Responses
    {
        public static readonly string[] TooLow = {
            "Tyvärr, det var för lågt. Försök igen!",
            "Nä, det var inte rätt. Testa ett högre tal!",
            "Fel gissning! Du kan klara det! Lite högre bara!",
            "Det var fel, gissa högre!"
        };

        public static readonly string[] TooHigh = {
            "Tyvärr, du gissade för högt.",
            "Det där blev ju inte rätt, talet är lägre!",
            "Fel gissning! Gissa lägre!",
            "Sablar! För högt gissat!"
        };

        public static readonly string[] Close = {
            "Oj, det var väldigt nära!",
            "Nu bränns det!"
        };

        public static readonly string[] Far = {
            "Oj, det var sjukt långt ifrån, försöker du ens?!",
            "Nu är det kallare än svalbard här.",
            "Nu var du långt ifrån!"
        };

        public static readonly string[] Correct = {
            "Wohoo! Du klarade det!",
            "Grattis! Du gissade rätt!",
            "Bra gissat! Det är helt rätt!",
            "Knäpp en bira du gissade rätt!",
            "Du har vunnit hela spelet!"
        };
    }
}