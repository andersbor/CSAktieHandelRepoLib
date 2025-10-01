namespace AktieHandelRepoLib
{
    public class AktieHandelRepository
    {
        private List<AktieHandel> aktieHandler = new List<AktieHandel>();
        private int nextId = 1;

        public AktieHandelRepository()
        {
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Apple", Antal = 10, Pris = 150.00m });
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Microsoft", Antal = 5, Pris = 250.00m });
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Google", Antal = 8, Pris = 200.00m });
            aktieHandler.Add(new AktieHandel { Id = nextId++, Navn = "Amazon", Antal = 12, Pris = 180.00m });
        }

        public List<AktieHandel> Get(
            String? navnStart = null, // filter, null = ingen filter
            decimal? maxPrice = null, // parameter, default value null
            String? sortBy = null) // sortering, null = ingen sortering
        {
            List<AktieHandel> list = new List<AktieHandel>(aktieHandler);
            if (navnStart != null)
            {
                list = list.Where(a => a.Navn != null &&
                a.Navn.StartsWith(navnStart, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (maxPrice != null)
            {
                list = list.Where(a => a.Pris <= maxPrice).ToList();
            }
            if (sortBy != null)
            {
                if (sortBy.Equals("navn", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.OrderBy(a => a.Navn).ToList();
                }
                else if (sortBy.Equals("pris", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.OrderBy(a => a.Pris).ToList();
                }
                else if (sortBy.Equals("antal", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.OrderBy(a => a.Antal).ToList();
                }
            }
            return list;
        }

        public AktieHandel? GetById(int id)
        {
            return aktieHandler.FirstOrDefault(a => a.Id == id);
        }

        public AktieHandel Add(AktieHandel aktieHandel)
        {
            if (aktieHandel == null) throw new ArgumentNullException("AktieHandel må ikke være null.");
            aktieHandel.ValidateNavn(aktieHandel.Navn);
            aktieHandel.Id = nextId++;
            aktieHandler.Add(aktieHandel);
            return aktieHandel;
        }

        public AktieHandel? Delete(int id)
        {
            var aktieHandel = GetById(id);
            if (aktieHandel == null) return null;
            aktieHandler.Remove(aktieHandel);
            return aktieHandel;
        }

        public AktieHandel? Update(int id, AktieHandel aktieHandel)
        {
            if (aktieHandel == null) throw new ArgumentNullException("AktieHandel må ikke være null.");
            aktieHandel.ValidateNavn(aktieHandel.Navn);
            var existing = GetById(id);
            if (existing == null) return null;
            existing.Navn = aktieHandel.Navn;
            existing.Antal = aktieHandel.Antal;
            existing.Pris = aktieHandel.Pris;
            return existing;
        }
    }
}