namespace Mission06_LastName.Models
{
    public static class SeedData
    {
        public static void EnsurePopulated(MovieCollectionContext context)
        {
            if (context.Movies.Any()) return;

            context.Movies.AddRange(
                new Movie
                {
                    Category = "Action",
                    Title = "The Dark Knight",
                    Year = 2008,
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = "",
                    Notes = "Classic"
                },
                new Movie
                {
                    Category = "Drama",
                    Title = "Interstellar",
                    Year = 2014,
                    Director = "Christopher Nolan",
                    Rating = "PG-13",
                    Edited = false,
                    LentTo = "",
                    Notes = "Space epic"
                },
                new Movie
                {
                    Category = "Comedy",
                    Title = "Napoleon Dynamite",
                    Year = 2004,
                    Director = "Jared Hess",
                    Rating = "PG",
                    Edited = false,
                    LentTo = "",
                    Notes = "BYU vibes"
                }
            );

            context.SaveChanges();
        }
    }
}
