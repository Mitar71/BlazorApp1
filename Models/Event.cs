using System.ComponentModel.DataAnnotations;

namespace BlazorApp1.Models
{

    public class EventModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Naziv događaja je obavezan.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Datum je obavezan.")]
        public DateTime Date { get; set; }
        [Required(ErrorMessage = "Lokacija je obavezna.")]
        public string Location { get; set; } = string.Empty;
        public bool IsRegistered { get; set; } = false;
        public EventModel()
        {
            Date = DateTime.Today; // svaki novi događaj startuje sa današnjim datumom
        }

    }

}
