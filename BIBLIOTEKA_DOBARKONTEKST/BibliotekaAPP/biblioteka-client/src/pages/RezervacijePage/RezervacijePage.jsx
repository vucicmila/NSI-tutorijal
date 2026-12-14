import { useEffect, useState } from "react";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import RezervacijaList from "../../components/RezervacijaList/RezervacijaList";
import api from "../../api/api";
import "./RezervacijePage.css";

const STATUS_FILTERS = [
  { value: "Sve", label: "Sve rezervacije" },
  { value: "NaCekanju", label: "Na čekanju" },
  { value: "SpremnaZaPreuzimanje", label: "Spremne za preuzimanje" },
  { value: "Realizovana", label: "Realizovane" },
  { value: "Istekla", label: "Istekle" }
];

function RezervacijePage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [rezervacije, setRezervacije] = useState([]);
  const [filter, setFilter] = useState("Sve");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const ucitajRezervacije = async () => {
    try {
      setLoading(true);
      const res = await api.get("/Rezervacija/PreuzmiSveRezervacije");
      setRezervacije(Array.isArray(res.data) ? res.data : []);
      setError("");
    } catch (err) {
      console.error(err);
      setError(
        err.response?.data?.poruka ||
          err.response?.data ||
          "Greška pri učitavanju rezervacija."
      );
      setRezervacije([]);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    ucitajRezervacije();
  }, []);

  const filtriraneRezervacije =
    filter === "Sve"
      ? rezervacije
      : rezervacije.filter((r) => r.status === filter);

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
      />

      {ulogovaniBibliotekar && (
        <NavBar onRefreshRezervacije={ucitajRezervacije} />
      )}

      <main
        className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}
      >
        <div className="rezervacije-toolbar">
          <h2>Rezervacije</h2>

          <select
            data-testid="rezervacije-filter"
            value={filter}
            onChange={(e) => setFilter(e.target.value)}
          >
            {STATUS_FILTERS.map((f) => (
              <option key={f.value} value={f.value}>
                {f.label}
              </option>
            ))}
          </select>
        </div>

        {error && <p className="rezervacije-error">{error}</p>}

        {loading && rezervacije.length === 0 && <p>Učitavanje...</p>}

        {!loading && filtriraneRezervacije.length === 0 && !error && (
          <p className="no-results">Nema rezervacija za izabrani filter.</p>
        )}

        {filtriraneRezervacije.length > 0 && (
          <RezervacijaList
            rezervacije={filtriraneRezervacije}
            onRefresh={ucitajRezervacije}
          />
        )}
      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default RezervacijePage;
