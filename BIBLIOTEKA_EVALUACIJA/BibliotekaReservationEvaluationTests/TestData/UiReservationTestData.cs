
namespace BibliotekaReservationEvaluationTests.TestData;

public class UiReservationTestData
{
    public string Ui01NazivKnjige { get; set; } = "";
    public string Ui01Isbn { get; set; } = "";

    public string Ui02NazivKnjige { get; set; } = "";
    public string Ui02Isbn { get; set; } = "";

    public string Ui03NazivKnjige { get; set; } = "";
    public string Ui03Isbn { get; set; } = "";

    public int BrojClanskeKarte { get; set; }
    public string Telefon { get; set; } = "";

    //UI04 – hronoloski redosled
    public int Ui04RezervacijaNaCekanjuID { get; set; }
    public int Ui04RezervacijaRealizovanaID { get; set; }

    //UI05 – detalji rezervacije
    public int Ui05RezervacijaID { get; set; }
    public string Ui05ImeClana { get; set; } = "";
    public string Ui05NazivKnjige { get; set; } = "";
    public string Ui05InventarskiBroj { get; set; } = "";

    //UI06 – realizacija rezervacije
    public int Ui06RezervacijaID { get; set; }
    public string Ui06NazivKnjige { get; set; } = "";

    //UI07 – prikaz istekle rezervacije
    public int Ui07RezervacijaID { get; set; }
    public string Ui07NazivKnjige { get; set; } = "";
}
