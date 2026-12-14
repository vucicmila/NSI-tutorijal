import React, { useEffect, useState } from "react";
import Header from "../../components/Header/Header";
import Footer from "../../components/Footer/Footer";
import NavBar from "../../components/NavBar/NavBar";
import RezervacijeSearchBar from "../../components/SearchBar/RezervacijeSearchBar";
import RezervacijaList from "../../components/RezervacijaList/RezervacijaList";
import AddRezervacija from "../../components/AddRezervacija/AddRezervacija";
import api from "../../api/api";
import "./RezervacijePage.css";

const ZAVRSENI_STATUSI = ["Realizovana", "Otkazana", "Istekla"];

function RezervacijePage({ ulogovaniBibliotekar, setUlogovaniBibliotekar }) {
  const [filteredRezervacije, setFilteredRezervacije] = useState([]);
  const [pretrazeno, setPretrazeno] = useState(false);
  const [error, setError] = useState("");

  const [searchBy, setSearchBy] = useState("Broj članske karte");
  const [query, setQuery] = useState("");
  const [filter, setFilter] = useState("Sve");

  const [resetSearch, setResetSearch] = useState(0);
  const [showAddRezervacija, setShowAddRezervacija] = useState(false);

  const refreshRezervacije = async () => {
    await ucitajRezervacije();
    setSearchBy("Broj članske karte");
    setQuery("");
    setFilter("Sve");
    setResetSearch(x => x + 1);
  };

  const ucitajRezervacije = async () => {
    try {
      const res = await api.get("/Rezervacija/PreuzmiSveRezervacije");
      const data = Array.isArray(res.data) ? res.data : [];
      setFilteredRezervacije(data);
      setPretrazeno(true);
      setError("");
    } catch (err) {
      console.error(err);
      setError("Greška pri učitavanju rezervacija.");
      setPretrazeno(true);
    }
  };

  const primeniFilter = (data, izabraniFilter) => {
    if (izabraniFilter === "Aktivne") {
      return data.filter(
        r => r.status === "Aktivna" || r.status === "Spremna"
      );
    }

    if (izabraniFilter === "Spremne") {
      return data.filter(r => r.status === "Spremna");
    }

    if (izabraniFilter === "Zavrsene") {
      return data.filter(r => ZAVRSENI_STATUSI.includes(r.status));
    }

    return data;
  };

  const handleSearch = async ({ searchBy, query, filter }) => {
    setError("");
    setPretrazeno(true);

    try {
      let res;

      if (!query) {
        if (filter === "Aktivne") {
          res = await api.get("/Rezervacija/PreuzmiAktivneRezervacije");
        } else if (filter === "Spremne") {
          res = await api.get("/Rezervacija/PreuzmiSpremneRezervacije");
        } else {
          res = await api.get("/Rezervacija/PreuzmiSveRezervacije");
        }
      } else if (searchBy === "Broj članske karte") {
        res = await api.get(
          `/Rezervacija/PreuzmiRezervacijeClana/${query}`
        );
      } else if (searchBy === "ISBN") {
        res = await api.get(
          `/Rezervacija/PreuzmiRezervacijeKnjige/${query}`
        );
      }

      const data = Array.isArray(res?.data) ? res.data : [];
      setFilteredRezervacije(primeniFilter(data, filter));
    } catch (err) {
      console.warn(err.response?.data || err.message);
      setFilteredRezervacije([]);
    }
  };

  useEffect(() => {
    ucitajRezervacije();
  }, []);

  return (
    <>
      <Header
        ulogovaniBibliotekar={ulogovaniBibliotekar}
        setUlogovaniBibliotekar={setUlogovaniBibliotekar}
        SearchComponent={RezervacijeSearchBar}
        searchProps={{
          searchBy,
          setSearchBy,
          query,
          setQuery,
          filter,
          setFilter,
          onAdd: () => setShowAddRezervacija(true),
          onSearch: handleSearch,
          resetSignal: resetSearch
        }}
      />

      {ulogovaniBibliotekar && (
        <NavBar onRefreshRezervacije={refreshRezervacije} />
      )}

      {showAddRezervacija && (
        <AddRezervacija
          onClose={() => setShowAddRezervacija(false)}
          onSuccess={() => {
            setShowAddRezervacija(false);
            refreshRezervacije();
          }}
        />
      )}

      <main className={`main-content ${ulogovaniBibliotekar ? "with-sidebar" : ""}`}>
        {error && <p style={{ color: "red" }}>{error}</p>}

        {pretrazeno && filteredRezervacije.length === 0 ? (
          <p className="no-results">Nema rezultata za datu pretragu.</p>
        ) : (
          filteredRezervacije.length > 0 && (
            <RezervacijaList
              rezervacije={filteredRezervacije}
              onRefresh={ucitajRezervacije}
            />
          )
        )}
      </main>

      <Footer ulogovaniBibliotekar={ulogovaniBibliotekar} />
    </>
  );
}

export default RezervacijePage;
