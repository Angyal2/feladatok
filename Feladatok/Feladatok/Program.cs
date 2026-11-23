using Collections;

namespace Feladatok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> napiLatogatokSzama = new List<int>() { 15, 68, 77, 67 };

            foreach (int latogatok in napiLatogatokSzama)
            {
                Console.WriteLine(latogatok);
            }

            //Hány szám van a listában

            int counter = napiLatogatokSzama.Count;
            Console.WriteLine(counter);

            //Elemek kitörlése a listából

            napiLatogatokSzama.Remove(68);

            //berakja a 100-at a 2. helyre a listában

            napiLatogatokSzama.Insert(1, 100);

            //sorrendbe rakja a listát

            napiLatogatokSzama.Sort();

            //keresi a 100-at a listában és visszaadja az indexét

            napiLatogatokSzama.IndexOf(100);

            //megforditja a listát

            napiLatogatokSzama.Reverse();

            //törli az összes elemet a listából

            napiLatogatokSzama.Clear();

            Console.WriteLine("----MASODIK FELADAT RÉSZ-----");

            //12 FELADAT

            Director jackson = new Director() { Name = "Jackson" };
            Director kurosawa = new Director() { Name = "Kurosawa" };
            Director scott = new Director() { Name = "Scott" };

            //13 FELADAT

            Movie abc = new Movie() { Title = "abc", Length = 123, Directo = jackson };
            Movie abcd = new Movie() { Title = "abcd", Length = 230, Directo = jackson };
            Movie samurai = new Movie() { Title = "samurai", Length = 89, Directo = kurosawa };
            Movie alien = new Movie() { Title = "alien", Length = 117, Directo = scott };
            Movie runner = new Movie() { Title = "runner", Length = 117, Directo = scott };
            //14 FELADAT
            List<Movie> movies = new List<Movie>() { abc, abcd, samurai, alien, runner };
            //15. FELADAT (asszem kajakra mar nem vagom )
            foreach (Movie movie in movies)
            {
                Console.WriteLine($"A film címe: {movie.Title} \n");
            }
            int moviesNum = movies.Count();
            Console.WriteLine($"A filmek száma: {moviesNum} \n");

            if (movies.Contains(samurai))
            {
                Console.WriteLine("Igen, benne VOLT HAHA!! \n");
                movies.Remove(samurai);
            }
            else { Console.WriteLine(" nuh uh ! \n"); }

            foreach (Movie movie in movies)
            {
                Console.WriteLine($"A film címe: {movie.Title} \n");
            }

            //16.FELADAT

            Movie Sonic3 = new Movie() { Title = "Sonic3", Length = 120, Directo = scott };

            movies.Add(Sonic3);

            foreach (var item in movies)
            {
                Console.WriteLine(item.Title);
            }
            //17. FELADAT

            foreach (var item in movies)
            {

                Console.WriteLine($"A film címe: {item.Title} \n Film hossza: {item.Length}");
            }

            // 18. FELADAT

            movies.Sort((x, y) => x.Length.CompareTo(y.Length));
            Console.WriteLine($"Legrövidebb film: {movies[0].Title}");
            //19   . FELADAT
            movies.Reverse();

            foreach (var item in movies) {
                Console.WriteLine($"Leghosszabb film: {movies[0].Title}");
            }

            //20. FELADAT

            Console.WriteLine($"Második film a listában: {movies[1].Title}, {movies[2].Directo}");

            //21.FELADAT
            counter = 0;
            foreach (var item in movies) 
            {
                
                counter = counter + item.Length;
            }
            counter = counter / movies.Count;
            Console.WriteLine($"Filmek hosszának átlaga: {counter}");

            //22. FELADAT

            counter = 0;
            foreach (var item in movies)
            {

                counter = item.Title.Length;
                if (item.Title.Length > counter)
                {
                    counter = item.Title.Length;
                }
                if (item.Title.Length == counter)
                {
                    Console.WriteLine($" A {counter} és az {item} a leghosszabb cimü film");
                }
                Console.WriteLine($"a leghpsszabb cimu film a(z) {counter}");

                //23.FELADAT
                foreach (var item1 in movies)
                {
                    Console.WriteLine($"A Film Cime: {item1.Title}, Hossza: {item1.Length} , Rendezője: {item1.Directo} \n");
                }
                
            }
        }
    }
}
