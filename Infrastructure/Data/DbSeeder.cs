using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public static class DbSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // Seed Users
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com", PasswordHash = "$2a$11$zEX5P8Qp3A2LzXKITmis/uY3xjP4FO0kTJ9liz.3tsynP799iAAmK", Country = "USA", Role = "admin", IsActive = true, IsDeleted = false, Token = "" }
            );

            // Seed Artist
            modelBuilder.Entity<Artist>().HasData(
                // Solo Artist
                new Artist { Id = 1, StageName = "Young Nudy", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2014), ActiveEnd = null, Birthday = new DateTime(1992, 12, 17), FirstName = "Quantavious", LastName = "Thomas", ImageUrl = "artists_photo/young-nudy.jpg" },
                new Artist { Id = 2, StageName = "2Pac", Type = "person", Location = "New York, NY", ActiveStart = new DateTime(1988), ActiveEnd = new DateTime(1996, 9, 13), Birthday = new DateTime(1971, 6, 16), FirstName = "Tupac", LastName = "Shakur", ImageUrl = "artists_photo/2pac.jpg" },
                new Artist { Id = 3, StageName = "6ix9ine", Type = "person", Location = "Brooklyn, NY", ActiveStart = new DateTime(2014), ActiveEnd = null, Birthday = new DateTime(1996, 5, 8), FirstName = "Daniel", LastName = "Hernandez", ImageUrl = "artists_photo/6ix9ine.jpg" },
                new Artist { Id = 4, StageName = "21 Savage", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2013), ActiveEnd = null, Birthday = new DateTime(1992, 10, 22), FirstName = "Shéyaa", LastName = "Bin Abraham-Joseph", ImageUrl = "artists_photo/21-savage.jpg" },
                new Artist { Id = 5, StageName = "Adam Port", Type = "person", Location = "Berlin, Germany", ActiveStart = new DateTime(2005), ActiveEnd = null, Birthday = new DateTime(1985, 3, 15), FirstName = "Adam", LastName = "Port", ImageUrl = "artists_photo/adam-port.jpg" },
                new Artist { Id = 6, StageName = "AdelinMM", Type = "person", Location = "Romania", ActiveStart = new DateTime(2020), ActiveEnd = null, Birthday = new DateTime(1998, 7, 12), FirstName = "Adelin", LastName = "Moldovan", ImageUrl = "artists_photo/adelinmm.jpg" },
                new Artist { Id = 7, StageName = "AMI", Type = "person", Location = "Romania", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(1996, 4, 8), FirstName = "Ami", LastName = "Munteanu", ImageUrl = "artists_photo/ami.jpg" },
                new Artist { Id = 8, StageName = "Amice", Type = "person", Location = "Romania", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1997, 9, 22), FirstName = "Amice", LastName = "Popescu", ImageUrl = "artists_photo/amice.jpg" },
                new Artist { Id = 9, StageName = "A$AP Ferg", Type = "person", Location = "Harlem, NY", ActiveStart = new DateTime(2007), ActiveEnd = null, Birthday = new DateTime(1988, 10, 20), FirstName = "Darold", LastName = "Ferguson Jr.", ImageUrl = "artists_photo/asap-ferg.jpg" },
                new Artist { Id = 10, StageName = "A$AP Rocky", Type = "person", Location = "Harlem, NY", ActiveStart = new DateTime(2007), ActiveEnd = null, Birthday = new DateTime(1988, 10, 3), FirstName = "Rakim", LastName = "Mayers", ImageUrl = "artists_photo/asap-rocky.jpg" },
                new Artist { Id = 11, StageName = "Blueface", Type = "person", Location = "Los Angeles, CA", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(1997, 1, 20), FirstName = "Johnathan", LastName = "Porter", ImageUrl = "artists_photo/blueface.jpg" },
                new Artist { Id = 12, StageName = "BNYX®", Type = "person", Location = "USA", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(1999, 6, 14), FirstName = "Benjamin", LastName = "York", ImageUrl = "artists_photo/bnyx.jpg" },
                new Artist { Id = 13, StageName = "Cheloo", Type = "person", Location = "Bucharest, Romania", ActiveStart = new DateTime(1998), ActiveEnd = null, Birthday = new DateTime(1974, 7, 7), FirstName = "Catalin", LastName = "Alexe", ImageUrl = "artists_photo/cheloo.jpg" },
                new Artist { Id = 14, StageName = "Comethazine", Type = "person", Location = "St. Louis, MO", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(1998, 7, 6), FirstName = "Frank", LastName = "Childress", ImageUrl = "artists_photo/comethazine.jpg" },
                new Artist { Id = 15, StageName = "Coolio", Type = "person", Location = "Monessen, PA", ActiveStart = new DateTime(1987), ActiveEnd = new DateTime(2022, 9, 28), Birthday = new DateTime(1963, 8, 1), FirstName = "Artis Leon", LastName = "Ivey Jr.", ImageUrl = "artists_photo/coolio.jpg" },
                new Artist { Id = 16, StageName = "Costel Biju", Type = "person", Location = "Romania", ActiveStart = new DateTime(2005), ActiveEnd = null, Birthday = new DateTime(1975, 3, 20), FirstName = "Costel", LastName = "Biju", ImageUrl = "artists_photo/costel-biju.jpg" },
                new Artist { Id = 17, StageName = "dadanny", Type = "person", Location = "USA", ActiveStart = new DateTime(2020), ActiveEnd = null, Birthday = new DateTime(2001, 8, 15), FirstName = "Danny", LastName = "Rodriguez", ImageUrl = "artists_photo/dadanny.jpg" },
                new Artist { Id = 18, StageName = "Dani Mocanu", Type = "person", Location = "Romania", ActiveStart = new DateTime(2016), ActiveEnd = null, Birthday = new DateTime(1992, 11, 5), FirstName = "Daniel", LastName = "Mocanu", ImageUrl = "artists_photo/dani-mocanu.jpg" },
                new Artist { Id = 19, StageName = "Destroy Lonely", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(2001, 7, 30), FirstName = "Bobby", LastName = "Sandimanie III", ImageUrl = "artists_photo/destroy-lonely.jpg" },
                new Artist { Id = 20, StageName = "Dr. Dre", Type = "person", Location = "Compton, CA", ActiveStart = new DateTime(1985), ActiveEnd = null, Birthday = new DateTime(1965, 2, 18), FirstName = "Andre", LastName = "Young", ImageUrl = "artists_photo/dr-dre.jpg" },
                new Artist { Id = 21, StageName = "Drake", Type = "person", Location = "Toronto, Canada", ActiveStart = new DateTime(2006), ActiveEnd = null, Birthday = new DateTime(1986, 10, 24), FirstName = "Aubrey", LastName = "Graham", ImageUrl = "artists_photo/drake.jpg" },
                new Artist { Id = 22, StageName = "Ducu Bertzi", Type = "person", Location = "Romania", ActiveStart = new DateTime(2000), ActiveEnd = null, Birthday = new DateTime(1970, 5, 12), FirstName = "Ducu", LastName = "Bertzi", ImageUrl = "artists_photo/ducu-bertzi.jpg" },
                new Artist { Id = 23, StageName = "Ed Sheeran", Type = "person", Location = "Halifax, England", ActiveStart = new DateTime(2004), ActiveEnd = null, Birthday = new DateTime(1991, 2, 17), FirstName = "Edward", LastName = "Sheeran", ImageUrl = "artists_photo/ed-sheeran.jpg" },
                new Artist { Id = 24, StageName = "Eminem", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(1988), ActiveEnd = null, Birthday = new DateTime(1972, 10, 17), FirstName = "Marshall", LastName = "Mathers III", ImageUrl = "artists_photo/eminem.jpg" },
                new Artist { Id = 25, StageName = "Florin Salam", Type = "person", Location = "Bucharest, Romania", ActiveStart = new DateTime(1992), ActiveEnd = null, Birthday = new DateTime(1979, 10, 1), FirstName = "Florin", LastName = "Salam", ImageUrl = "artists_photo/florin-salam.jpg" },
                new Artist { Id = 26, StageName = "Future", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2010), ActiveEnd = null, Birthday = new DateTime(1983, 11, 20), FirstName = "Nayvadius", LastName = "Wilburn", ImageUrl = "artists_photo/future.jpg" },
                new Artist { Id = 27, StageName = "George Hora", Type = "person", Location = "Romania", ActiveStart = new DateTime(1985), ActiveEnd = null, Birthday = new DateTime(1965, 8, 14), FirstName = "George", LastName = "Hora", ImageUrl = "artists_photo/george-hora.jpg" },
                new Artist { Id = 28, StageName = "Glockboyz Teejaee", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1999, 2, 8), FirstName = "Teejae", LastName = "Johnson", ImageUrl = "artists_photo/glockboyz-teejaee.jpg" },
                new Artist { Id = 29, StageName = "GloRilla", Type = "person", Location = "Memphis, Tennessee", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(1999, 7, 28), FirstName = "Gloria", LastName = "Woods", ImageUrl = "artists_photo/glorilla.jpg" },
                new Artist { Id = 30, StageName = "Ice Cube", Type = "person", Location = "Los Angeles, CA", ActiveStart = new DateTime(1986), ActiveEnd = null, Birthday = new DateTime(1969, 6, 15), FirstName = "O'Shea", LastName = "Jackson Sr.", ImageUrl = "artists_photo/ice-cube.jpg" },
                new Artist { Id = 31, StageName = "J. Cole", Type = "person", Location = "Fayetteville, NC", ActiveStart = new DateTime(2007), ActiveEnd = null, Birthday = new DateTime(1985, 1, 28), FirstName = "Jermaine", LastName = "Cole", ImageUrl = "artists_photo/j-cole.jpg" },
                new Artist { Id = 32, StageName = "JENNIE", Type = "person", Location = "Seoul, South Korea", ActiveStart = new DateTime(2016), ActiveEnd = null, Birthday = new DateTime(1996, 1, 16), FirstName = "Kim", LastName = "Jennie", ImageUrl = "artists_photo/jennie.jpg" },
                new Artist { Id = 33, StageName = "Kamelia", Type = "person", Location = "Bulgaria", ActiveStart = new DateTime(2005), ActiveEnd = null, Birthday = new DateTime(1987, 4, 2), FirstName = "Kamelia", LastName = "Vladimirova", ImageUrl = "artists_photo/kamelia.jpg" },
                new Artist { Id = 34, StageName = "Kendrick Lamar", Type = "person", Location = "Compton, CA", ActiveStart = new DateTime(2004), ActiveEnd = null, Birthday = new DateTime(1987, 6, 17), FirstName = "Kendrick", LastName = "Duckworth", ImageUrl = "artists_photo/kendrick-lamar.jpg" },
                new Artist { Id = 35, StageName = "Kid Cudi", Type = "person", Location = "Cleveland, Ohio", ActiveStart = new DateTime(2003), ActiveEnd = null, Birthday = new DateTime(1984, 1, 30), FirstName = "Scott", LastName = "Mescudi", ImageUrl = "artists_photo/kid-cudi.jpg" },
                new Artist { Id = 36, StageName = "King Von", Type = "person", Location = "Chicago, Illinois", ActiveStart = new DateTime(2018), ActiveEnd = new DateTime(2020, 11, 6), Birthday = new DateTime(1994, 8, 9), FirstName = "Dayvon", LastName = "Bennett", ImageUrl = "artists_photo/king-von.jpg" },
                new Artist { Id = 37, StageName = "L.V.", Type = "person", Location = "Los Angeles, CA", ActiveStart = new DateTime(1990), ActiveEnd = null, Birthday = new DateTime(1960, 9, 15), FirstName = "Larry", LastName = "Sanders", ImageUrl = "artists_photo/l-v.jpg" },
                new Artist { Id = 38, StageName = "Lazar", Type = "person", Location = "Romania", ActiveStart = new DateTime(2010), ActiveEnd = null, Birthday = new DateTime(1988, 12, 3), FirstName = "Lazar", LastName = "Popescu", ImageUrl = "artists_photo/lazar.jpg" },
                new Artist { Id = 39, StageName = "Lil Baby", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(1994, 12, 3), FirstName = "Dominique", LastName = "Jones", ImageUrl = "artists_photo/lil-baby.jpg" },
                new Artist { Id = 40, StageName = "Lil Mabu", Type = "person", Location = "New York, NY", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(2005, 4, 4), FirstName = "Matthew", LastName = "DeLuca", ImageUrl = "artists_photo/lil-mabu.jpg" },
                new Artist { Id = 41, StageName = "Lil Uzi Vert", Type = "person", Location = "Philadelphia, PA", ActiveStart = new DateTime(2010), ActiveEnd = null, Birthday = new DateTime(1995, 7, 31), FirstName = "Symere", LastName = "Woods", ImageUrl = "artists_photo/lil-uzi-vert.jpg" },
                new Artist { Id = 42, StageName = "Lil Yachty", Type = "person", Location = "Mableton, Georgia", ActiveStart = new DateTime(2015), ActiveEnd = null, Birthday = new DateTime(1997, 8, 23), FirstName = "Miles", LastName = "McCollum", ImageUrl = "artists_photo/lil-yachty.jpg" },
                new Artist { Id = 43, StageName = "Lily Rose Depp", Type = "person", Location = "Paris, France", ActiveStart = new DateTime(2015), ActiveEnd = null, Birthday = new DateTime(1999, 5, 27), FirstName = "Lily-Rose", LastName = "Depp", ImageUrl = "artists_photo/lily-rose-depp.jpg" },
                new Artist { Id = 44, StageName = "Metro Boomin", Type = "person", Location = "St. Louis, MO", ActiveStart = new DateTime(2009), ActiveEnd = null, Birthday = new DateTime(1993, 9, 16), FirstName = "Leland", LastName = "Wayne", ImageUrl = "artists_photo/metro-boomin.jpg" },
                new Artist { Id = 45, StageName = "Moneybagg Yo", Type = "person", Location = "Memphis, Tennessee", ActiveStart = new DateTime(2012), ActiveEnd = null, Birthday = new DateTime(1991, 9, 22), FirstName = "DeMario", LastName = "White Jr.", ImageUrl = "artists_photo/moneybagg-yo.jpg" },
                new Artist { Id = 46, StageName = "Nile Rodgers", Type = "person", Location = "New York, NY", ActiveStart = new DateTime(1970), ActiveEnd = null, Birthday = new DateTime(1952, 9, 19), FirstName = "Nile", LastName = "Rodgers", ImageUrl = "artists_photo/nile-rodgers.jpg" },
                new Artist { Id = 47, StageName = "NLE Choppa", Type = "person", Location = "Memphis, Tennessee", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(2002, 11, 1), FirstName = "Bryson", LastName = "Potts", ImageUrl = "artists_photo/nle-choppa.jpg" },
                new Artist { Id = 48, StageName = "Offset", Type = "person", Location = "Lawrenceville, Georgia", ActiveStart = new DateTime(2008), ActiveEnd = null, Birthday = new DateTime(1991, 12, 14), FirstName = "Kiari", LastName = "Cephus", ImageUrl = "artists_photo/offset.jpg" },
                new Artist { Id = 49, StageName = "OnFully", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(2000, 3, 12), FirstName = "Marcus", LastName = "Fuller", ImageUrl = "artists_photo/onfully.jpg" },
                new Artist { Id = 50, StageName = "Orso", Type = "person", Location = "Berlin, Germany", ActiveStart = new DateTime(2015), ActiveEnd = null, Birthday = new DateTime(1990, 7, 8), FirstName = "Orso", LastName = "Mueller", ImageUrl = "artists_photo/orso.jpg" },
                new Artist { Id = 51, StageName = "Pharrell Williams", Type = "person", Location = "Virginia Beach, VA", ActiveStart = new DateTime(1992), ActiveEnd = null, Birthday = new DateTime(1973, 4, 5), FirstName = "Pharrell", LastName = "Williams", ImageUrl = "artists_photo/pharrell-williams.jpg" },
                new Artist { Id = 52, StageName = "Phil Collins", Type = "person", Location = "London, England", ActiveStart = new DateTime(1970), ActiveEnd = null, Birthday = new DateTime(1951, 1, 30), FirstName = "Philip", LastName = "Collins", ImageUrl = "artists_photo/phil-collins.jpg" },
                new Artist { Id = 53, StageName = "Pitbull", Type = "person", Location = "Miami, Florida", ActiveStart = new DateTime(2001), ActiveEnd = null, Birthday = new DateTime(1981, 1, 15), FirstName = "Armando", LastName = "Perez", ImageUrl = "artists_photo/pitbull.jpg" },
                new Artist { Id = 54, StageName = "Playboi Carti", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2011), ActiveEnd = null, Birthday = new DateTime(1996, 9, 13), FirstName = "Jordan", LastName = "Carter", ImageUrl = "artists_photo/playboi-carti.jpg" },
                new Artist { Id = 55, StageName = "Post Malone", Type = "person", Location = "Syracuse, NY", ActiveStart = new DateTime(2013), ActiveEnd = null, Birthday = new DateTime(1995, 7, 4), FirstName = "Austin", LastName = "Post", ImageUrl = "artists_photo/post-malone.jpg" },
                new Artist { Id = 56, StageName = "Puya", Type = "person", Location = "Bucharest, Romania", ActiveStart = new DateTime(1997), ActiveEnd = null, Birthday = new DateTime(1978, 11, 25), FirstName = "Dragos", LastName = "Gardescu", ImageUrl = "artists_photo/puya.jpg" },
                new Artist { Id = 57, StageName = "Quavo", Type = "person", Location = "Athens, Georgia", ActiveStart = new DateTime(2008), ActiveEnd = null, Birthday = new DateTime(1991, 4, 2), FirstName = "Quavious", LastName = "Marshall", ImageUrl = "artists_photo/quavo.jpg" },
                new Artist { Id = 58, StageName = "Resentvul", Type = "person", Location = "Romania", ActiveStart = new DateTime(2020), ActiveEnd = null, Birthday = new DateTime(2001, 6, 18), FirstName = "Alex", LastName = "Resentvul", ImageUrl = "artists_photo/resentvul.jpg" },
                new Artist { Id = 59, StageName = "Rio Da Yung Og", Type = "person", Location = "Flint, Michigan", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1998, 5, 11), FirstName = "Rio", LastName = "Johnson", ImageUrl = "artists_photo/rio-da-yung-og.jpg" },
                new Artist { Id = 60, StageName = "Rocko", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2002), ActiveEnd = null, Birthday = new DateTime(1979, 12, 28), FirstName = "Rodney", LastName = "Hill Jr.", ImageUrl = "artists_photo/rocko.jpg" },
                new Artist { Id = 61, StageName = "Ski Mask The Slump God", Type = "person", Location = "Fort Lauderdale, FL", ActiveStart = new DateTime(2013), ActiveEnd = null, Birthday = new DateTime(1996, 4, 18), FirstName = "Stokeley", LastName = "Goulbourne", ImageUrl = "artists_photo/ski-mask-the-slump-god.jpg" },
                new Artist { Id = 62, StageName = "Stryv", Type = "person", Location = "Berlin, Germany", ActiveStart = new DateTime(2016), ActiveEnd = null, Birthday = new DateTime(1992, 9, 25), FirstName = "Stefan", LastName = "Stryv", ImageUrl = "artists_photo/stryv.jpg" },
                new Artist { Id = 63, StageName = "Stunna 4 Vegas", Type = "person", Location = "Salisbury, NC", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(1996, 1, 1), FirstName = "Khalick", LastName = "Caldwell", ImageUrl = "artists_photo/stunna-4-vegas.jpg" },
                new Artist { Id = 64, StageName = "Summer Walker", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1996, 4, 11), FirstName = "Summer", LastName = "Walker", ImageUrl = "artists_photo/summer-walker.jpg" },
                new Artist { Id = 65, StageName = "tana", Type = "person", Location = "USA", ActiveStart = new DateTime(2020), ActiveEnd = null, Birthday = new DateTime(2002, 3, 7), FirstName = "Tana", LastName = "Rodriguez", ImageUrl = "artists_photo/tana.jpg" },
                new Artist { Id = 66, StageName = "Tee Grizzley", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(2016), ActiveEnd = null, Birthday = new DateTime(1994, 3, 23), FirstName = "Terry", LastName = "Wallace Jr.", ImageUrl = "artists_photo/tee-grizzley.jpg" },
                new Artist { Id = 67, StageName = "The Godfather", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(2015), ActiveEnd = null, Birthday = new DateTime(1988, 8, 20), FirstName = "Marcus", LastName = "Thompson", ImageUrl = "artists_photo/the-godfather.jpg" },
                new Artist { Id = 68, StageName = "The Notorious B.I.G.", Type = "person", Location = "Brooklyn, NY", ActiveStart = new DateTime(1992), ActiveEnd = new DateTime(1997, 3, 9), Birthday = new DateTime(1972, 5, 21), FirstName = "Christopher", LastName = "Wallace", ImageUrl = "artists_photo/the-notorious-b-i-g.jpg" },
                new Artist { Id = 69, StageName = "The Weeknd", Type = "person", Location = "Toronto, Canada", ActiveStart = new DateTime(2010), ActiveEnd = null, Birthday = new DateTime(1990, 2, 16), FirstName = "Abel", LastName = "Tesfaye", ImageUrl = "artists_photo/the-weeknd.jpg" },
                new Artist { Id = 70, StageName = "Travis Scott", Type = "person", Location = "Houston, Texas", ActiveStart = new DateTime(2008), ActiveEnd = null, Birthday = new DateTime(1991, 4, 30), FirstName = "Jacques", LastName = "Webster II", ImageUrl = "artists_photo/travis-scott.jpg" },
                new Artist { Id = 71, StageName = "Trevor Daniel", Type = "person", Location = "Houston, Texas", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1994, 9, 28), FirstName = "Trevor", LastName = "Daniel Neill", ImageUrl = "artists_photo/trevor-daniel.jpg" },
                new Artist { Id = 72, StageName = "Tyler, The Creator", Type = "person", Location = "Ladera Heights, CA", ActiveStart = new DateTime(2007), ActiveEnd = null, Birthday = new DateTime(1991, 3, 6), FirstName = "Tyler", LastName = "Okonma", ImageUrl = "artists_photo/tyler-the-creator.jpg" },
                new Artist { Id = 73, StageName = "Tzanca Uraganu", Type = "person", Location = "Romania", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1999, 7, 15), FirstName = "Ciprian", LastName = "Nemes", ImageUrl = "artists_photo/tzanca-uraganu.jpg" },
                new Artist { Id = 74, StageName = "Wiz Khalifa", Type = "person", Location = "Minot, ND", ActiveStart = new DateTime(2005), ActiveEnd = null, Birthday = new DateTime(1987, 9, 8), FirstName = "Cameron", LastName = "Thomaz", ImageUrl = "artists_photo/wiz-khalifa.jpg" },
                new Artist { Id = 75, StageName = "Yeat", Type = "person", Location = "Irvine, CA", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(2000, 2, 26), FirstName = "Noah", LastName = "Smith", ImageUrl = "artists_photo/yeat.jpg" },
                new Artist { Id = 76, StageName = "YN Jay", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(1999, 4, 25), FirstName = "Jaylien", LastName = "Wesley", ImageUrl = "artists_photo/yn-jay.jpg" },
                new Artist { Id = 77, StageName = "YNW Melly", Type = "person", Location = "Gifford, FL", ActiveStart = new DateTime(2016), ActiveEnd = null, Birthday = new DateTime(1999, 5, 1), FirstName = "Jamell", LastName = "Demons", ImageUrl = "artists_photo/ynw-melly.jpg" },
                new Artist { Id = 78, StageName = "Young Thug", Type = "person", Location = "Atlanta, Georgia", ActiveStart = new DateTime(2011), ActiveEnd = null, Birthday = new DateTime(1991, 8, 16), FirstName = "Jeffery", LastName = "Williams", ImageUrl = "artists_photo/young-thug.jpg" },
                new Artist { Id = 79, StageName = "yvngxchris", Type = "person", Location = "USA", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(2002, 11, 12), FirstName = "Christopher", LastName = "Young", ImageUrl = "artists_photo/yvngxchris.jpg" },
                new Artist { Id = 80, StageName = "Fetty Wap", Type = "person", Location = "Paterson, NJ", ActiveStart = new DateTime(2013), ActiveEnd = null, Birthday = new DateTime(1991, 6, 7), FirstName = "Willie", LastName = "Maxwell II", ImageUrl = "artists_photo/fetty-wap.jpg" },
                new Artist { Id = 99, StageName = "Matoma", Type = "person", Location = "Norway", ActiveStart = new DateTime(2013), ActiveEnd = null, Birthday = new DateTime(1991, 5, 9), FirstName = "Tom", LastName = "Stræte Lagergren", ImageUrl = "artists_photo/matoma.jpg" },
                new Artist { Id = 100, StageName = "Baby Keem", Type = "person", Location = "Las Vegas, Nevada", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(2000, 10, 22), FirstName = "Hykeem", LastName = "Carter Jr.", ImageUrl = "artists_photo/baby-keem.jpg" },
                new Artist { Id = 101, StageName = "Lukas Graham", Type = "person", Location = "Copenhagen, Denmark", ActiveStart = new DateTime(2011), ActiveEnd = null, Birthday = new DateTime(1988, 9, 18), FirstName = "Lukas", LastName = "Forchhammer", ImageUrl = "artists_photo/lukas-graham.jpg" },
                new Artist { Id = 102, StageName = "A Boogie wit da Hoodie", Type = "person", Location = "Bronx, NY", ActiveStart = new DateTime(2016), ActiveEnd = null, Birthday = new DateTime(1995, 12, 6), FirstName = "Artist", LastName = "Higgins", ImageUrl = "artists_photo/a-boogie-wit-da-hoodie.jpg" },
                new Artist { Id = 103, StageName = "Gotye", Type = "person", Location = "Brussels, Belgium", ActiveStart = new DateTime(2001), ActiveEnd = null, Birthday = new DateTime(1980, 5, 21), FirstName = "Wouter", LastName = "De Backer", ImageUrl = "artists_photo/gotye.jpg" },
                new Artist { Id = 104, StageName = "Kimbra", Type = "person", Location = "New Zealand", ActiveStart = new DateTime(2004), ActiveEnd = null, Birthday = new DateTime(1990, 3, 27), FirstName = "Kimbra", LastName = "Johnson", ImageUrl = "artists_photo/kimbra.jpg" },
                new Artist { Id = 105, StageName = "Dumitru Tibi", Type = "person", Location = "Romania", ActiveStart = new DateTime(1990), ActiveEnd = null, Birthday = new DateTime(1965, 4, 10), FirstName = "Dumitru", LastName = "Tibi", ImageUrl = "artists_photo/dumitru-tibi.jpg" },
                new Artist { Id = 106, StageName = "Lil Eazzyy", Type = "person", Location = "Detroit, Michigan", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(2000, 12, 19), FirstName = "Eazy", LastName = "Smith", ImageUrl = "artists_photo/lil-eazzyy.jpg" },
                new Artist { Id = 107, StageName = "Freddie Dredd", Type = "person", Location = "Canada", ActiveStart = new DateTime(2014), ActiveEnd = null, Birthday = new DateTime(1997, 11, 19), FirstName = "Freddie", LastName = "Dredd", ImageUrl = "artists_photo/freddie-dredd.jpg" },
                new Artist { Id = 108, StageName = "Nowhere", Type = "person", Location = "Berlin, Germany", ActiveStart = new DateTime(2018), ActiveEnd = null, Birthday = new DateTime(1995, 6, 30), FirstName = "Maximilian", LastName = "Nowhere", ImageUrl = "artists_photo/nowhere.png" },
                new Artist { Id = 109, StageName = "Vali Vijelie", Type = "person", Location = "Romania", ActiveStart = new DateTime(1995), ActiveEnd = null, Birthday = new DateTime(1970, 2, 14), FirstName = "Vali", LastName = "Vijelie", ImageUrl = "artists_photo/vali-vijelie.jpg" },
                new Artist { Id = 110, StageName = "Polo G", Type = "person", Location = "Chicago, Illinois", ActiveStart = new DateTime(2017), ActiveEnd = null, Birthday = new DateTime(1999, 1, 6), FirstName = "Taurus", LastName = "Gonzalez", ImageUrl = "artists_photo/polo-g.jpg" },
                new Artist { Id = 111, StageName = "SDMNR", Type = "person", Location = "Berlin, Germany", ActiveStart = new DateTime(2019), ActiveEnd = null, Birthday = new DateTime(1998, 10, 15), FirstName = "Simon", LastName = "SDMNR", ImageUrl = "artists_photo/sdmnr.jpg" },

                // Band Artist
                new Artist { Id = 81, BandName = "Ayo & Teo", Type = "band", Location = "Ann Arbor, Michigan", ActiveStart = new DateTime(2011), ActiveEnd = null, ImageUrl = "artists_photo/ayo-and-teo-band.jpg" },
                new Artist { Id = 82, BandName = "Blackstreet", Type = "band", Location = "New York, NY", ActiveStart = new DateTime(1991), ActiveEnd = null, ImageUrl = "artists_photo/blackstreet-band.jpg" },
                new Artist { Id = 83, BandName = "Daft Punk", Type = "band", Location = "Paris, France", ActiveStart = new DateTime(1993), ActiveEnd = new DateTime(2021), ImageUrl = "artists_photo/daft-punk-band.jpg" },
                new Artist { Id = 84, BandName = "G-Unit", Type = "band", Location = "Queens, NY", ActiveStart = new DateTime(1999), ActiveEnd = null, ImageUrl = "artists_photo/g-unit-band.jpg" },
                new Artist { Id = 85, BandName = "Grits", Type = "band", Location = "Nashville, TN", ActiveStart = new DateTime(1995), ActiveEnd = null, ImageUrl = "artists_photo/grits-band.jpg" },
                new Artist { Id = 86, BandName = "Jurassic 5", Type = "band", Location = "Los Angeles, CA", ActiveStart = new DateTime(1993), ActiveEnd = null, ImageUrl = "artists_photo/jurassic-5-band.jpg" },
                new Artist { Id = 87, BandName = "Keinemusik", Type = "band", Location = "Berlin, Germany", ActiveStart = new DateTime(2009), ActiveEnd = null, ImageUrl = "artists_photo/keinemusik-band.jpg" },
                new Artist { Id = 88, BandName = "Linkin Park", Type = "band", Location = "Agoura Hills, CA", ActiveStart = new DateTime(1996), ActiveEnd = null, ImageUrl = "artists_photo/linkin-park-band.jpg" },
                new Artist { Id = 89, BandName = "Maroon 5", Type = "band", Location = "Los Angeles, CA", ActiveStart = new DateTime(1994), ActiveEnd = null, ImageUrl = "artists_photo/maroon-5-band.jpg" },
                new Artist { Id = 90, BandName = "OneRepublic", Type = "band", Location = "Colorado Springs, CO", ActiveStart = new DateTime(2002), ActiveEnd = null, ImageUrl = "artists_photo/onerepublic-band.jpg" },
                new Artist { Id = 91, BandName = "Rae Sremmurd", Type = "band", Location = "Tupelo, Mississippi", ActiveStart = new DateTime(2009), ActiveEnd = null, ImageUrl = "artists_photo/rae-sremmurd-band.jpg" },
                new Artist { Id = 92, BandName = "Rammstein", Type = "band", Location = "Berlin, Germany", ActiveStart = new DateTime(1994), ActiveEnd = null, ImageUrl = "artists_photo/rammstein-band.jpg" },
                new Artist { Id = 93, BandName = "Shouse", Type = "band", Location = "Australia", ActiveStart = new DateTime(2017), ActiveEnd = null, ImageUrl = "artists_photo/shouse-band.jpg" },
                new Artist { Id = 94, BandName = "The Chainsmokers", Type = "band", Location = "New York, NY", ActiveStart = new DateTime(2012), ActiveEnd = null, ImageUrl = "artists_photo/the-chainsmokers-band.jpg" },
                new Artist { Id = 95, BandName = "The Neighbourhood", Type = "band", Location = "Newbury Park, CA", ActiveStart = new DateTime(2011), ActiveEnd = null, ImageUrl = "artists_photo/the-neighbourhood-band.jpg" },
                new Artist { Id = 96, BandName = "The Platters", Type = "band", Location = "Los Angeles, CA", ActiveStart = new DateTime(1952), ActiveEnd = null, ImageUrl = "artists_photo/the-platters-band.jpg" },
                new Artist { Id = 97, BandName = "Migos", Type = "band", Location = "Lawrenceville, Georgia", ActiveStart = new DateTime(2008), ActiveEnd = null, ImageUrl = "artists_photo/migos-band.jpg" },
                new Artist { Id = 98, BandName = "The Vamps", Type = "band", Location = "London, England", ActiveStart = new DateTime(2012), ActiveEnd = null, ImageUrl = "artists_photo/the-vamps-band.jpg" }
            );

            // Seed Album
            modelBuilder.Entity<Album>().HasData(
                new Album { Id = 1, Title = "PARADISE", Description = "Young Nudy's third studio album, released on August 8, 2025, featuring a blend of trap and hip-hop sounds with introspective lyrics and collaborations with top artists.", ReleaseDate = new DateTime(2025, 8, 8), ImageUrl = "albums_photo/paradise.jpg", ArtistId = 1, Genre = "Hip-Hop", Label = "RCA Records" },
                new Album { Id = 2, Title = "ASTROWORLD", Description = "Travis Scott's third studio album featuring psychedelic and trap influences with stellar production and guest appearances.", ReleaseDate = new DateTime(2018, 8, 3), ImageUrl = "albums_photo/astroworld.jpg", ArtistId = 70, Genre = "Hip-Hop", Label = "Cactus Jack Records" },
                new Album { Id = 3, Title = "Beerbongs & Bentleys", Description = "Post Malone's second studio album blending hip-hop, pop, and rock elements with chart-topping hits.", ReleaseDate = new DateTime(2018, 4, 27), ImageUrl = "albums_photo/beerbongs-and-bentleys.jpg", ArtistId = 55, Genre = "Pop/Hip-Hop", Label = "Republic Records" },
                new Album { Id = 4, Title = "Big Party Manele, Vol. 6", Description = "Traditional Romanian manele music compilation featuring party anthems and dance tracks.", ReleaseDate = new DateTime(2020, 6, 15), ImageUrl = "albums_photo/big-party-manele-vol-6.jpg", ArtistId = 25, Genre = "Manele", Label = "Cat Music" },
                new Album { Id = 5, Title = "Birds in the Trap Sing McKnight", Description = "Travis Scott's second studio album featuring dark, atmospheric production and introspective themes.", ReleaseDate = new DateTime(2016, 9, 2), ImageUrl = "albums_photo/birds-in-the-trap-sing-mcknight.jpg", ArtistId = 70, Genre = "Hip-Hop", Label = "Grand Hustle Records" },
                new Album { Id = 6, Title = "Body Head Bangerz, Vol. 1", Description = "Compilation album featuring hard-hitting hip-hop tracks and collaborations with various artists.", ReleaseDate = new DateTime(2004, 3, 23), ImageUrl = "albums_photo/body-head-bangerz-vol-1.jpg", ArtistId = 30, Genre = "Hip-Hop", Label = "Body Head Entertainment" },
                new Album { Id = 7, Title = "...But Seriously (Deluxe Edition)", Description = "Phil Collins' fourth solo studio album featuring emotional ballads and sophisticated pop compositions.", ReleaseDate = new DateTime(1989, 11, 20), ImageUrl = "albums_photo/but-seriously-deluxe-edition.jpg", ArtistId = 52, Genre = "Pop/Rock", Label = "Atlantic Records" },
                new Album { Id = 8, Title = "Culture", Description = "Migos' debut studio album that helped define modern trap music with catchy hooks and triplet flows.", ReleaseDate = new DateTime(2017, 1, 25), ImageUrl = "albums_photo/culture.jpg", ArtistId = 97, Genre = "Hip-Hop", Label = "Quality Control Music" },
                new Album { Id = 9, Title = "DAMN. COLLECTORS EDITION.", Description = "Kendrick Lamar's fourth studio album featuring complex lyricism and diverse production styles.", ReleaseDate = new DateTime(2017, 4, 14), ImageUrl = "albums_photo/damn-collectors-edition.jpg", ArtistId = 34, Genre = "Hip-Hop", Label = "Top Dawg Entertainment" },
                new Album { Id = 10, Title = "Dirt Bag", Description = "Blueface's debut studio album showcasing his unique off-beat rap style and West Coast influence.", ReleaseDate = new DateTime(2019, 7, 5), ImageUrl = "albums_photo/dirt-bag.jpg", ArtistId = 11, Genre = "Hip-Hop", Label = "Cash Money Records" },
                new Album { Id = 11, Title = "Drip Harder", Description = "Collaborative mixtape between Lil Baby and Gunna featuring melodic trap beats and autotuned vocals.", ReleaseDate = new DateTime(2018, 10, 5), ImageUrl = "albums_photo/drip-harder.jpg", ArtistId = 39, Genre = "Hip-Hop", Label = "Quality Control Music" },
                new Album { Id = 12, Title = "ESCAPE PLAN / MAFIA", Description = "Travis Scott's double single release featuring high-energy production and signature vocal effects.", ReleaseDate = new DateTime(2021, 11, 5), ImageUrl = "albums_photo/escape-plan-or-mafia.jpg", ArtistId = 70, Genre = "Hip-Hop", Label = "Cactus Jack Records" },
                new Album { Id = 13, Title = "Eternal Atake (Deluxe) - LUV vs. The World 2", Description = "Lil Uzi Vert's expanded version of Eternal Atake featuring space-age production and melodic rap.", ReleaseDate = new DateTime(2020, 3, 13), ImageUrl = "albums_photo/eternal-atake-deluxe-luv-vs-the-world-2.jpg", ArtistId = 41, Genre = "Hip-Hop", Label = "Generation Now" },
                new Album { Id = 14, Title = "Fabricant de gunoi", Description = "Cheloo's album showcasing Romanian underground hip-hop with socially conscious lyrics and experimental beats.", ReleaseDate = new DateTime(2016, 5, 20), ImageUrl = "albums_photo/fabricant-de-gunoi.jpg", ArtistId = 13, Genre = "Hip-Hop", Label = "Okapi Sound" },
                new Album { Id = 15, Title = "FATHER OF 4", Description = "Offset's debut solo album exploring personal themes of fatherhood and family relationships.", ReleaseDate = new DateTime(2019, 2, 22), ImageUrl = "albums_photo/father-of-4.jpg", ArtistId = 48, Genre = "Hip-Hop", Label = "Motown Records" },
                new Album { Id = 16, Title = "Fetty Wap (Deluxe)", Description = "Fetty Wap's self-titled debut album featuring his signature melodic rap style and catchy hooks.", ReleaseDate = new DateTime(2015, 9, 25), ImageUrl = "albums_photo/fetty-wap-deluxe.jpg", ArtistId = 80, Genre = "Hip-Hop", Label = "300 Entertainment" },
                new Album { Id = 17, Title = "Fiend Lives Matter", Description = "Rio Da Yung Og's mixtape featuring raw Detroit rap with street narratives and hard-hitting beats.", ReleaseDate = new DateTime(2020, 8, 14), ImageUrl = "albums_photo/fiend-lives-atter.jpg", ArtistId = 59, Genre = "Hip-Hop", Label = "Independent" },
                new Album { Id = 18, Title = "Freddie's Inferno", Description = "Freddie Dredd's dark hip-hop project with horror-inspired themes and aggressive delivery.", ReleaseDate = new DateTime(2020, 10, 31), ImageUrl = "albums_photo/freddie-s-nferno.jpg", ArtistId = 59, Genre = "Hip-Hop", Label = "Independent" },
                new Album { Id = 19, Title = "Gangsta's Paradise", Description = "Coolio's second studio album featuring the iconic title track and West Coast hip-hop production.", ReleaseDate = new DateTime(1995, 11, 21), ImageUrl = "albums_photo/gangsta-s-paradise.jpg", ArtistId = 15, Genre = "Hip-Hop", Label = "Tommy Boy Records" },
                new Album { Id = 20, Title = "good kid, m.A.A.d city", Description = "Kendrick Lamar's major-label debut showcasing Compton street life through conceptual storytelling.", ReleaseDate = new DateTime(2012, 10, 22), ImageUrl = "albums_photo/good-kid-m-a-a-d-city.jpg", ArtistId = 34, Genre = "Hip-Hop", Label = "Aftermath Entertainment" },
                new Album { Id = 21, Title = "Hall of Fame", Description = "Polo G's second studio album featuring introspective lyrics and melodic trap production.", ReleaseDate = new DateTime(2021, 6, 11), ImageUrl = "albums_photo/hall-of-fame.jpg", ArtistId = 110, Genre = "Hip-Hop", Label = "Columbia Records" },
                new Album { Id = 22, Title = "Hard To Imagine The Neighbourhood Ever Changing", Description = "The Neighbourhood's fourth studio album exploring themes of change and self-reflection through alternative rock.", ReleaseDate = new DateTime(2018, 8, 3), ImageUrl = "albums_photo/hard-to-imagine-the-neighbourhood-ever-changing.jpg", ArtistId = 94, Genre = "Alternative Rock", Label = "Columbia Records" },
                new Album { Id = 23, Title = "Hituri Mondiale", Description = "Florin Salam's compilation of international manele hits and popular Romanian folk adaptations.", ReleaseDate = new DateTime(2019, 12, 1), ImageUrl = "albums_photo/hituri-mondiale.jpg", ArtistId = 25, Genre = "Manele", Label = "Etno TV" },
                new Album { Id = 24, Title = "Hoodie SZN", Description = "A Boogie wit da Hoodie's second studio album featuring melodic rap and R&B influences.", ReleaseDate = new DateTime(2018, 12, 21), ImageUrl = "albums_photo/hoodie-szn.jpg", ArtistId = 102, Genre = "Hip-Hop/R&B", Label = "Atlantic Records" },
                new Album { Id = 25, Title = "I Love You.", Description = "The Neighbourhood's debut studio album blending alternative rock with hip-hop and electronic elements.", ReleaseDate = new DateTime(2013, 4, 23), ImageUrl = "albums_photo/i-love-you.jpg", ArtistId = 94, Genre = "Alternative Rock", Label = "Columbia Records" },
                new Album { Id = 26, Title = "i am > i was", Description = "21 Savage's second studio album exploring personal growth and street experiences through introspective rap.", ReleaseDate = new DateTime(2018, 12, 21), ImageUrl = "albums_photo/iam-gt-iwas.jpg", ArtistId = 4, Genre = "Hip-Hop", Label = "Slaughter Gang" },
                new Album { Id = 27, Title = "IM YEAT", Description = "Yeat's collaborative project with BNYX featuring experimental trap production and unique vocal delivery.", ReleaseDate = new DateTime(2023, 2, 24), ImageUrl = "albums_photo/im-yeat.jpg", ArtistId = 75, Genre = "Hip-Hop", Label = "Field Trip Recordings" },
                new Album { Id = 28, Title = "INSANO", Description = "Kid Cudi's experimental album blending hip-hop with psychedelic and alternative rock influences.", ReleaseDate = new DateTime(2024, 1, 12), ImageUrl = "albums_photo/insano.jpg", ArtistId = 35, Genre = "Hip-Hop/Alternative", Label = "Republic Records" },
                new Album { Id = 29, Title = "JACKBOYS 2", Description = "Travis Scott and Cactus Jack collective's second compilation featuring label artists and collaborations.", ReleaseDate = new DateTime(2023, 12, 27), ImageUrl = "albums_photo/jackboys-2.jpg", ArtistId = 70, Genre = "Hip-Hop", Label = "Cactus Jack Records" },
                new Album { Id = 30, Title = "Killing the Classics", Description = "Cheloo and Lazar's collaborative album reimagining classic Romanian songs with hip-hop production.", ReleaseDate = new DateTime(2018, 11, 9), ImageUrl = "albums_photo/killing-the-classics.jpg", ArtistId = 13, Genre = "Hip-Hop", Label = "Okapi Sound" },
                new Album { Id = 31, Title = "Life Starts Now", Description = "Three Days Grace's third studio album featuring heavy rock anthems and emotional introspection.", ReleaseDate = new DateTime(2009, 9, 22), ImageUrl = "albums_photo/life-starts-now.jpg", ArtistId = 88, Genre = "Rock", Label = "Jive Records" },
                new Album { Id = 32, Title = "Lil Boat 3.5", Description = "Lil Yachty's extended mixtape featuring melodic rap and collaborations with prominent hip-hop artists.", ReleaseDate = new DateTime(2020, 11, 27), ImageUrl = "albums_photo/lil-boat-3-5.jpg", ArtistId = 42, Genre = "Hip-Hop", Label = "Quality Control Music" },
                new Album { Id = 33, Title = "Lukas Graham", Description = "Lukas Graham's self-titled debut international album featuring pop melodies with soulful vocals.", ReleaseDate = new DateTime(2015, 6, 16), ImageUrl = "albums_photo/lukas-graham.jpg", ArtistId = 23, Genre = "Pop", Label = "Warner Bros. Records" },
                new Album { Id = 34, Title = "LYFESTYLE", Description = "Yeat's album showcasing his distinctive rage rap style with heavy 808s and distorted production.", ReleaseDate = new DateTime(2022, 10, 14), ImageUrl = "albums_photo/lyfestyle.jpg", ArtistId = 75, Genre = "Hip-Hop", Label = "Field Trip Recordings" },
                new Album { Id = 35, Title = "Meteora (Bonus Edition)", Description = "Linkin Park's second studio album blending nu-metal with electronic elements and rap vocals.", ReleaseDate = new DateTime(2003, 3, 25), ImageUrl = "albums_photo/meteora-bonus-edition.jpg", ArtistId = 87, Genre = "Nu-Metal", Label = "Warner Bros. Records" },
                new Album { Id = 36, Title = "Minutes to Midnight", Description = "Linkin Park's third studio album exploring more diverse musical styles beyond their nu-metal roots.", ReleaseDate = new DateTime(2007, 5, 14), ImageUrl = "albums_photo/minutes-to-midnight.jpg", ArtistId = 87, Genre = "Alternative Rock", Label = "Warner Bros. Records" },
                new Album { Id = 37, Title = "Mutter", Description = "Rammstein's third studio album featuring industrial metal with German lyrics and theatrical elements.", ReleaseDate = new DateTime(2001, 4, 2), ImageUrl = "albums_photo/mutter.jpg", ArtistId = 91, Genre = "Industrial Metal", Label = "Motor Music" },
                new Album { Id = 38, Title = "Native", Description = "OneRepublic's third studio album featuring pop-rock anthems with orchestral arrangements and powerful vocals.", ReleaseDate = new DateTime(2013, 3, 22), ImageUrl = "albums_photo/native.jpg", ArtistId = 90, Genre = "Pop Rock", Label = "Mosley Music Group" },
                new Album { Id = 39, Title = "Night & Day (Night Edition)", Description = "The Vamps' album exploring themes of romance and nightlife through pop-rock melodies.", ReleaseDate = new DateTime(2017, 7, 14), ImageUrl = "albums_photo/night-day-night-edition.jpg", ArtistId = 99, Genre = "Pop Rock", Label = "EMI Records" },
                new Album { Id = 40, Title = "NO STYLIST", Description = "Destroy Lonely's mixtape featuring atmospheric production and melodic trap vocals.", ReleaseDate = new DateTime(2022, 8, 5), ImageUrl = "albums_photo/no-stylist.jpg", ArtistId = 19, Genre = "Hip-Hop", Label = "Opium" },
                new Album { Id = 41, Title = "Pink Tape", Description = "Lil Uzi Vert's third studio album featuring experimental production and genre-blending elements.", ReleaseDate = new DateTime(2023, 6, 30), ImageUrl = "albums_photo/pink-tape.jpg", ArtistId = 41, Genre = "Hip-Hop", Label = "Generation Now" },
                new Album { Id = 42, Title = "Planet Pit", Description = "Pitbull's sixth studio album featuring Latin-influenced pop and dance tracks with international collaborations.", ReleaseDate = new DateTime(2011, 6, 17), ImageUrl = "albums_photo/planet-pit.jpg", ArtistId = 53, Genre = "Pop/Dance", Label = "RCA Records" },
                new Album { Id = 43, Title = "Playboi Carti", Description = "Playboi Carti's self-titled debut mixtape introducing his minimalist trap style and ad-lib heavy delivery.", ReleaseDate = new DateTime(2017, 4, 14), ImageUrl = "albums_photo/playboy-carti.jpg", ArtistId = 54, Genre = "Hip-Hop", Label = "AWGE" },
                new Album { Id = 44, Title = "Power In Numbers", Description = "Jurassic 5's second studio album featuring conscious hip-hop with jazz-influenced production.", ReleaseDate = new DateTime(2002, 10, 8), ImageUrl = "albums_photo/power-in-numbers.jpg", ArtistId = 85, Genre = "Hip-Hop", Label = "Interscope Records" },
                new Album { Id = 45, Title = "Punk", Description = "Young Thug's second studio album exploring punk rock influences through experimental hip-hop production.", ReleaseDate = new DateTime(2021, 10, 15), ImageUrl = "albums_photo/punk.jpg", ArtistId = 78, Genre = "Hip-Hop", Label = "YSL Records" },
                new Album { Id = 46, Title = "Rap Good As Hell", Description = "Compilation album featuring Detroit rap artists with hard-hitting beats and street narratives.", ReleaseDate = new DateTime(2021, 5, 28), ImageUrl = "albums_photo/rap-good-as-hell.jpg", ArtistId = 28, Genre = "Hip-Hop", Label = "Empire Distribution" },
                new Album { Id = 47, Title = "Românisme - Partea II", Description = "Puya's album celebrating Romanian culture through hip-hop with traditional folk music influences.", ReleaseDate = new DateTime(2019, 8, 30), ImageUrl = "albums_photo/rom-nisme-partea-ii.jpg", ArtistId = 56, Genre = "Hip-Hop", Label = "Cat Music" },
                new Album { Id = 48, Title = "Savage Mode 2", Description = "21 Savage and Metro Boomin's collaborative album featuring dark trap production and introspective lyrics.", ReleaseDate = new DateTime(2020, 10, 2), ImageUrl = "albums_photo/savage-mode-2.jpg", ArtistId = 4, Genre = "Hip-Hop", Label = "Slaughter Gang" },
                new Album { Id = 49, Title = "Savage Mode", Description = "21 Savage and Metro Boomin's breakthrough collaborative mixtape defining their signature sound.", ReleaseDate = new DateTime(2016, 7, 15), ImageUrl = "albums_photo/savage-mode.jpg", ArtistId = 4, Genre = "Hip-Hop", Label = "Slaughter Gang" },
                new Album { Id = 50, Title = "Scorpion", Description = "Drake's fifth studio album featuring both rap and R&B sides with introspective and celebratory themes.", ReleaseDate = new DateTime(2018, 6, 29), ImageUrl = "albums_photo/scorpion.jpg", ArtistId = 21, Genre = "Hip-Hop/R&B", Label = "OVO Sound" },
                new Album { Id = 51, Title = "Still Striving", Description = "A$AP Ferg's second studio album featuring Harlem-influenced rap with trap production.", ReleaseDate = new DateTime(2017, 8, 18), ImageUrl = "albums_photo/still-striving.jpg", ArtistId = 9, Genre = "Hip-Hop", Label = "A$AP Worldwide" },
                new Album { Id = 52, Title = "STOKELEY", Description = "Ski Mask The Slump God's debut studio album featuring rapid-fire delivery and eclectic production.", ReleaseDate = new DateTime(2018, 11, 30), ImageUrl = "albums_photo/stokeley.jpg", ArtistId = 61, Genre = "Hip-Hop", Label = "Republic Records" },
                new Album { Id = 53, Title = "Sunt asa de suparat", Description = "Florin Salam's emotional manele album exploring themes of heartbreak and traditional Romanian music.", ReleaseDate = new DateTime(2018, 4, 15), ImageUrl = "albums_photo/sunt-asa-de-suparat.jpg", ArtistId = 25, Genre = "Manele", Label = "Etno TV" },
                new Album { Id = 54, Title = "The Art of Translation", Description = "Grits' album blending Christian hip-hop with Southern rap influences and positive messaging.", ReleaseDate = new DateTime(2002, 8, 6), ImageUrl = "albums_photo/the-art-of-translation.jpg", ArtistId = 84, Genre = "Christian Hip-Hop", Label = "Gotee Records" },
                new Album { Id = 55, Title = "The Eminem Show", Description = "Eminem's fourth studio album featuring personal themes, social commentary, and masterful wordplay.", ReleaseDate = new DateTime(2002, 5, 26), ImageUrl = "albums_photo/the-eminem-show.jpg", ArtistId = 24, Genre = "Hip-Hop", Label = "Aftermath Entertainment" },
                new Album { Id = 56, Title = "THE GOAT", Description = "Polo G's debut studio album establishing him as a leading voice in melodic rap and drill music.", ReleaseDate = new DateTime(2020, 5, 15), ImageUrl = "albums_photo/the-goat.jpg", ArtistId = 110, Genre = "Hip-Hop", Label = "Columbia Records" },
                new Album { Id = 57, Title = "The Great Pretender", Description = "The Platters' classic doo-wop album featuring timeless vocal harmonies and romantic ballads.", ReleaseDate = new DateTime(1955, 11, 3), ImageUrl = "albums_photo/the-great-pretender.jpg", ArtistId = 95, Genre = "Doo-Wop", Label = "Mercury Records" },
                new Album { Id = 58, Title = "The Idol Episode 4", Description = "Soundtrack album from HBO's The Idol featuring contemporary pop and R&B collaborations.", ReleaseDate = new DateTime(2023, 6, 30), ImageUrl = "albums_photo/the-idol-episode-4.jpg", ArtistId = 69, Genre = "Pop/R&B", Label = "XO/Republic Records" },
                new Album { Id = 59, Title = "The Kanan Tape", Description = "50 Cent's mixtape featuring G-Unit collaborations with hard-hitting East Coast hip-hop production.", ReleaseDate = new DateTime(2015, 12, 31), ImageUrl = "albums_photo/the-kanan-tape.jpg", ArtistId = 83, Genre = "Hip-Hop", Label = "G-Unit Records" },
                new Album { Id = 60, Title = "The Marshall Mathers LP", Description = "Eminem's third studio album featuring controversial content and technical rap brilliance.", ReleaseDate = new DateTime(2000, 5, 23), ImageUrl = "albums_photo/the-marshall-mathers-lp.jpg", ArtistId = 24, Genre = "Hip-Hop", Label = "Aftermath Entertainment" },
                new Album { Id = 61, Title = "Time Served (Deluxe)", Description = "Moneybagg Yo's third studio album featuring Southern rap with melodic hooks and street narratives.", ReleaseDate = new DateTime(2020, 1, 10), ImageUrl = "albums_photo/time-served-deluxe.jpg", ArtistId = 45, Genre = "Hip-Hop", Label = "N-Less Entertainment" },
                new Album { Id = 62, Title = "Up 2 Më", Description = "Yeat's breakthrough mixtape introducing his signature bell-heavy production and unique vocal style.", ReleaseDate = new DateTime(2021, 9, 10), ImageUrl = "albums_photo/up-2-me.jpg", ArtistId = 75, Genre = "Hip-Hop", Label = "Field Trip Recordings" },
                new Album { Id = 63, Title = "UTOPIA", Description = "Travis Scott's fourth studio album featuring expansive production and high-profile collaborations.", ReleaseDate = new DateTime(2023, 7, 28), ImageUrl = "albums_photo/utopia.jpg", ArtistId = 70, Genre = "Hip-Hop", Label = "Cactus Jack Records" },
                new Album { Id = 64, Title = "Vali Vijelie - Best of, Vol. 2", Description = "Vali Vijelie's greatest hits compilation showcasing the best of Romanian manele music.", ReleaseDate = new DateTime(2020, 3, 10), ImageUrl = "albums_photo/vali-vijelie-best-of-vol-2.jpg", ArtistId = 25, Genre = "Manele", Label = "Roton Music" },
                new Album { Id = 65, Title = "Whole Lotta Red", Description = "Playboi Carti's second studio album featuring experimental production and vampire aesthetic themes.", ReleaseDate = new DateTime(2020, 12, 25), ImageUrl = "albums_photo/whole-lotta-red.jpg", ArtistId = 54, Genre = "Hip-Hop", Label = "AWGE" },
                new Album { Id = 66, Title = "Without Warning", Description = "21 Savage, Offset and Metro Boomin's surprise collaborative album with dark trap production.", ReleaseDate = new DateTime(2017, 10, 31), ImageUrl = "albums_photo/without-arning.jpg", ArtistId = 4, Genre = "Hip-Hop", Label = "Boominati Worldwide" },
                new Album { Id = 67, Title = "Another Level", Description = "Blackstreet's second studio album featuring R&B hits and smooth vocal harmonies.", ReleaseDate = new DateTime(1996, 5, 21), ImageUrl = "albums_photo/another-level.jpg", ArtistId = 80, Genre = "R&B", Label = "Interscope Records" },
                new Album { Id = 68, Title = "Red Pill Blues", Description = "Maroon 5's sixth studio album featuring pop-rock tracks with funk and R&B influences.", ReleaseDate = new DateTime(2017, 11, 3), ImageUrl = "albums_photo/red-pill-blues.jpg", ArtistId = 89, Genre = "Pop Rock", Label = "222 Records" }
            );

            // Seed Song
            modelBuilder.Entity<Song>().HasData(
                new Song { Id = 1, Title = "SUGAR", Duration = 207, CreationDate = new DateTime(2025, 8, 8), Mp3Url = "music/sugar.mp3", ImageUrl = "music_photo/sugar.jpg", AlbumId = 1, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 2, Title = "5BRAZY", Duration = 179, CreationDate = new DateTime(2023, 3, 15), Mp3Url = "music/5brazy.mp3", ImageUrl = "music_photo/5brazy.jpg", AlbumId = 34, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 3, Title = "7 Years", Duration = 238, CreationDate = new DateTime(2015, 9, 18), Mp3Url = "music/7-years.mp3", ImageUrl = "music_photo/7-years.jpg", AlbumId = 33, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 4, Title = "All Night", Duration = 198, CreationDate = new DateTime(2017, 7, 14), Mp3Url = "music/all-night.mp3", ImageUrl = "music_photo/all-night.jpg", AlbumId = 39, TrackNumber = 5, PlayCount = 0 },
                new Song { Id = 5, Title = "Another Day in Paradise", Duration = 323, CreationDate = new DateTime(1989, 10, 9), Mp3Url = "music/another-day-in-paradise-2016-remaster.mp3", ImageUrl = "music_photo/another-day-in-paradise.jpg", AlbumId = 7, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 6, Title = "Around Me", Duration = 192, CreationDate = new DateTime(2022, 12, 2), Mp3Url = "music/around-me.mp3", ImageUrl = "music_photo/around-me.jpg", AlbumId = 48, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 7, Title = "AT THE PARTY", Duration = 239, CreationDate = new DateTime(2024, 1, 12), Mp3Url = "music/at-the-party.mp3", ImageUrl = "music_photo/at-the-party.jpg", AlbumId = 28, TrackNumber = 12, PlayCount = 0 },
                new Song { Id = 8, Title = "Aye", Duration = 208, CreationDate = new DateTime(2023, 6, 30), Mp3Url = "music/aye.mp3", ImageUrl = "music_photo/aye.jpg", AlbumId = 41, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 9, Title = "Bestiala", Duration = 178, CreationDate = new DateTime(2020, 5, 18), Mp3Url = "music/bestiala.mp3", ImageUrl = "music_photo/bestiala.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 10, Title = "Black Beatles", Duration = 292, CreationDate = new DateTime(2016, 8, 12), Mp3Url = "music/black-beatles.mp3", ImageUrl = "music_photo/black-beatles.jpg", AlbumId = 60, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 11, Title = "Breathe", Duration = 171, CreationDate = new DateTime(2023, 11, 3), Mp3Url = "music/breathe.mp3", ImageUrl = "music_photo/breathe.jpg", AlbumId = 34, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 12, Title = "Bubbly", Duration = 166, CreationDate = new DateTime(2021, 10, 15), Mp3Url = "music/bubbly.mp3", ImageUrl = "music_photo/bubbly.jpg", AlbumId = 45, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 13, Title = "Calamitati literare", Duration = 205, CreationDate = new DateTime(2016, 5, 20), Mp3Url = "music/calamitati-literare.mp3", ImageUrl = "music_photo/calamitati-literare.jpg", AlbumId = 14, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 14, Title = "Can't Be Touched", Duration = 215, CreationDate = new DateTime(2004, 3, 23), Mp3Url = "music/can-t-be-touched.mp3", ImageUrl = "music_photo/can-t-be-touched.jpg", AlbumId = 6, TrackNumber = 2, PlayCount = 0 },
                new Song { Id = 15, Title = "Can't Feel Myself (Slowed & Reverb)", Duration = 163, CreationDate = new DateTime(2021, 7, 22), Mp3Url = "music/can-t-feel-myself-slowed-reverb.mp3", ImageUrl = "music_photo/can-t-feel-myself-slowed-reverb.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 16, Title = "can't leave without it", Duration = 206, CreationDate = new DateTime(2018, 12, 21), Mp3Url = "music/can-t-leave-without-it.mp3", ImageUrl = "music_photo/can-t-leave-without-it.jpg", AlbumId = 26, TrackNumber = 15, PlayCount = 0 },
                new Song { Id = 17, Title = "Change", Duration = 262, CreationDate = new DateTime(2019, 8, 30), Mp3Url = "music/change.mp3", ImageUrl = "music_photo/change.png", AlbumId = 47, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 18, Title = "Close Friends", Duration = 204, CreationDate = new DateTime(2018, 10, 5), Mp3Url = "music/close-friends.mp3", ImageUrl = "music_photo/close-friends.jpg", AlbumId = 11, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 19, Title = "Coochie Land", Duration = 185, CreationDate = new DateTime(2020, 12, 18), Mp3Url = "music/coochie-land.mp3", ImageUrl = "music_photo/coochie-land.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 20, Title = "Counting Stars", Duration = 258, CreationDate = new DateTime(2013, 6, 14), Mp3Url = "music/counting-stars.mp3", ImageUrl = "music_photo/counting-stars.jpg", AlbumId = 38, TrackNumber = 5, PlayCount = 0 },
                new Song { Id = 21, Title = "Disfruto (Extended Mix)", Duration = 258, CreationDate = new DateTime(2021, 5, 14), Mp3Url = "music/disfruto-extended-mix.mp3", ImageUrl = "music_photo/disfruto-extended-mix.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 22, Title = "Disrespectful", Duration = 153, CreationDate = new DateTime(2019, 7, 5), Mp3Url = "music/disrespectful.mp3", ImageUrl = "music_photo/disrespectful.jpg", AlbumId = 10, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 23, Title = "Doar Dragostea", Duration = 233, CreationDate = new DateTime(2019, 12, 1), Mp3Url = "music/doar-dragostea.mp3", ImageUrl = "music_photo/doar-dragostea.jpg", AlbumId = 23, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 24, Title = "DUMBO", Duration = 239, CreationDate = new DateTime(2023, 12, 27), Mp3Url = "music/dumbo.mp3", ImageUrl = "music_photo/dumbo.jpg", AlbumId = 29, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 25, Title = "Dumnezeu n-a dat cu palma m-a lovit cu pumnu", Duration = 157, CreationDate = new DateTime(2017, 6, 8), Mp3Url = "music/dani-mocanu-dumnezeu-n-a-dat-cu-palma-m-a-lovit-cu-pumnu.mp3", ImageUrl = "music_photo/dumnezeu-n-a-dat-cu-palma-m-a-lovit-cu-pumnu.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 26, Title = "ESCAPE PLAN", Duration = 150, CreationDate = new DateTime(2021, 11, 5), Mp3Url = "music/escape-plan.mp3", ImageUrl = "music_photo/excape-plan.jpg", AlbumId = 12, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 27, Title = "euphoria", Duration = 384, CreationDate = new DateTime(2024, 4, 30), Mp3Url = "music/euphoria.mp3", ImageUrl = "music_photo/euphoria.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 28, Title = "Falling", Duration = 174, CreationDate = new DateTime(2020, 2, 14), Mp3Url = "music/falling-summer-walker-remix.mp3", ImageUrl = "music_photo/falling.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 29, Title = "Family Matters", Duration = 457, CreationDate = new DateTime(2024, 5, 3), Mp3Url = "music/family-matters.mp3", ImageUrl = "music_photo/family-matters.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 30, Title = "Faucet Failure", Duration = 146, CreationDate = new DateTime(2018, 11, 30), Mp3Url = "music/faucet-failure.mp3", ImageUrl = "music_photo/faucet-failure.jpg", AlbumId = 52, TrackNumber = 6, PlayCount = 0 },
                new Song { Id = 31, Title = "Fetele din club", Duration = 212, CreationDate = new DateTime(2018, 3, 15), Mp3Url = "music/dani-mocanu-fetele-din-club.mp3", ImageUrl = "music_photo/fetele-din-club.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 32, Title = "Final Warning", Duration = 157, CreationDate = new DateTime(2022, 8, 12), Mp3Url = "music/final-warning.mp3", ImageUrl = "music_photo/final-warning.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 33, Title = "Flex Up", Duration = 171, CreationDate = new DateTime(2020, 11, 27), Mp3Url = "music/flex-up.mp3", ImageUrl = "music_photo/flex-up.jpg", AlbumId = 32, TrackNumber = 9, PlayCount = 0 },
                new Song { Id = 34, Title = "Gangsta Luv", Duration = 211, CreationDate = new DateTime(1996, 10, 15), Mp3Url = "music/gangsta-luv.mp3", ImageUrl = "music_photo/gangsta-luv.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 35, Title = "Gangsta's Paradise", Duration = 241, CreationDate = new DateTime(1995, 8, 1), Mp3Url = "music/gangsta-s-paradise.mp3", ImageUrl = "music_photo/gangsta-s-paradise.jpg", AlbumId = 19, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 36, Title = "Gassed Up", Duration = 194, CreationDate = new DateTime(2018, 2, 14), Mp3Url = "music/gassed-up.mp3", ImageUrl = "music_photo/gassed-up.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 37, Title = "GEEK TIMË", Duration = 171, CreationDate = new DateTime(2022, 10, 14), Mp3Url = "music/geek-tim.mp3", ImageUrl = "music_photo/geek-tim.jpg", AlbumId = 34, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 38, Title = "Get Lucky", Duration = 370, CreationDate = new DateTime(2013, 4, 19), Mp3Url = "music/get-lucky.mp3", ImageUrl = "music_photo/get-lucky.jpg", AlbumId = 61, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 39, Title = "Ghostface Killers", Duration = 269, CreationDate = new DateTime(2017, 10, 31), Mp3Url = "music/ghostface-killers.mp3", ImageUrl = "music_photo/ghostface-killers.jpg", AlbumId = 66, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 40, Title = "Gipsy Style", Duration = 189, CreationDate = new DateTime(2018, 7, 22), Mp3Url = "music/gipsy-style.mp3", ImageUrl = "music_photo/gipsy-style.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 41, Title = "Girls Like You", Duration = 236, CreationDate = new DateTime(2017, 11, 3), Mp3Url = "music/girls-like-you.mp3", ImageUrl = "music_photo/girls-like-you.jpg", AlbumId = 58, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 42, Title = "Glock In My Lap", Duration = 194, CreationDate = new DateTime(2020, 10, 2), Mp3Url = "music/glock-in-my-lap.mp3", ImageUrl = "music_photo/glock-in-my-lap.jpg", AlbumId = 48, TrackNumber = 5, PlayCount = 0 },
                new Song { Id = 43, Title = "Go Stupid", Duration = 166, CreationDate = new DateTime(2020, 5, 15), Mp3Url = "music/go-stupid.mp3", ImageUrl = "music_photo/go-stupid.jpg", AlbumId = 56, TrackNumber = 11, PlayCount = 0 },
                new Song { Id = 44, Title = "GO2WORK", Duration = 204, CreationDate = new DateTime(2022, 10, 14), Mp3Url = "music/go2work.mp3", ImageUrl = "music_photo/go2work.jpg", AlbumId = 34, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 45, Title = "HUMBLE.", Duration = 177, CreationDate = new DateTime(2017, 3, 30), Mp3Url = "music/humble.mp3", ImageUrl = "music_photo/humble.jpg", AlbumId = 9, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 46, Title = "I'm The Man", Duration = 236, CreationDate = new DateTime(2015, 12, 31), Mp3Url = "music/i-m-the-man.mp3", ImageUrl = "music_photo/i-m-the-man.jpg", AlbumId = 59, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 47, Title = "I'm Upset", Duration = 215, CreationDate = new DateTime(2018, 5, 26), Mp3Url = "music/i-m-upset.mp3", ImageUrl = "music_photo/i-m-upset.jpg", AlbumId = 50, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 48, Title = "IM YEAT", Duration = 169, CreationDate = new DateTime(2023, 2, 24), Mp3Url = "music/im-yeat.mp3", ImageUrl = "music_photo/im-yeat.jpg", AlbumId = 27, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 49, Title = "Immortal", Duration = 255, CreationDate = new DateTime(2017, 7, 6), Mp3Url = "music/immortal.mp3", ImageUrl = "music_photo/immortal.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 50, Title = "In The Air", Duration = 207, CreationDate = new DateTime(2022, 4, 8), Mp3Url = "music/in-the-air.mp3", ImageUrl = "music_photo/in-the-air-spotify.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 51, Title = "In the End", Duration = 217, CreationDate = new DateTime(2003, 3, 25), Mp3Url = "music/in-the-end.mp3", ImageUrl = "music_photo/in-the-end.jpg", AlbumId = 35, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 52, Title = "Intro", Duration = 184, CreationDate = new DateTime(2021, 1, 1), Mp3Url = "music/intro.mp3", ImageUrl = "music_photo/intro.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 53, Title = "KOODA", Duration = 143, CreationDate = new DateTime(2017, 12, 8), Mp3Url = "music/kooda.mp3", ImageUrl = "music_photo/kooda.png", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 54, Title = "La noi in cartier 2", Duration = 361, CreationDate = new DateTime(2018, 11, 9), Mp3Url = "music/la-noi-in-cartier-2.mp3", ImageUrl = "music_photo/la-noi-in-cartier-2.jpg", AlbumId = 30, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 55, Title = "Late Night Hour", Duration = 238, CreationDate = new DateTime(1991, 5, 27), Mp3Url = "music/late-night-hour.mp3", ImageUrl = "music_photo/late-night-hour.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 56, Title = "Limbo", Duration = 170, CreationDate = new DateTime(2020, 10, 31), Mp3Url = "music/limbo.mp3", ImageUrl = "music_photo/limbo.jpg", AlbumId = 18, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 57, Title = "Look Alive", Duration = 182, CreationDate = new DateTime(2018, 2, 9), Mp3Url = "music/look-alive.mp3", ImageUrl = "music_photo/look-alive.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 58, Title = "Look Back at It", Duration = 180, CreationDate = new DateTime(2018, 12, 21), Mp3Url = "music/look-back-at-it.mp3", ImageUrl = "music_photo/look-back-at-it.jpg", AlbumId = 24, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 59, Title = "m.A.A.d city", Duration = 351, CreationDate = new DateTime(2012, 10, 22), Mp3Url = "music/m-a-a-d-city.mp3", ImageUrl = "music_photo/m-a-a-d-city.jpg", AlbumId = 20, TrackNumber = 6, PlayCount = 0 },
                new Song { Id = 60, Title = "M-am indragostit numai de ea", Duration = 207, CreationDate = new DateTime(2010, 4, 12), Mp3Url = "music/m-am-indragostit-numai-de-ea.mp3", ImageUrl = "music_photo/m-am-indragostit-numai-de-ea.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 61, Title = "Magnolia", Duration = 182, CreationDate = new DateTime(2017, 4, 14), Mp3Url = "music/magnolia.mp3", ImageUrl = "music_photo/magnolia.jpg", AlbumId = 43, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 62, Title = "Mai Stai", Duration = 237, CreationDate = new DateTime(2020, 6, 15), Mp3Url = "music/mai-stai.mp3", ImageUrl = "music_photo/mai-stai.jpg", AlbumId = 4, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 63, Title = "Me Vs Me", Duration = 184, CreationDate = new DateTime(2020, 1, 10), Mp3Url = "music/me-vs-me.mp3", ImageUrl = "music_photo/me-vs-me.jpg", AlbumId = 61, TrackNumber = 6, PlayCount = 0 },
                new Song { Id = 64, Title = "Mein Herz brennt", Duration = 280, CreationDate = new DateTime(2001, 4, 2), Mp3Url = "music/mein-herz-brennt.mp3", ImageUrl = "music_photo/mein-herz-brennt.jpg", AlbumId = 37, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 65, Title = "MIDDLE CHILD", Duration = 214, CreationDate = new DateTime(2019, 1, 23), Mp3Url = "music/middle-child.mp3", ImageUrl = "music_photo/middle-child.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 66, Title = "MIZGF.C Mashup", Duration = 162, CreationDate = new DateTime(2020, 8, 15), Mp3Url = "music/mizgf-c-mashup.mp3", ImageUrl = "music_photo/mizgf-c-mashup.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 67, Title = "Monëy so big", Duration = 161, CreationDate = new DateTime(2021, 9, 10), Mp3Url = "music/mon-y-so-big.mp3", ImageUrl = "music_photo/mon-y-so-big.jpg", AlbumId = 62, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 68, Title = "Money Trees", Duration = 387, CreationDate = new DateTime(2012, 10, 22), Mp3Url = "music/money-trees.mp3", ImageUrl = "music_photo/money-trees.jpg", AlbumId = 20, TrackNumber = 9, PlayCount = 0 },
                new Song { Id = 69, Title = "Move", Duration = 178, CreationDate = new DateTime(2022, 6, 10), Mp3Url = "music/move.mp3", ImageUrl = "music_photo/move.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 70, Title = "Murder on My Mind", Duration = 270, CreationDate = new DateTime(2017, 8, 14), Mp3Url = "music/murder-on-my-mind.mp3", ImageUrl = "music_photo/murder-on-my-mind.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 71, Title = "MY EYES", Duration = 252, CreationDate = new DateTime(2023, 7, 28), Mp3Url = "music/my-eyes.mp3", ImageUrl = "music_photo/my-eyes.jpg", AlbumId = 63, TrackNumber = 5, PlayCount = 0 },
                new Song { Id = 72, Title = "My Story", Duration = 170, CreationDate = new DateTime(2020, 8, 14), Mp3Url = "music/my-story.mp3", ImageUrl = "music_photo/my-story.jpg", AlbumId = 17, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 73, Title = "Neva Cared", Duration = 186, CreationDate = new DateTime(2020, 4, 24), Mp3Url = "music/neva-cared.mp3", ImageUrl = "music_photo/neva-cared.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 74, Title = "No Diggity", Duration = 305, CreationDate = new DateTime(1996, 7, 29), Mp3Url = "music/no-diggity.mp3", ImageUrl = "music_photo/no-diggity.jpg", AlbumId = 67, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 75, Title = "No Effort", Duration = 193, CreationDate = new DateTime(2019, 3, 29), Mp3Url = "music/no-effort.mp3", ImageUrl = "music_photo/no-effort.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 76, Title = "NO SNITCHING", Duration = 161, CreationDate = new DateTime(2023, 4, 28), Mp3Url = "music/no-snitching.mp3", ImageUrl = "music_photo/no-snitching.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 77, Title = "NOSTYLIST", Duration = 180, CreationDate = new DateTime(2022, 8, 5), Mp3Url = "music/nostylist.mp3", ImageUrl = "music_photo/no-stylist.jpg", AlbumId = 40, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 78, Title = "Not Like Us", Duration = 275, CreationDate = new DateTime(2024, 5, 4), Mp3Url = "music/not-like-us.mp3", ImageUrl = "music_photo/not-like-us.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 79, Title = "Nu Suntem La Fel", Duration = 262, CreationDate = new DateTime(2020, 3, 10), Mp3Url = "music/nu-suntem-la-fel.mp3", ImageUrl = "music_photo/nu-suntem-la-fel.jpg", AlbumId = 64, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 80, Title = "Numb", Duration = 188, CreationDate = new DateTime(2003, 3, 25), Mp3Url = "music/numb.mp3", ImageUrl = "music_photo/numb.jpg", AlbumId = 35, TrackNumber = 13, PlayCount = 0 },
                new Song { Id = 81, Title = "Off The Leash", Duration = 193, CreationDate = new DateTime(2023, 7, 14), Mp3Url = "music/off-the-leash.mp3", ImageUrl = "music_photo/off-the-leash.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 82, Title = "On Live", Duration = 186, CreationDate = new DateTime(2021, 9, 17), Mp3Url = "music/on-live.mp3", ImageUrl = "music_photo/on-live.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 83, Title = "One More Chance", Duration = 269, CreationDate = new DateTime(1994, 8, 29), Mp3Url = "music/one-more-chance-stay-with-me-remix-2007-remaster.mp3", ImageUrl = "music_photo/one-more-chance.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 84, Title = "One Of The Girls", Duration = 245, CreationDate = new DateTime(2023, 6, 30), Mp3Url = "music/one-of-the-girls.mp3", ImageUrl = "music_photo/one-of-the-girls.jpg", AlbumId = 58, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 85, Title = "Onna Come Up", Duration = 129, CreationDate = new DateTime(2020, 7, 24), Mp3Url = "music/onna-come-up.mp3", ImageUrl = "music_photo/onna-come-up.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 86, Title = "Ooh Ahh", Duration = 234, CreationDate = new DateTime(2002, 8, 6), Mp3Url = "music/ooh-ahh-my-life-be-like.mp3", ImageUrl = "music_photo/ooh-ahh.jpg", AlbumId = 54, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 87, Title = "ORANGE SODA", Duration = 130, CreationDate = new DateTime(2019, 7, 17), Mp3Url = "music/orange-soda.mp3", ImageUrl = "music_photo/orange-soda.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 88, Title = "OVO", Duration = 158, CreationDate = new DateTime(2022, 3, 15), Mp3Url = "music/ovo.mp3", ImageUrl = "music_photo/ovo.png", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 89, Title = "Plain Jane", Duration = 174, CreationDate = new DateTime(2017, 6, 13), Mp3Url = "music/plain-jane.mp3", ImageUrl = "music_photo/plain-jane.jpg", AlbumId = 51, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 90, Title = "Potato Salad", Duration = 183, CreationDate = new DateTime(2018, 3, 16), Mp3Url = "music/potato-salad.mp3", ImageUrl = "music_photo/potato-salad.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 91, Title = "Power Trip", Duration = 265, CreationDate = new DateTime(2023, 11, 3), Mp3Url = "music/power-trip.mp3", ImageUrl = "music_photo/power-trip.jpg", AlbumId = 34, TrackNumber = 12, PlayCount = 0 },
                new Song { Id = 92, Title = "Prezentul Perfect", Duration = 238, CreationDate = new DateTime(2015, 11, 20), Mp3Url = "music/prezentul-perfect.mp3", ImageUrl = "music_photo/prezentul-perfect.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 93, Title = "Rain Over Me", Duration = 232, CreationDate = new DateTime(2011, 7, 10), Mp3Url = "music/rain-over-me.mp3", ImageUrl = "music_photo/rain-over-me.jpg", AlbumId = 42, TrackNumber = 8, PlayCount = 0 },
                new Song { Id = 94, Title = "RAPSTAR", Duration = 166, CreationDate = new DateTime(2021, 4, 9), Mp3Url = "music/rapstar.mp3", ImageUrl = "music_photo/rapstar.jpg", AlbumId = 21, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 95, Title = "Ric Flair Drip", Duration = 173, CreationDate = new DateTime(2017, 10, 31), Mp3Url = "music/ric-flair-drip.mp3", ImageUrl = "music_photo/ric-flair-drip.jpg", AlbumId = 66, TrackNumber = 6, PlayCount = 0 },
                new Song { Id = 96, Title = "rockstar", Duration = 219, CreationDate = new DateTime(2017, 9, 15), Mp3Url = "music/rockstar.mp3", ImageUrl = "music_photo/rockstar.jpg", AlbumId = 3, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 97, Title = "Rosenrot", Duration = 235, CreationDate = new DateTime(2005, 8, 28), Mp3Url = "music/rosenrot.mp3", ImageUrl = "music_photo/rosenrot.jpg", AlbumId = 66, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 98, Title = "Runnin", Duration = 196, CreationDate = new DateTime(2020, 10, 2), Mp3Url = "music/runnin.mp3", ImageUrl = "music_photo/runnin.jpg", AlbumId = 48, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 99, Title = "Sa-Mi Canti Cobzar", Duration = 238, CreationDate = new DateTime(2018, 5, 20), Mp3Url = "music/sa-mi-canti-cobzar.mp3", ImageUrl = "music_photo/sa-mi-canti-cobzar.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 100, Title = "Save Me", Duration = 108, CreationDate = new DateTime(2021, 4, 16), Mp3Url = "music/save-me.mp3", ImageUrl = "music_photo/save-me.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 101, Title = "sdp interlude", Duration = 192, CreationDate = new DateTime(2016, 9, 2), Mp3Url = "music/sdp-interlude.mp3", ImageUrl = "music_photo/sdp-interlude.jpg", AlbumId = 5, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 102, Title = "See You Again", Duration = 230, CreationDate = new DateTime(2015, 3, 10), Mp3Url = "music/see-you-again.mp3", ImageUrl = "music_photo/see-you-again-wizz-khalifa.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 103, Title = "Shape of You", Duration = 234, CreationDate = new DateTime(2017, 1, 6), Mp3Url = "music/shape-of-you.mp3", ImageUrl = "music_photo/shape-of-you.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 104, Title = "SHYNE", Duration = 194, CreationDate = new DateTime(2023, 12, 27), Mp3Url = "music/shyne.mp3", ImageUrl = "music_photo/shyne.jpg", AlbumId = 29, TrackNumber = 6, PlayCount = 0 },
                new Song { Id = 105, Title = "Sing for the Moment", Duration = 340, CreationDate = new DateTime(2002, 5, 26), Mp3Url = "music/sing-for-the-moment.mp3", ImageUrl = "music_photo/sing-for-the-moment.jpg", AlbumId = 55, TrackNumber = 10, PlayCount = 0 },
                new Song { Id = 106, Title = "Sky", Duration = 194, CreationDate = new DateTime(2020, 12, 25), Mp3Url = "music/sky.mp3", ImageUrl = "music_photo/sky.jpg", AlbumId = 65, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 107, Title = "Slippery", Duration = 305, CreationDate = new DateTime(2017, 1, 25), Mp3Url = "music/slippery.mp3", ImageUrl = "music_photo/slippery.jpg", AlbumId = 8, TrackNumber = 9, PlayCount = 0 },
                new Song { Id = 108, Title = "Softcore", Duration = 207, CreationDate = new DateTime(2018, 8, 3), Mp3Url = "music/softcore.mp3", ImageUrl = "music_photo/softcore.jpg", AlbumId = 22, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 109, Title = "Somebody That I Used To Know", Duration = 245, CreationDate = new DateTime(2011, 7, 5), Mp3Url = "music/somebody-that-i-used-to-know.mp3", ImageUrl = "music_photo/somebody-that-i-used-to-know.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 110, Title = "Sonne", Duration = 246, CreationDate = new DateTime(2001, 2, 12), Mp3Url = "music/sonne-rammstein.mp3", ImageUrl = "music_photo/sonne-rammstein.jpg", AlbumId = 37, TrackNumber = 2, PlayCount = 0 },
                new Song { Id = 111, Title = "Spun ce nu se spune", Duration = 303, CreationDate = new DateTime(2018, 11, 9), Mp3Url = "music/spun-ce-nu-se-spune.mp3", ImageUrl = "music_photo/spun-ce-nu-se-spune.jpg", AlbumId = 30, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 112, Title = "Stan", Duration = 405, CreationDate = new DateTime(2000, 5, 23), Mp3Url = "music/stan.mp3", ImageUrl = "music_photo/stan.jpg", AlbumId = 60, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 113, Title = "STARGAZING", Duration = 271, CreationDate = new DateTime(2018, 8, 3), Mp3Url = "music/stargazing.mp3", ImageUrl = "music_photo/stargazing.jpg", AlbumId = 2, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 114, Title = "Stop Breathing", Duration = 219, CreationDate = new DateTime(2020, 12, 25), Mp3Url = "music/stop-breathing.mp3", ImageUrl = "music_photo/stop-breathing.jpg", AlbumId = 65, TrackNumber = 4, PlayCount = 0 },
                new Song { Id = 115, Title = "Sweater Weather", Duration = 241, CreationDate = new DateTime(2013, 4, 23), Mp3Url = "music/sweater-weather.mp3", ImageUrl = "music_photo/sweater-weather.jpg", AlbumId = 25, TrackNumber = 6, PlayCount = 0 },
                new Song { Id = 116, Title = "SWGSKOOL", Duration = 175, CreationDate = new DateTime(2022, 8, 5), Mp3Url = "music/swgskool.mp3", ImageUrl = "music_photo/swgskool.jpg", AlbumId = 40, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 117, Title = "Talento Bari", Duration = 126, CreationDate = new DateTime(2019, 8, 15), Mp3Url = "music/talento-bari.mp3", ImageUrl = "music_photo/talento-bari.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 118, Title = "Took Her To The O", Duration = 195, CreationDate = new DateTime(2020, 7, 30), Mp3Url = "music/took-her-to-the-o.mp3", ImageUrl = "music_photo/took-her-to-the-o.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 119, Title = "TOPIA TWINS", Duration = 224, CreationDate = new DateTime(2023, 7, 28), Mp3Url = "music/topia-twins.mp3", ImageUrl = "music_photo/topia-twins.jpg", AlbumId = 63, TrackNumber = 11, PlayCount = 0 },
                new Song { Id = 120, Title = "Trap Queen", Duration = 223, CreationDate = new DateTime(2014, 4, 22), Mp3Url = "music/trap-queen.mp3", ImageUrl = "music_photo/trap-queen.jpg", AlbumId = 16, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 121, Title = "Trumpet Lights", Duration = 172, CreationDate = new DateTime(2021, 8, 20), Mp3Url = "music/trumpet-lights.mp3", ImageUrl = "music_photo/trumpet-lights.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 122, Title = "Turban", Duration = 156, CreationDate = new DateTime(2021, 9, 10), Mp3Url = "music/turban.mp3", ImageUrl = "music_photo/turban.jpg", AlbumId = 62, TrackNumber = 3, PlayCount = 0 },
                new Song { Id = 123, Title = "Twilight Time", Duration = 168, CreationDate = new DateTime(1958, 4, 24), Mp3Url = "music/twilight-time.mp3", ImageUrl = "music_photo/twilight-time.jpg", AlbumId = 57, TrackNumber = 7, PlayCount = 0 },
                new Song { Id = 124, Title = "U.O.E.N.O.", Duration = 263, CreationDate = new DateTime(2013, 4, 10), Mp3Url = "music/u-o-e-n-o.mp3", ImageUrl = "music_photo/u-o-e-n-o.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 125, Title = "Un Milion De Trandafiri", Duration = 205, CreationDate = new DateTime(2019, 2, 14), Mp3Url = "music/un-milion-de-trandafiri.mp3", ImageUrl = "music_photo/un-milion-de-trandafiri.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 126, Title = "Vamp Anthem", Duration = 125, CreationDate = new DateTime(2020, 12, 25), Mp3Url = "music/vamp-anthem.mp3", ImageUrl = "music_photo/vamp-anthem.jpg", AlbumId = 65, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 127, Title = "Vino in Bratele Mele", Duration = 261, CreationDate = new DateTime(2017, 5, 12), Mp3Url = "music/vino-in-bratele-mele.mp3", ImageUrl = "music_photo/vino-in-bratele-mele.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 128, Title = "Vreau Sa-Mi Impart Viata Cu Tine", Duration = 294, CreationDate = new DateTime(2018, 4, 15), Mp3Url = "music/vreau-sa-mi-impart-viata-cu-tine.mp3", ImageUrl = "music_photo/vreau-sa-mi-impart-viata-cu-tine.jpg", AlbumId = 53, TrackNumber = 1, PlayCount = 0 },
                new Song { Id = 129, Title = "VROOM", Duration = 141, CreationDate = new DateTime(2022, 7, 8), Mp3Url = "music/vroom.mp3", ImageUrl = "music_photo/vroom.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 130, Title = "Wack Jumper", Duration = 179, CreationDate = new DateTime(2021, 5, 28), Mp3Url = "music/wack-jumper.mp3", ImageUrl = "music_photo/wack-jumper.jpg", AlbumId = 46, TrackNumber = 2, PlayCount = 0 },
                new Song { Id = 131, Title = "What I've Done", Duration = 206, CreationDate = new DateTime(2007, 4, 2), Mp3Url = "music/what-i-ve-done.mp3", ImageUrl = "music_photo/what-i-ve-done.jpg", AlbumId = 36, TrackNumber = 2, PlayCount = 0 },
                new Song { Id = 132, Title = "When I'm Gone", Duration = 282, CreationDate = new DateTime(2005, 12, 6), Mp3Url = "music/when-i-m-gone.mp3", ImageUrl = "music_photo/when-i-m-gone.jpg", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 133, Title = "Won't Forget You", Duration = 399, CreationDate = new DateTime(2021, 6, 11), Mp3Url = "music/won-t-forget-you.mp3", ImageUrl = "music_photo/won-t-forget-you.png", AlbumId = null, TrackNumber = null, PlayCount = 0 },
                new Song { Id = 134, Title = "X", Duration = 259, CreationDate = new DateTime(2016, 7, 15), Mp3Url = "music/x.mp3", ImageUrl = "music_photo/x.jpg", AlbumId = 49, TrackNumber = 9, PlayCount = 0 },
                new Song { Id = 135, Title = "Yessirskiii", Duration = 220, CreationDate = new DateTime(2020, 3, 13), Mp3Url = "music/yessirskiii.mp3", ImageUrl = "music_photo/yessirskiii.jpg", AlbumId = 13, TrackNumber = 8, PlayCount = 0 }
            );

            // Seed SongArtists (relationships between songs and artists)
            modelBuilder.Entity<SongArtist>().HasData(
                new SongArtist { Id = 1, SongId = 1, ArtistId = 1 }, // SUGAR - Young Nudy
                new SongArtist { Id = 2, SongId = 2, ArtistId = 75 }, // 5BRAZY - Yeat
                new SongArtist { Id = 3, SongId = 2, ArtistId = 57 }, // 5BRAZY - Quavo
                new SongArtist { Id = 4, SongId = 3, ArtistId = 101 }, // 7 Years - Lukas Graham
                new SongArtist { Id = 5, SongId = 4, ArtistId = 98 }, // All Night - The Vamps
                new SongArtist { Id = 6, SongId = 5, ArtistId = 52 }, // Another Day in Paradise - Phil Collins
                new SongArtist { Id = 7, SongId = 6, ArtistId = 44 }, // Around Me - Metro Boomin
                new SongArtist { Id = 8, SongId = 7, ArtistId = 35 }, // AT THE PARTY - Kid Cudi
                new SongArtist { Id = 9, SongId = 7, ArtistId = 51 }, // AT THE PARTY - Pharrell Williams
                new SongArtist { Id = 10, SongId = 7, ArtistId = 70 }, // AT THE PARTY - Travis Scott
                new SongArtist { Id = 11, SongId = 8, ArtistId = 41 }, // Aye - Lil Uzi Vert
                new SongArtist { Id = 12, SongId = 8, ArtistId = 70 }, // Aye - Travis Scott
                new SongArtist { Id = 13, SongId = 9, ArtistId = 73 }, // Bestiala - Tzanca Uraganu
                new SongArtist { Id = 14, SongId = 10, ArtistId = 91 }, // Black Beatles - Rae Sremmurd
                new SongArtist { Id = 15, SongId = 11, ArtistId = 75 }, // Breathe - Yeat
                new SongArtist { Id = 16, SongId = 12, ArtistId = 78 }, // Bubbly - Young Thug
                new SongArtist { Id = 17, SongId = 12, ArtistId = 21 }, // Bubbly - Drake
                new SongArtist { Id = 18, SongId = 12, ArtistId = 70 }, // Bubbly - Travis Scott
                new SongArtist { Id = 19, SongId = 13, ArtistId = 13 }, // Calamitati literare - Cheloo
                new SongArtist { Id = 20, SongId = 14, ArtistId = 30 }, // Can't Be Touched - Ice Cube
                new SongArtist { Id = 21, SongId = 15, ArtistId = 17 }, // Can't Feel Myself - dadanny
                new SongArtist { Id = 22, SongId = 16, ArtistId = 4 }, // can't leave without it - 21 Savage
                new SongArtist { Id = 23, SongId = 17, ArtistId = 56 }, // Change - Puya
                new SongArtist { Id = 24, SongId = 17, ArtistId = 33 }, // Change - Kamelia
                new SongArtist { Id = 25, SongId = 17, ArtistId = 27 }, // Change - George Hora
                new SongArtist { Id = 26, SongId = 18, ArtistId = 39 }, // Close Friends - Lil Baby
                new SongArtist { Id = 27, SongId = 19, ArtistId = 76 }, // Coochie Land - YN Jay
                new SongArtist { Id = 28, SongId = 20, ArtistId = 90 }, // Counting Stars - OneRepublic
                new SongArtist { Id = 29, SongId = 21, ArtistId = 8 }, // Disfruto - Amice
                new SongArtist { Id = 30, SongId = 22, ArtistId = 11 }, // Disrespectful - Blueface
                new SongArtist { Id = 31, SongId = 23, ArtistId = 25 }, // Doar Dragostea - Florin Salam
                new SongArtist { Id = 32, SongId = 24, ArtistId = 70 }, // DUMBO - Travis Scott
                new SongArtist { Id = 33, SongId = 25, ArtistId = 18 }, // Dumnezeu n-a dat cu palma - Dani Mocanu
                new SongArtist { Id = 34, SongId = 26, ArtistId = 70 }, // ESCAPE PLAN - Travis Scott
                new SongArtist { Id = 35, SongId = 27, ArtistId = 34 }, // euphoria - Kendrick Lamar
                new SongArtist { Id = 36, SongId = 28, ArtistId = 71 }, // Falling - Trevor Daniel
                new SongArtist { Id = 37, SongId = 28, ArtistId = 64 }, // Falling - Summer Walker
                new SongArtist { Id = 38, SongId = 29, ArtistId = 21 }, // Family Matters - Drake
                new SongArtist { Id = 39, SongId = 30, ArtistId = 61 }, // Faucet Failure - Ski Mask The Slump God
                new SongArtist { Id = 40, SongId = 31, ArtistId = 18 }, // Fetele din club - Dani Mocanu
                new SongArtist { Id = 41, SongId = 32, ArtistId = 47 }, // Final Warning - NLE Choppa
                new SongArtist { Id = 42, SongId = 33, ArtistId = 42 }, // Flex Up - Lil Yachty
                new SongArtist { Id = 43, SongId = 33, ArtistId = 26 }, // Flex Up - Future
                new SongArtist { Id = 44, SongId = 33, ArtistId = 54 }, // Flex Up - Playboi Carti
                new SongArtist { Id = 45, SongId = 34, ArtistId = 2 }, // Gangsta Luv - 2Pac
                new SongArtist { Id = 46, SongId = 35, ArtistId = 15 }, // Gangsta's Paradise - Coolio
                new SongArtist { Id = 47, SongId = 35, ArtistId = 37 }, // Gangsta's Paradise - L.V.
                new SongArtist { Id = 48, SongId = 36, ArtistId = 14 }, // Gassed Up - Comethazine
                new SongArtist { Id = 49, SongId = 37, ArtistId = 75 }, // GEEK TIMË - Yeat
                new SongArtist { Id = 50, SongId = 38, ArtistId = 83 }, // Get Lucky - Daft Punk
                new SongArtist { Id = 51, SongId = 38, ArtistId = 51 }, // Get Lucky - Pharrell Williams
                new SongArtist { Id = 52, SongId = 38, ArtistId = 46 }, // Get Lucky - Nile Rodgers
                new SongArtist { Id = 53, SongId = 39, ArtistId = 4 }, // Ghostface Killers - 21 Savage
                new SongArtist { Id = 54, SongId = 39, ArtistId = 48 }, // Ghostface Killers - Offset
                new SongArtist { Id = 55, SongId = 39, ArtistId = 44 }, // Ghostface Killers - Metro Boomin
                new SongArtist { Id = 56, SongId = 40, ArtistId = 16 }, // Gipsy Style - Costel Biju
                new SongArtist { Id = 57, SongId = 41, ArtistId = 89 }, // Girls Like You - Maroon 5
                new SongArtist { Id = 58, SongId = 42, ArtistId = 4 }, // Glock In My Lap - 21 Savage
                new SongArtist { Id = 59, SongId = 42, ArtistId = 44 }, // Glock In My Lap - Metro Boomin
                new SongArtist { Id = 60, SongId = 43, ArtistId = 47 }, // Go Stupid - NLE Choppa
                new SongArtist { Id = 61, SongId = 43, ArtistId = 63 }, // Go Stupid - Stunna 4 Vegas
                new SongArtist { Id = 62, SongId = 44, ArtistId = 75 }, // GO2WORK - Yeat
                new SongArtist { Id = 63, SongId = 45, ArtistId = 34 }, // HUMBLE. - Kendrick Lamar
                new SongArtist { Id = 64, SongId = 46, ArtistId = 84 }, // I'm The Man - G-Unit
                new SongArtist { Id = 65, SongId = 47, ArtistId = 21 }, // I'm Upset - Drake
                new SongArtist { Id = 66, SongId = 48, ArtistId = 75 }, // IM YEAT - Yeat
                new SongArtist { Id = 67, SongId = 48, ArtistId = 12 }, // IM YEAT - BNYX
                new SongArtist { Id = 68, SongId = 49, ArtistId = 4 }, // Immortal - 21 Savage
                new SongArtist { Id = 69, SongId = 50, ArtistId = 19 }, // In The Air - Destroy Lonely
                new SongArtist { Id = 70, SongId = 51, ArtistId = 88 }, // In the End - Linkin Park
                new SongArtist { Id = 71, SongId = 52, ArtistId = 108 }, // Intro - Nowhere
                new SongArtist { Id = 72, SongId = 53, ArtistId = 3 }, // KOODA - 6ix9ine
                new SongArtist { Id = 73, SongId = 54, ArtistId = 13 }, // La noi in cartier 2 - Cheloo
                new SongArtist { Id = 74, SongId = 54, ArtistId = 38 }, // La noi in cartier 2 - Lazar
                new SongArtist { Id = 75, SongId = 55, ArtistId = 30 }, // Late Night Hour - Ice Cube
                new SongArtist { Id = 76, SongId = 56, ArtistId = 59 }, // Limbo - Freddie Dredd 
                new SongArtist { Id = 77, SongId = 57, ArtistId = 21 }, // Look Alive - Drake
                new SongArtist { Id = 78, SongId = 58, ArtistId = 102 }, // Look Back at It - A Boogie Wit Da Hoodie
                new SongArtist { Id = 79, SongId = 59, ArtistId = 34 }, // m.A.A.d city - Kendrick Lamar
                new SongArtist { Id = 80, SongId = 60, ArtistId = 22 }, // M-am indragostit numai de ea - Ducu Bertzi
                new SongArtist { Id = 81, SongId = 61, ArtistId = 54 }, // Magnolia - Playboi Carti
                new SongArtist { Id = 82, SongId = 62, ArtistId = 109 }, // Mai Stai - Vali Vijelie
                new SongArtist { Id = 83, SongId = 63, ArtistId = 45 }, // Me Vs Me - Moneybagg Yo
                new SongArtist { Id = 84, SongId = 64, ArtistId = 92 }, // Mein Herz brennt - Rammstein
                new SongArtist { Id = 85, SongId = 65, ArtistId = 31 }, // MIDDLE CHILD - J. Cole
                new SongArtist { Id = 86, SongId = 66, ArtistId = 72 }, // MIZGF.C Mashup - Tyler, The Creator (placeholder)
                new SongArtist { Id = 87, SongId = 67, ArtistId = 75 }, // Monëy so big - Yeat
                new SongArtist { Id = 88, SongId = 68, ArtistId = 34 }, // Money Trees - Kendrick Lamar
                new SongArtist { Id = 89, SongId = 69, ArtistId = 5 }, // Move - Adam Port
                new SongArtist { Id = 90, SongId = 69, ArtistId = 62 }, // Move - Stryv
                new SongArtist { Id = 91, SongId = 69, ArtistId = 87 }, // Move - Keinemusik
                new SongArtist { Id = 92, SongId = 69, ArtistId = 50 }, // Move - Orso
                new SongArtist { Id = 93, SongId = 70, ArtistId = 77 }, // Murder on My Mind - YNW Melly
                new SongArtist { Id = 94, SongId = 71, ArtistId = 70 }, // MY EYES - Travis Scott
                new SongArtist { Id = 95, SongId = 72, ArtistId = 59 }, // My Story - Rio Da Yung Og
                new SongArtist { Id = 96, SongId = 73, ArtistId = 47 }, // Neva Cared - NLE Choppa
                new SongArtist { Id = 97, SongId = 74, ArtistId = 82 }, // No Diggity - Blackstreet
                new SongArtist { Id = 98, SongId = 74, ArtistId = 20 }, // No Diggity - Dr. Dre
                new SongArtist { Id = 99, SongId = 75, ArtistId = 66 }, // No Effort - Tee Grizzley
                new SongArtist { Id = 100, SongId = 76, ArtistId = 40 }, // NO SNITCHING - Lil Mabu
                new SongArtist { Id = 101, SongId = 77, ArtistId = 19 }, // NOSTYLIST - Destroy Lonely
                new SongArtist { Id = 102, SongId = 78, ArtistId = 34 }, // Not Like Us - Kendrick Lamar
                new SongArtist { Id = 103, SongId = 79, ArtistId = 25 }, // Nu Suntem La Fel - Vali Vijelie
                new SongArtist { Id = 104, SongId = 80, ArtistId = 88 }, // Numb - Linkin Park
                new SongArtist { Id = 105, SongId = 81, ArtistId = 65 }, // Off The Leash - tana
                new SongArtist { Id = 106, SongId = 81, ArtistId = 79 }, // Off The Leash - yvngxchris
                new SongArtist { Id = 107, SongId = 82, ArtistId = 111 }, // On Live - SDMNR
                new SongArtist { Id = 108, SongId = 83, ArtistId = 68 }, // One More Chance - The Notorious B.I.G.
                new SongArtist { Id = 109, SongId = 84, ArtistId = 69 }, // One Of The Girls - The Weeknd
                new SongArtist { Id = 110, SongId = 84, ArtistId = 32 }, // One Of The Girls - JENNIE
                new SongArtist { Id = 111, SongId = 84, ArtistId = 43 }, // One Of The Girls - Lily Rose Depp
                new SongArtist { Id = 112, SongId = 85, ArtistId = 106 }, // Onna Come Up - Lil Eazzyy
                new SongArtist { Id = 113, SongId = 86, ArtistId = 84 }, // Ooh Ahh - Grits
                new SongArtist { Id = 114, SongId = 87, ArtistId = 100 }, // ORANGE SODA - Baby Keem
                new SongArtist { Id = 115, SongId = 88, ArtistId = 6 }, // OVO - AdelinMM
                new SongArtist { Id = 116, SongId = 89, ArtistId = 9 }, // Plain Jane - A$AP Ferg
                new SongArtist { Id = 117, SongId = 90, ArtistId = 72 }, // Potato Salad - Tyler, The Creator
                new SongArtist { Id = 118, SongId = 90, ArtistId = 10 }, // Potato Salad - A$AP Rocky
                new SongArtist { Id = 119, SongId = 91, ArtistId = 75 }, // Power Trip - Yeat
                new SongArtist { Id = 120, SongId = 92, ArtistId = 13 }, // Prezentul Perfect - Cheloo
                new SongArtist { Id = 121, SongId = 93, ArtistId = 53 }, // Rain Over Me - Pitbull
                new SongArtist { Id = 122, SongId = 94, ArtistId = 110 }, // RAPSTAR - Polo G
                new SongArtist { Id = 123, SongId = 95, ArtistId = 48 }, // Ric Flair Drip - Offset
                new SongArtist { Id = 124, SongId = 95, ArtistId = 44 }, // Ric Flair Drip - Metro Boomin
                new SongArtist { Id = 125, SongId = 96, ArtistId = 55 }, // rockstar - Post Malone
                new SongArtist { Id = 126, SongId = 96, ArtistId = 4 }, // rockstar - 21 Savage
                new SongArtist { Id = 127, SongId = 97, ArtistId = 91 }, // Rosenrot - Rammstein
                new SongArtist { Id = 128, SongId = 98, ArtistId = 4 }, // Runnin - 21 Savage
                new SongArtist { Id = 129, SongId = 98, ArtistId = 44 }, // Runnin - Metro Boomin
                new SongArtist { Id = 130, SongId = 99, ArtistId = 105 }, // Sa-Mi Canti Cobzar - Dumitru Tibi
                new SongArtist { Id = 131, SongId = 100, ArtistId = 58 }, // Save Me - Resentvul
                new SongArtist { Id = 132, SongId = 101, ArtistId = 70 }, // sdp interlude - Travis Scott
                new SongArtist { Id = 133, SongId = 102, ArtistId = 74 }, // See You Again - Wiz Khalifa
                new SongArtist { Id = 134, SongId = 103, ArtistId = 23 }, // Shape of You - Ed Sheeran
                new SongArtist { Id = 135, SongId = 104, ArtistId = 70 }, // SHYNE - Travis Scott
                new SongArtist { Id = 136, SongId = 104, ArtistId = 29 }, // SHYNE - GloRilla
                new SongArtist { Id = 137, SongId = 105, ArtistId = 24 }, // Sing for the Moment - Eminem
                new SongArtist { Id = 138, SongId = 106, ArtistId = 54 }, // Sky - Playboi Carti
                new SongArtist { Id = 139, SongId = 107, ArtistId = 57 }, // Slippery - Quavo (Migos)
                new SongArtist { Id = 140, SongId = 108, ArtistId = 94 }, // Softcore - The Neighbourhood
                new SongArtist { Id = 141, SongId = 109, ArtistId = 103 }, // Somebody That I Used To Know - Gotye and Kimbra
                new SongArtist { Id = 142, SongId = 110, ArtistId = 91 }, // Sonne - Rammstein
                new SongArtist { Id = 143, SongId = 111, ArtistId = 13 }, // Spun ce nu se spune - Cheloo
                new SongArtist { Id = 144, SongId = 111, ArtistId = 38 }, // Spun ce nu se spune - Lazar
                new SongArtist { Id = 145, SongId = 112, ArtistId = 24 }, // Stan - Eminem
                new SongArtist { Id = 146, SongId = 113, ArtistId = 70 }, // STARGAZING - Travis Scott
                new SongArtist { Id = 147, SongId = 114, ArtistId = 54 }, // Stop Breathing - Playboi Carti
                new SongArtist { Id = 148, SongId = 115, ArtistId = 95 }, // Sweater Weather - The Neighbourhood
                new SongArtist { Id = 149, SongId = 116, ArtistId = 19 }, // SWGSKOOL - Destroy Lonely
                new SongArtist { Id = 150, SongId = 117, ArtistId = 16 }, // Talento Bari - Costel Biju
                new SongArtist { Id = 151, SongId = 118, ArtistId = 36 }, // Took Her To The O - King Von
                new SongArtist { Id = 152, SongId = 119, ArtistId = 70 }, // TOPIA TWINS - Travis Scott
                new SongArtist { Id = 153, SongId = 119, ArtistId = 4 }, // TOPIA TWINS - 21 Savage
                new SongArtist { Id = 154, SongId = 120, ArtistId = 80 }, // Trap Queen - Fetty Wap
                new SongArtist { Id = 155, SongId = 121, ArtistId = 7 }, // Trumpet Lights - AMI
                new SongArtist { Id = 156, SongId = 122, ArtistId = 75 }, // Turban - Yeat
                new SongArtist { Id = 157, SongId = 123, ArtistId = 95 }, // Twilight Time - The Platters
                new SongArtist { Id = 158, SongId = 124, ArtistId = 60 }, // U.O.E.N.O. - Rocko
                new SongArtist { Id = 159, SongId = 124, ArtistId = 26 }, // U.O.E.N.O. - Future
                new SongArtist { Id = 160, SongId = 125, ArtistId = 25 }, // Un Milion De Trandafiri - Vali Vijelie
                new SongArtist { Id = 161, SongId = 126, ArtistId = 54 }, // Vamp Anthem - Playboi Carti
                new SongArtist { Id = 162, SongId = 127, ArtistId = 25 }, // Vino in Bratele Mele - Vali Vijelie
                new SongArtist { Id = 163, SongId = 128, ArtistId = 25 }, // Vreau Sa-Mi Impart Viata Cu Tine - Florin Salam
                new SongArtist { Id = 164, SongId = 129, ArtistId = 65 }, // VROOM - tana (pikone placeholder)
                new SongArtist { Id = 165, SongId = 130, ArtistId = 28 }, // Wack Jumper - Glockboyz Teejaee
                new SongArtist { Id = 166, SongId = 130, ArtistId = 49 }, // Wack Jumper - OnFully
                new SongArtist { Id = 167, SongId = 130, ArtistId = 67 }, // Wack Jumper - The Godfather
                new SongArtist { Id = 168, SongId = 131, ArtistId = 88 }, // What I've Done - Linkin Park
                new SongArtist { Id = 169, SongId = 132, ArtistId = 24 }, // When I'm Gone - Eminem
                new SongArtist { Id = 170, SongId = 133, ArtistId = 93 }, // Won't Forget You - Shouse
                new SongArtist { Id = 171, SongId = 134, ArtistId = 4 }, // X - 21 Savage
                new SongArtist { Id = 172, SongId = 134, ArtistId = 26 }, // X - Future
                new SongArtist { Id = 173, SongId = 135, ArtistId = 41 }, // Yessirskiii - Lil Uzi Vert
                new SongArtist { Id = 174, SongId = 135, ArtistId = 4 }, // Yessirskiii - 21 Savage
                new SongArtist { Id = 175, SongId = 109, ArtistId = 104 },  // Yessirskiii - Travis Scott
                new SongArtist { Id = 176, SongId = 82, ArtistId = 75 }, // On Live - SDMNR - Yeat
                new SongArtist { Id = 177, SongId = 109, ArtistId = 104}, // Somebody That I Used To Know - Kimbra 
                new SongArtist { Id = 178, SongId = 4, ArtistId = 99} // All Night - The Vamps and Matoma
            );

            // Seed SongAlternativeTitles
            modelBuilder.Entity<SongAlternativeTitles>().HasData(
                new SongAlternativeTitles { Id = 1, SongId = 1, AlternativeTitle = "zahar", Language = "Romanian" },
                new SongAlternativeTitles { Id = 2, SongId = 17, AlternativeTitle = "Schimbare", Language = "Romanian" },
                new SongAlternativeTitles { Id = 3, SongId = 23, AlternativeTitle = "Only Love", Language = "English" },
                new SongAlternativeTitles { Id = 4, SongId = 31, AlternativeTitle = "Girls from the Club", Language = "English" },
                new SongAlternativeTitles { Id = 5, SongId = 40, AlternativeTitle = "Gypsy Style", Language = "English" },
                new SongAlternativeTitles { Id = 6, SongId = 60, AlternativeTitle = "I Fell in Love Only with Her", Language = "English" },
                new SongAlternativeTitles { Id = 7, SongId = 62, AlternativeTitle = "Stay More", Language = "English" },
                new SongAlternativeTitles { Id = 8, SongId = 79, AlternativeTitle = "We're Not the Same", Language = "English" },
                new SongAlternativeTitles { Id = 9, SongId = 99, AlternativeTitle = "Sing Me Cobzar", Language = "English" },
                new SongAlternativeTitles { Id = 10, SongId = 117, AlternativeTitle = "Bari Talent", Language = "English" },
                new SongAlternativeTitles { Id = 11, SongId = 125, AlternativeTitle = "A Million Roses", Language = "English" },
                new SongAlternativeTitles { Id = 12, SongId = 127, AlternativeTitle = "Come Into My Arms", Language = "English" },
                new SongAlternativeTitles { Id = 13, SongId = 128, AlternativeTitle = "I Want to Share My Life with You", Language = "English" }
            );

            // Seed Playlists
            modelBuilder.Entity<Playlist>().HasData(
                new Playlist { Id = 1, Name = "Morning Motivation", UserId = 1, Type = "public", CreatedAt = new DateTime(2024, 1, 1), UpdatedAt = new DateTime(2024, 1, 1) },
                new Playlist { Id = 2, Name = "Hip-Hop Classics", UserId = 1, Type = "public", CreatedAt = new DateTime(2024, 1, 15), UpdatedAt = new DateTime(2024, 1, 15) },
                new Playlist { Id = 3, Name = "Romanian Hits", UserId = 1, Type = "public", CreatedAt = new DateTime(2024, 2, 1), UpdatedAt = new DateTime(2024, 2, 1) },
                new Playlist { Id = 4, Name = "Electronic Vibes", UserId = 1, Type = "private", CreatedAt = new DateTime(2024, 2, 10), UpdatedAt = new DateTime(2024, 2, 10) },
                new Playlist { Id = 5, Name = "Rock Anthems", UserId = 1, Type = "public", CreatedAt = new DateTime(2024, 3, 1), UpdatedAt = new DateTime(2024, 3, 1) }
            );

            // Seed PlaylistSongs
            modelBuilder.Entity<PlaylistSong>().HasData(
                // Morning Motivation Playlist
                new PlaylistSong { Id = 1, PlaylistId = 1, SongId = 1, Position = 1 }, // SUGAR
                new PlaylistSong { Id = 2, PlaylistId = 1, SongId = 45, Position = 2 }, // HUMBLE.
                new PlaylistSong { Id = 3, PlaylistId = 1, SongId = 94, Position = 3 }, // RAPSTAR
                new PlaylistSong { Id = 4, PlaylistId = 1, SongId = 20, Position = 4 }, // Counting Stars

                // Hip-Hop Classics Playlist
                new PlaylistSong { Id = 5, PlaylistId = 2, SongId = 35, Position = 1 }, // Gangsta's Paradise
                new PlaylistSong { Id = 6, PlaylistId = 2, SongId = 83, Position = 2 }, // One More Chance
                new PlaylistSong { Id = 7, PlaylistId = 2, SongId = 112, Position = 3 }, // Stan
                new PlaylistSong { Id = 8, PlaylistId = 2, SongId = 68, Position = 4 }, // Money Trees
                new PlaylistSong { Id = 9, PlaylistId = 2, SongId = 105, Position = 5 }, // Sing for the Moment

                // Romanian Hits Playlist
                new PlaylistSong { Id = 10, PlaylistId = 3, SongId = 17, Position = 1 }, // Change
                new PlaylistSong { Id = 11, PlaylistId = 3, SongId = 23, Position = 2 }, // Doar Dragostea
                new PlaylistSong { Id = 12, PlaylistId = 3, SongId = 31, Position = 3 }, // Fetele din club
                new PlaylistSong { Id = 13, PlaylistId = 3, SongId = 121, Position = 4 }, // Trumpet Lights
                new PlaylistSong { Id = 14, PlaylistId = 3, SongId = 88, Position = 5 }, // OVO

                // Electronic Vibes Playlist
                new PlaylistSong { Id = 15, PlaylistId = 4, SongId = 38, Position = 1 }, // Get Lucky
                new PlaylistSong { Id = 16, PlaylistId = 4, SongId = 69, Position = 2 }, // Move
                new PlaylistSong { Id = 17, PlaylistId = 4, SongId = 133, Position = 3 }, // Won't Forget You
                new PlaylistSong { Id = 18, PlaylistId = 4, SongId = 21, Position = 4 }, // Disfruto (Extended Mix)

                // Rock Anthems Playlist
                new PlaylistSong { Id = 19, PlaylistId = 5, SongId = 51, Position = 1 }, // In the End
                new PlaylistSong { Id = 20, PlaylistId = 5, SongId = 80, Position = 2 }, // Numb
                new PlaylistSong { Id = 21, PlaylistId = 5, SongId = 131, Position = 3 }, // What I've Done
                new PlaylistSong { Id = 22, PlaylistId = 5, SongId = 110, Position = 4 }, // Sonne
                new PlaylistSong { Id = 23, PlaylistId = 5, SongId = 115, Position = 5 } // Sweater Weather
            );

            // Seed PlaylistFollowers
            modelBuilder.Entity<PlaylistFollower>().HasData(
            // No followers initially - this would be populated as users follow playlists
            );

            // Seed ArtistsArtists (Band member relationships)
            modelBuilder.Entity("ArtistsArtists").HasData(
            // Example: if we had band member data, it would look like this:
            // new { MembersId = 1, BandsId = 80 } // Young Nudy in Ayo & Teo (example)
            );
        }
    }
}
